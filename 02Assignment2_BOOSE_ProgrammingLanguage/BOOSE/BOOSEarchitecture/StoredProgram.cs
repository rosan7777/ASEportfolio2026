using System.Globalization;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// The BOOSE runtime. Holds the compiled commands, the variables and the program counter,
    /// and runs the commands in order.
    /// </summary>
    public class StoredProgram : IStoredProgram
    {
        private readonly List<Command> commands = new();
        private readonly Dictionary<string, Evaluation> variables = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The program counter: index of the next command to execute.</summary>
        public int PC { get; set; }

        /// <summary>The number of commands in the program.</summary>
        public int Count => commands.Count;

        /// <summary>
        /// The canvas that drawing commands draw on. Set by the front end (e.g. a WinForms canvas)
        /// or by a unit test (a fake canvas). The library only depends on the ICanvas interface.
        /// </summary>
        public ICanvas? Canvas { get; set; }

        /// <summary>Creates an empty program with no canvas yet.</summary>
        public StoredProgram()
        {
        }

        /// <summary>Creates an empty program that draws on the given canvas.</summary>
        /// <param name="canvas">The canvas commands will draw on.</param>
        public StoredProgram(ICanvas canvas)
        {
            Canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>Removes all commands and variables so a new program can be parsed.</summary>
        public void Clear()
        {
            commands.Clear();
            variables.Clear();
            PC = 0;
        }

        /// <summary>Adds a compiled command to the end of the program.</summary>
        /// <param name="C">The command to add.</param>
        /// <returns>The index at which the command was added.</returns>
        /// <exception cref="StoredProgramException">Thrown if the command is null.</exception>
        public int Add(Command C)
        {
            if (C == null) throw new StoredProgramException("Cannot add a null command.");
            commands.Add(C);
            return commands.Count - 1;
        }

        /// <summary>Registers a declared variable with the program.</summary>
        /// <param name="Variable">The variable to add.</param>
        /// <exception cref="StoredProgramException">Thrown if it has no name or is already declared.</exception>
        public void AddVariable(Evaluation Variable)
        {
            if (Variable == null || string.IsNullOrWhiteSpace(Variable.VarName))
                throw new StoredProgramException("A variable must have a name.");
            if (variables.ContainsKey(Variable.VarName))
                throw new StoredProgramException($"Variable '{Variable.VarName}' has already been declared.");
            variables[Variable.VarName] = Variable;
        }

        /// <summary>Returns true if a variable with this name has been declared.</summary>
        /// <param name="varName">The variable name.</param>
        /// <returns>True if the variable exists.</returns>
        public bool VariableExists(string varName)
        {
            return !string.IsNullOrWhiteSpace(varName) && variables.ContainsKey(varName.Trim());
        }

        /// <summary>Returns the value of a variable as a string.</summary>
        /// <param name="varName">The variable name.</param>
        /// <returns>The value, formatted with the invariant culture.</returns>
        /// <exception cref="StoredProgramException">Thrown if the variable does not exist.</exception>
        public string GetVarValue(string varName)
        {
            if (!VariableExists(varName))
                throw new StoredProgramException($"Variable '{varName}' does not exist.");
            return Convert.ToString(variables[varName.Trim()].Value, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        /// <summary>
        /// Returns true if the text is an expression to evaluate rather than a plain number.
        /// </summary>
        /// <param name="expression">The text to test.</param>
        /// <returns>True if it is not a plain numeric literal.</returns>
        public bool IsExpression(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression)) return false;
            return !double.TryParse(expression.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out _);
        }

        /// <summary>
        /// Evaluates an expression using the current variable values. Not implemented in this skeleton.
        /// </summary>
        /// <param name="Exp">The expression to evaluate.</param>
        /// <returns>The result as a string.</returns>
        /// <exception cref="NotImplementedException">Until the variables step is implemented.</exception>
        public string EvaluateExpression(string Exp)
        {
            throw new NotImplementedException("Expression evaluation will be added in the variables step.");
        }

        /// <summary>Sets the program counter back to the first command.</summary>
        public void ResetProgram()
        {
            PC = 0;
        }

        /// <summary>Returns true if the program counter has not reached the end of the program.</summary>
        /// <returns>True if commands are left to execute.</returns>
        public bool Commandsleft()
        {
            return PC < commands.Count;
        }

        /// <summary>
        /// Runs the program from the start. The PC is moved on before each command executes,
        /// so jump commands can change it.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown with the line number if a command fails.</exception>
        public void Run()
        {
            ResetProgram();
            while (Commandsleft())
            {
                Command current = commands[PC];
                PC++;
                try
                {
                    current.Execute();
                }
                catch (BOOSEException ex)
                {
                    throw new StoredProgramException($"Runtime error at line {current.LineNumber}: {ex.Message}");
                }
            }
        }
    }
}