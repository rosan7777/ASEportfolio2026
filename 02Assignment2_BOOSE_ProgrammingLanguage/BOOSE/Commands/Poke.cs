using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "poke arrayName index = expression": stores a value in one array element,
    /// e.g. "poke nums 5 = 99".
    /// </summary>
    public class Poke : ArrayAccess
    {
        private ExpressionNode? valueNode;

        /// <summary>Splits at "=", parses the array reference and the value expression.</summary>
        /// <exception cref="CommandException">Thrown if "=" is missing or a part is invalid.</exception>
        public override void Compile()
        {
            int equals = ParameterList.IndexOf('=');
            if (equals <= 0)
                throw new CommandException("Invalid poke: it should be 'poke arrayName index = value'.");
            ParseArrayReference(ParameterList.Substring(0, equals));
            valueNode = ParseExpression(ParameterList.Substring(equals + 1));
        }

        /// <summary>Works out the value and stores it in the element.</summary>
        public override void Execute()
        {
            TargetArray.SetElement(Indexes(), valueNode!.Evaluate(Program));
        }
    }
}