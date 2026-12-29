using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "int name [= expression]": declares a whole-number variable.
    /// Decimal values are truncated towards zero, e.g. 7.9 becomes 7.
    /// </summary>
    public class Int : VariableDeclaration
    {
        /// <summary>The type word.</summary>
        protected override string TypeName => "int";

        /// <summary>An int starts at 0.</summary>
        protected override object DefaultValue => 0;

        /// <summary>Converts a number to an int by dropping the decimal part.</summary>
        /// <param name="value">The value to convert.</param>
        /// <returns>The whole number.</returns>
        /// <exception cref="CommandException">Thrown for text or a number too large for an int.</exception>
        protected override object ConvertValue(object value)
        {
            double number = ExpressionNode.ToNumber(value);
            double whole = Math.Truncate(number);
            if (double.IsNaN(whole) || whole < int.MinValue || whole > int.MaxValue)
                throw new CommandException($"{ExpressionNode.Format(value)} is too large for int variable '{VarName}'.");
            return (int)whole;
        }
    }
}