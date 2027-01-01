using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "call name [values]", e.g. "call testMethod 10 15". The values can be
    /// separated by spaces (as in the BOOSE guide) or by commas, which allows expressions
    /// with spaces in them, e.g. "call area width * 2, height". A method with one parameter
    /// takes the whole text as one expression, e.g. "call ring i * 10".
    /// </summary>
    public class Call : Command
    {
        private Method method = null!;
        private ExpressionNode[] arguments = Array.Empty<ExpressionNode>();

        /// <summary>
        /// Finds the method, splits the values and checks there are as many as the method needs.
        /// </summary>
        /// <exception cref="CommandException">Thrown if the method isn't defined or the number of values is wrong.</exception>
        public override void Compile()
        {
            string[] parts = ParameterList.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
            CheckParameters(parts);
            if (!Program.MethodExists(parts[0]))
                throw new CommandException($"Method '{parts[0]}' has not been defined.");
            method = Program.GetMethod(parts[0]);

            string values = parts.Length > 1 ? parts[1] : string.Empty;
            string[] texts;
            if (values.Length == 0)
                texts = Array.Empty<string>();
            else if (values.Contains(','))
                texts = values.Split(',', StringSplitOptions.TrimEntries);
            else if (method.ParameterCount == 1)
                texts = new[] { values };          // one parameter: the whole text is one expression, e.g. "call ring i * 10"
            else
                texts = values.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (texts.Length != method.ParameterCount)
                throw new CommandException($"Method '{method.Name}' needs {method.ParameterCount} value(s) but was given {texts.Length}.");
            arguments = texts.Select(ParseExpression).ToArray();
        }

        /// <summary>Checks that a method name has been given.</summary>
        /// <param name="Parameters">The method name and the values.</param>
        /// <exception cref="CommandException">Thrown if there is no method name.</exception>
        public override void CheckParameters(string[] Parameters)
        {
            if (Parameters.Length == 0)
                throw new CommandException("'call' needs a method name, e.g. 'call testMethod 10 15'.");
        }

        /// <summary>Works out the values, then starts the method. It returns to the line after this one.</summary>
        public override void Execute()
        {
            object[] values = arguments.Select(a => a.Evaluate(Program)).ToArray();
            method.Invoke(values, Program.PC);
        }
    }
}