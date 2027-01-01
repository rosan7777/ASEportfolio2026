using System.Text.RegularExpressions;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Turns BOOSE program text into compiled commands stored in a StoredProgram.
    /// Matches blocks (if/else/end if, while/end while, for/end for, method/end method) using a stack, and
    /// collects every syntax error with its line number before reporting them together, in line order.
    /// </summary>
    public class Parser : IParser
    {
        /// <summary>The factory name used for assignment lines such as "x = x + 1".</summary>
        public const string AssignmentCommand = "assign";

        /// <summary>Matches a line that starts with a variable name followed by "=" (but not "=="), e.g. "x = 5" or "x=5".</summary>
        private static readonly Regex AssignmentPattern = new("^[A-Za-z_][A-Za-z0-9_]*\\s*=(?!=)");

        private readonly ICommandFactory factory;
        private readonly StoredProgram storedProgram;
        private readonly Stack<IBlockStart> openBlocks = new();
        private int currentLine;

        /// <summary>Creates a parser that uses the given factory and fills the given program.</summary>
        /// <param name="factory">The factory used to create commands.</param>
        /// <param name="storedProgram">The program the compiled commands are added to.</param>
        public Parser(ICommandFactory factory, StoredProgram storedProgram)
        {
            this.factory = factory ?? throw new ArgumentNullException(nameof(factory));
            this.storedProgram = storedProgram ?? throw new ArgumentNullException(nameof(storedProgram));
        }

        /// <summary>
        /// Parses one line: "command parameters" or "variable = expression". Creates the command,
        /// sets and compiles it, adds it to the program and links it into any open block.
        /// </summary>
        /// <param name="Line">One line of BOOSE code.</param>
        /// <returns>The compiled command.</returns>
        /// <exception cref="BOOSEException">Thrown (as a subclass) for any syntax error.</exception>
        public ICommand ParseCommand(string Line)
        {
            if (string.IsNullOrWhiteSpace(Line))
                throw new ParserException("An empty line cannot be parsed as a command.");

            string trimmed = Line.Trim();
            int space = trimmed.IndexOfAny(new[] { ' ', '\t' });
            string word = space < 0 ? trimmed : trimmed.Substring(0, space);
            string rest = space < 0 ? string.Empty : trimmed.Substring(space + 1).Trim();

            string commandType = word;
            string parameters = rest;
            if (AssignmentPattern.IsMatch(trimmed))
            {
                commandType = AssignmentCommand;   // "x = x + 1" or "x=5": the whole line goes to the assignment command
                parameters = trimmed;
            }

            ICommand command = factory.MakeCommand(commandType);
            if (command is not Command storable)
                throw new ParserException($"'{commandType}' does not extend Command, so it cannot be stored.");

            storable.LineNumber = currentLine;
            command.Set(storedProgram, parameters);
            command.Compile();
            LinkBlock(storable);
            storable.Index = storedProgram.Add(storable);
            return command;
        }

        /// <summary>
        /// Parses a whole program, one line at a time. Blank lines and lines starting with "*" are
        /// skipped. Blocks left open at the end are reported as errors.
        /// </summary>
        /// <param name="program">The complete program text, lines separated by newlines.</param>
        /// <exception cref="ParserException">Thrown with every syntax error, one per line, if any were found.</exception>
        public void ParseProgram(string program)
        {
            storedProgram.Clear();
            openBlocks.Clear();
            var errors = new List<(int Line, string Message)>();
            string[] lines = (program ?? string.Empty).Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                currentLine = i + 1;
                string line = lines[i].Trim();
                if (line.Length == 0 || line.StartsWith('*')) continue;

                try
                {
                    ParseCommand(line);
                }
                catch (BOOSEException ex)
                {
                    errors.Add((currentLine, ex.Message));
                    OpenFailedBlock(line);
                }
            }

            foreach (IBlockStart block in openBlocks.Reverse().Where(b => b is not FailedBlock))
                errors.Add((block.LineNumber, $"'{block.BlockType}' has no matching 'end {block.BlockType}'."));
            openBlocks.Clear();

            if (errors.Count > 0)
                throw new ParserException(string.Join(Environment.NewLine,
                    errors.OrderBy(e => e.Line).Select(e => $"Line {e.Line}: {e.Message}")));
        }

        /// <summary>
        /// Keeps track of open blocks: a block start is pushed, an else is attached to the
        /// innermost if, and an end is matched with the innermost block and closes it.
        /// </summary>
        /// <param name="command">The command just compiled.</param>
        /// <exception cref="ParserException">Thrown for an else outside an if, or an end that doesn't match.</exception>
        private void LinkBlock(Command command)
        {
            switch (command)
            {
                case Else branch:
                    if (openBlocks.Count > 0 && openBlocks.Peek() is FailedBlock { BlockType: "if" })
                        break;   // the if had its own error; don't report a second one for its else
                    if (openBlocks.Count == 0 || openBlocks.Peek() is not If ifCommand)
                        throw new ParserException("'else' without a matching 'if'.");
                    ifCommand.AddBranch(branch);
                    break;

                case End end:
                    if (openBlocks.Count == 0)
                        throw new ParserException($"'end {end.BlockType}' without a matching '{end.BlockType}'.");
                    IBlockStart start = openBlocks.Peek();
                    if (start.BlockType != end.BlockType)
                        throw new ParserException($"'end {end.BlockType}' found, but the '{start.BlockType}' on line {start.LineNumber} is still open.");
                    openBlocks.Pop();
                    end.Start = start;
                    start.Close(end);
                    break;

                case Method:
                    if (openBlocks.Count > 0)
                        throw new ParserException($"A method can't be defined inside the '{openBlocks.Peek().BlockType}' on line {openBlocks.Peek().LineNumber}.");
                    openBlocks.Push((IBlockStart)command);
                    break;

                case IBlockStart block:
                    openBlocks.Push(block);
                    break;
            }
        }

        /// <summary>
        /// When a line that opens a block (if, while, for or method) has an error, it isn't added
        /// to the program. A placeholder is opened instead, so its "end" line still matches and
        /// doesn't cause a second, confusing error.
        /// </summary>
        /// <param name="line">The line that had the error.</param>
        private void OpenFailedBlock(string line)
        {
            string word = line.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries)[0].ToLowerInvariant();
            if (word is "if" or "while" or "for" or "method")
                openBlocks.Push(new FailedBlock(word, currentLine));
        }

        /// <summary>
        /// Stands in for a block-opening line that had a syntax error, so that the rest of the
        /// program can still be checked. The program never runs while one of these exists.
        /// </summary>
        private sealed class FailedBlock : IBlockStart
        {
            /// <summary>Creates a placeholder for the failed line.</summary>
            /// <param name="blockType">The block word, e.g. "if".</param>
            /// <param name="lineNumber">The line that had the error.</param>
            public FailedBlock(string blockType, int lineNumber)
            {
                BlockType = blockType;
                LineNumber = lineNumber;
            }

            /// <summary>The block word, e.g. "if".</summary>
            public string BlockType { get; }

            /// <summary>The line that had the error.</summary>
            public int LineNumber { get; }

            /// <summary>Does nothing: the failed block has nothing to link.</summary>
            /// <param name="end">The end command.</param>
            public void Close(End end)
            {
            }

            /// <summary>Does nothing: a program with errors never runs.</summary>
            public void OnEnd()
            {
            }
        }
    }
}