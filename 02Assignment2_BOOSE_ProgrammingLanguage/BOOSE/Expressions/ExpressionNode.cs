using System.Globalization;
using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>
    /// One part of a parsed expression tree (Interpreter pattern). An expression such as
    /// "2 * radius + 1" is parsed once into a tree of nodes, then evaluated as often as needed,
    /// which is faster inside loops and lets syntax errors be found at compile time.
    /// </summary>
    public abstract class ExpressionNode
    {
        /// <summary>Works out the value of this node: a double, a string or a bool.</summary>
        /// <param name="scope">Where variable values are looked up.</param>
        /// <returns>The value.</returns>
        public abstract object Evaluate(IVariableScope scope);

        /// <summary>Returns the names of all variables used in this node and its children.</summary>
        /// <returns>The variable names.</returns>
        public abstract IEnumerable<string> VariableNames();

        /// <summary>Converts a value to a double, or throws if it is not a number.</summary>
        /// <param name="value">The value to convert.</param>
        /// <returns>The number.</returns>
        /// <exception cref="CommandException">Thrown if the value is text or true/false.</exception>
        public static double ToNumber(object value)
        {
            return value switch
            {
                int i => i,
                double d => d,
                _ => throw new CommandException($"'{Format(value)}' is not a number.")
            };
        }

        /// <summary>
        /// Formats a value for display: numbers use a dot for decimals and no trailing ".0",
        /// true/false are written as true/false.
        /// </summary>
        /// <param name="value">The value to format.</param>
        /// <returns>The text.</returns>
        public static string Format(object value)
        {
            return value switch
            {
                double d => d.ToString("G15", CultureInfo.InvariantCulture),
                int i => i.ToString(CultureInfo.InvariantCulture),
                bool b => b ? "true" : "false",
                _ => value?.ToString() ?? string.Empty
            };
        }
    }
}