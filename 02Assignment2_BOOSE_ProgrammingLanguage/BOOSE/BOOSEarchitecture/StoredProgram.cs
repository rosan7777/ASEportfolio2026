using System.Globalization;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// The BOOSE runtime. Holds the compiled commands, the variables and the program counter,
    /// and runs the commands in order. It is also the variable scope that expressions use to
    /// look up variable values.
    /// </summary>
    public class StoredProgram : IStoredProgram, IVariableScope
    {
        private readonly List<Command> commands = new();
        private readonly Dictionary<string, Evaluation> variables = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Method> methods = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The default for <see cref="MaxSteps"/>: one million commands.</summary>
        public const int DefaultMaxSteps = 1_000_000;

        /// <summary>
        /// The most commands one run may execute before it is stopped. This catches loops that
        /// never end (e.g. "while 1 = 1"), which would otherwise freeze the program.
        /// </summary>
        public int MaxSteps { get; set; } = DefaultMaxSteps;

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

        /// <summary>Removes all commands, variables and methods so a new program can be parsed.</summary>
        public void Clear()
        {
            commands.Clear();
            variables.Clear();
            methods.Clear();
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

        /// <summary>Registers a method so that call commands can find it.</summary>
        /// <param name="method">The method to add.</param>
        /// <exception cref="StoredProgramException">Thrown if a method with this name already exists.</exception>
        public void AddMethod(Method method)
        {
            if (method == null || string.IsNullOrWhiteSpace(method.Name))
                throw new StoredProgramException("A method must have a name.");
            if (methods.ContainsKey(method.Name))
                throw new StoredProgramException($"Method '{method.Name}' has already been defined.");
            methods[method.Name] = method;
        }

        /// <summary>Returns true if a method with this name has been defined.</summary>
        /// <param name="name">The method name.</param>
        /// <returns>True if the method exists.</returns>
        public bool MethodExists(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && methods.ContainsKey(name.Trim());
        }

        /// <summary>Returns the method with this name.</summary>
        /// <param name="name">The method name.</param>
        /// <returns>The method.</returns>
        /// <exception cref="StoredProgramException">Thrown if the method does not exist.</exception>
        public Method GetMethod(string name)
        {
            if (!MethodExists(name))
                throw new StoredProgramException($"Method '{name}' has not been defined.");
            return methods[name.Trim()];
        }

        /// <summary>Returns true if a variable with this name has been declared.</summary>
        /// <param name="varName">The variable name.</param>
        /// <returns>True if the variable exists.</returns>
        public bool VariableExists(string varName)
        {
            return !string.IsNullOrWhiteSpace(varName) && variables.ContainsKey(varName.Trim());
        }

        /// <summary>Returns the variable object with this name.</summary>
        /// <param name="varName">The variable name.</param>
        /// <returns>The variable.</returns>
        /// <exception cref="VarException">Thrown if the variable does not exist.</exception>
        public Evaluation GetVariable(string varName)
        {
            if (!VariableExists(varName))
                throw new VarException($"Variable '{varName}' does not exist.");
            return variables[varName.Trim()];
        }

        /// <summary>Returns the current value of a variable, for use in expressions.</summary>
        /// <param name="name">The variable name.</param>
        /// <returns>The value (an int or a double).</returns>
        /// <exception cref="VarException">Thrown if the variable does not exist or is an array.</exception>
        public object GetValue(string name)
        {
            Evaluation variable = GetVariable(name);
            if (variable is ArrayVariable)
                throw new VarException($"'{name}' is an array: use peek to read one of its elements.");
            return variable.Value;
        }

        /// <summary>Returns the value of a variable as a string.</summary>
        /// <param name="varName">The variable name.</param>
        /// <returns>The value, formatted with a dot for decimals.</returns>
        /// <exception cref="VarException">Thrown if the variable does not exist.</exception>
        public string GetVarValue(string varName)
        {
            return ExpressionNode.Format(GetValue(varName));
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

        /// <summary>Evaluates an expression using the current variable values.</summary>
        /// <param name="Exp">The expression, e.g. "2 * radius".</param>
        /// <returns>The result as text, e.g. "100".</returns>
        /// <exception cref="BOOSEException">Thrown (as a subclass) if the expression is invalid.</exception>
        public string EvaluateExpression(string Exp)
        {
            return ExpressionNode.Format(Evaluate(Exp));
        }

        /// <summary>Evaluates an expression and returns the raw result.</summary>
        /// <param name="expression">The expression text.</param>
        /// <returns>A double, a string or a bool.</returns>
        public object Evaluate(string expression)
        {
            return ExpressionParser.Parse(expression).Evaluate(this);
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
        /// so jump commands can change it. The run is stopped after <see cref="MaxSteps"/> commands.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown with the line number if a command fails or the step limit is reached.</exception>
        public void Run()
        {
            ResetProgram();
            int steps = 0;
            while (Commandsleft())
            {
                Command current = commands[PC];
                if (++steps > MaxSteps)
                    throw new StoredProgramException($"Runtime error at line {current.LineNumber}: the program was stopped after {MaxSteps} steps. Is there a loop that never ends?");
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