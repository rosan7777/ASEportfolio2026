using System.Text.RegularExpressions;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Turns BOOSE program text into compiled commands stored in a StoredProgram.
    /// Collects every syntax error with its line number before reporting them together.
    /// </summary>
    public class Parser : IParser
    {
        /// <summary>The factory name used for assignment lines such as "x = x + 1".</summary>
        public const string AssignmentCommand = "assign";

        /// <summary>Matches a line that starts with a variable name followed by "=" (but not "=="), e.g. "x = 5" or "x=5".</summary>
        private static readonly Regex AssignmentPattern = new("^[A-Za-z_][A-Za-z0-9_]*\\s*=(?!=)");

        private readonly ICommandFactory factory;
        private readonly StoredProgram storedProgram;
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
        /// sets and compiles it, and adds it to the program.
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
            storedProgram.Add(storable);
            return command;
        }

        /// <summary>
        /// Parses a whole program, one line at a time. Blank lines and lines starting with "*" are skipped.
        /// </summary>
        /// <param name="program">The complete program text, lines separated by newlines.</param>
        /// <exception cref="ParserException">Thrown with every syntax error, one per line, if any were found.</exception>
        public void ParseProgram(string program)
        {
            storedProgram.Clear();
            var errors = new List<string>();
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
                    errors.Add($"Line {currentLine}: {ex.Message}");
                }
            }

            if (errors.Count > 0)
                throw new ParserException(string.Join(Environment.NewLine, errors));
        }
    }
}