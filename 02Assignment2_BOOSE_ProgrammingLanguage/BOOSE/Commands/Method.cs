using System.Text.RegularExpressions;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "method [type] name [type param, type param ...]" ... "end method",
    /// e.g. "method int testMethod int one, int two".
    /// <para>
    /// The method's body is skipped when the program reaches it; it only runs when the method
    /// is called with "call". A method with a return type gets a variable with the same name as
    /// the method: the body sets it (testMethod = one * two) and the caller reads it afterwards
    /// (write testMethod). Parameters are int or real variables. Their old values are saved when
    /// the method is called and put back when it returns, so a method can call itself.
    /// </para>
    /// </summary>
    public class Method : Command, IBlockStart
    {
        /// <summary>The most calls that can be waiting to return at once, to catch runaway recursion.</summary>
        public const int MaxCallDepth = 1000;

        private static readonly Regex NamePattern = new("^[A-Za-z_][A-Za-z0-9_]*$");
        private readonly List<Evaluation> parameters = new();
        private readonly Stack<(int ReturnTo, object[] SavedValues)> calls = new();

        /// <summary>The method's name, e.g. "testMethod".</summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>The return type ("int" or "real"), or null if the method returns nothing.</summary>
        public string? ReturnType { get; private set; }

        /// <summary>How many values a call must pass.</summary>
        public int ParameterCount => parameters.Count;

        /// <summary>A method is closed by "end method".</summary>
        public string BlockType => "method";

        /// <summary>The "end method" that closes this method, once the parser has found it.</summary>
        public End? EndCommand { get; private set; }

        /// <summary>
        /// Reads the optional return type, the name and the parameters, declares the return
        /// variable and parameter variables, and registers the method with the program.
        /// </summary>
        /// <exception cref="CommandException">Thrown for a missing or invalid name, type or parameter.</exception>
        public override void Compile()
        {
            string[] header = ParameterList.Split((char[]?)null, 3, StringSplitOptions.RemoveEmptyEntries);
            CheckParameters(header);

            int nameAt = IsType(header[0]) && header.Length > 1 ? 1 : 0;
            ReturnType = nameAt == 1 ? header[0].ToLowerInvariant() : null;
            Name = header[nameAt];
            if (!NamePattern.IsMatch(Name))
                throw new CommandException($"Invalid method name '{Name}'.");
            if (Program.MethodExists(Name))
                throw new CommandException($"Method '{Name}' has already been defined.");

            string parameterText = string.Join(" ", header.Skip(nameAt + 1));
            if (ReturnType != null)
                Declare(ReturnType, Name);
            foreach (string parameter in parameterText.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                string[] parts = parameter.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2 || !IsType(parts[0]))
                    throw new CommandException($"Invalid parameter '{parameter}': it should be 'int name' or 'real name'.");
                parameters.Add(Declare(parts[0], parts[1]));
            }

            Program.AddMethod(this);
        }

        /// <summary>Checks that the method has at least a name.</summary>
        /// <param name="Parameters">The words of the method header.</param>
        /// <exception cref="CommandException">Thrown if there is no name.</exception>
        public override void CheckParameters(string[] Parameters)
        {
            if (Parameters.Length == 0)
                throw new CommandException("A method needs a name, e.g. 'method int area int w, int h'.");
        }

        /// <summary>Stores the "end method" so the method knows where its body finishes.</summary>
        /// <param name="end">The end method command.</param>
        public void Close(End end)
        {
            EndCommand = end;
        }

        /// <summary>Reached when the program runs on into the definition: the body is skipped.</summary>
        public override void Execute()
        {
            Program.PC = EndCommand!.Index + 1;
        }

        /// <summary>
        /// Starts a call: saves the parameters' old values and where to return to, sets the
        /// parameters to the values passed, and jumps into the body.
        /// </summary>
        /// <param name="arguments">The values passed, already worked out by the caller.</param>
        /// <param name="returnTo">The index of the command to carry on with after the method.</param>
        /// <exception cref="CommandException">Thrown if calls are nested too deeply.</exception>
        public void Invoke(object[] arguments, int returnTo)
        {
            if (calls.Count >= MaxCallDepth)
                throw new CommandException($"Method '{Name}' was called more than {MaxCallDepth} times without returning (runaway recursion?).");

            calls.Push((returnTo, parameters.Select(p => p.Value).ToArray()));
            for (int i = 0; i < parameters.Count; i++)
                parameters[i].SetValue(arguments[i]);
            Program.PC = Index + 1;
        }

        /// <summary>At "end method", puts the parameters' old values back and returns to the caller.</summary>
        public void OnEnd()
        {
            if (calls.Count == 0)
                return;
            var (returnTo, savedValues) = calls.Pop();
            for (int i = 0; i < parameters.Count; i++)
                parameters[i].Value = savedValues[i];
            Program.PC = returnTo;
        }

        /// <summary>Returns true if the word is "int" or "real".</summary>
        private static bool IsType(string word) =>
            word.Equals("int", StringComparison.OrdinalIgnoreCase) || word.Equals("real", StringComparison.OrdinalIgnoreCase);

        /// <summary>Declares an int or real variable for the return value or a parameter.</summary>
        private Evaluation Declare(string type, string name)
        {
            VariableDeclaration variable = type.Equals("int", StringComparison.OrdinalIgnoreCase) ? new Int() : new Real();
            variable.LineNumber = LineNumber;
            variable.Set(Program, name);
            variable.Compile();
            return variable;
        }
    }
}