using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Abstract base class for every BOOSE command. Stores the program the command belongs to,
    /// its raw parameter text and its line number. Subclasses check their parameters in
    /// <see cref="CheckParameters"/> and do their work in <see cref="Execute"/>.
    /// </summary>
    public abstract class Command : ICommand
    {
        /// <summary>The program this command belongs to. Set by <see cref="Set"/> before use.</summary>
        protected StoredProgram Program { get; private set; } = null!;

        /// <summary>The raw parameter text after the command word, e.g. "100,50".</summary>
        protected string ParameterList { get; private set; } = string.Empty;

        /// <summary>The parameters split on commas and trimmed. Filled in by <see cref="Compile"/>.</summary>
        protected string[] Parameters { get; private set; } = Array.Empty<string>();

        /// <summary>The 1-based line number of this command in the source program, used in error messages.</summary>
        public int LineNumber { get; set; }

        /// <summary>
        /// The position of this command in the stored program (0 for the first command).
        /// Set by the parser when the command is added, so blocks such as if and while know
        /// where to jump.
        /// </summary>
        public int Index { get; set; }

        /// <summary>The canvas of this command's program, for drawing commands to use.</summary>
        /// <exception cref="CommandException">Thrown if the program has no canvas.</exception>
        protected ICanvas Canvas => Program.Canvas ?? throw new CommandException("No canvas has been set for this program.");

        /// <summary>
        /// Connects the command to its program and stores its raw parameter text.
        /// </summary>
        /// <param name="Program">The StoredProgram this command belongs to.</param>
        /// <param name="Params">The parameter text, e.g. "100,50".</param>
        /// <exception cref="CommandException">Thrown if no program is given.</exception>
        public virtual void Set(StoredProgram Program, string Params)
        {
            this.Program = Program ?? throw new CommandException("A command must belong to a StoredProgram.");
            ParameterList = Params?.Trim() ?? string.Empty;
        }

        /// <summary>
        /// Splits the parameter text on commas and checks it with <see cref="CheckParameters"/>.
        /// Commands whose parameters can contain commas (e.g. text) should override this.
        /// </summary>
        public virtual void Compile()
        {
            Parameters = ParameterList.Length == 0
                ? Array.Empty<string>()
                : ParameterList.Split(',').Select(p => p.Trim()).ToArray();
            CheckParameters(Parameters);
        }

        /// <summary>Carries out the command at run time.</summary>
        public abstract void Execute();

        /// <summary>
        /// Checks the number and form of the parameters. Throws a CommandException if they are wrong.
        /// </summary>
        /// <param name="Parameters">The parameters after splitting.</param>
        public abstract void CheckParameters(string[] Parameters);

        /// <summary>
        /// Parses an expression at compile time and checks that every variable it uses has
        /// already been declared, so mistakes are reported as syntax errors with a line number.
        /// </summary>
        /// <param name="text">The expression text.</param>
        /// <returns>The parsed expression tree, ready to evaluate at run time.</returns>
        /// <exception cref="CommandException">Thrown for a syntax error or an undeclared variable.</exception>
        protected ExpressionNode ParseExpression(string text)
        {
            ExpressionNode node = ExpressionParser.Parse(text);
            foreach (string name in node.VariableNames())
            {
                if (!Program.VariableExists(name))
                    throw new CommandException($"Variable '{name}' has not been declared.");
            }
            return node;
        }
    }
}