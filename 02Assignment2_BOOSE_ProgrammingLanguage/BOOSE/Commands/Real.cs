using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "real name [= expression]": declares a decimal (floating-point) variable.
    /// </summary>
    public class Real : VariableDeclaration
    {
        /// <summary>The type word.</summary>
        protected override string TypeName => "real";

        /// <summary>A real starts at 0.0.</summary>
        protected override object DefaultValue => 0.0;

        /// <summary>Converts a number to a double.</summary>
        /// <param name="value">The value to convert.</param>
        /// <returns>The number as a double.</returns>
        protected override object ConvertValue(object value) => ExpressionNode.ToNumber(value);
    }
}