using System.Text.RegularExpressions;
using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// Abstract base class for variable declarations such as "int radius = 50" or "real pi".
    /// At compile time it checks the name, parses the optional starting expression and
    /// registers the variable; at run time it works out the starting value. Subclasses only
    /// say what type they are and how to convert a value (Template Method pattern).
    /// </summary>
    public abstract class VariableDeclaration : Evaluation
    {
        private static readonly Regex NamePattern = new("^[A-Za-z_][A-Za-z0-9_]*$");
        private ExpressionNode? initialValue;

        /// <summary>The type word used in error messages, e.g. "int".</summary>
        protected abstract string TypeName { get; }

        /// <summary>The value a variable has when no starting value is given.</summary>
        protected abstract object DefaultValue { get; }

        /// <summary>Converts a value to this variable's type.</summary>
        /// <param name="value">The value to convert.</param>
        /// <returns>The converted value.</returns>
        protected abstract object ConvertValue(object value);

        /// <summary>
        /// Splits "name = expression" (the expression is optional), checks the name, parses the
        /// expression and registers the variable with the program.
        /// </summary>
        /// <exception cref="CommandException">Thrown for a bad name, a bad expression or an undeclared variable.</exception>
        public override void Compile()
        {
            string name = ParameterList;
            string? expression = null;
            int equals = ParameterList.IndexOf('=');
            if (equals >= 0)
            {
                name = ParameterList.Substring(0, equals).Trim();
                expression = ParameterList.Substring(equals + 1).Trim();
            }

            CheckParameters(new[] { name });
            VarName = name;
            Expression = expression ?? string.Empty;
            if (expression != null)
                initialValue = ParseExpression(expression);
            Value = DefaultValue;
            Program.AddVariable(this);
        }

        /// <summary>Checks that the variable name is a single valid name.</summary>
        /// <param name="Parameters">One parameter: the variable name.</param>
        /// <exception cref="CommandException">Thrown if the name is missing or invalid.</exception>
        public override void CheckParameters(string[] Parameters)
        {
            if (Parameters.Length != 1 || !NamePattern.IsMatch(Parameters[0]))
                throw new CommandException(
                    $"Invalid variable name '{string.Join(",", Parameters)}' in {TypeName} declaration: use letters, digits and _ and start with a letter.");
        }

        /// <summary>Gives the variable its starting value (the default if none was given).</summary>
        public override void Execute()
        {
            SetValue(initialValue == null ? DefaultValue : initialValue.Evaluate(Program));
        }

        /// <summary>Stores a value after converting it to this variable's type.</summary>
        /// <param name="value">The new value.</param>
        public override void SetValue(object value)
        {
            Value = ConvertValue(value);
        }
    }
}