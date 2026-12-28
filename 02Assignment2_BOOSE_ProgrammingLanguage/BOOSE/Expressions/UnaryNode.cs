namespace BOOSE.Expressions
{
    /// <summary>A minus or plus sign in front of a value, e.g. -radius.</summary>
    public class UnaryNode : ExpressionNode
    {
        private readonly char op;
        private readonly ExpressionNode operand;

        /// <summary>Creates a unary node.</summary>
        /// <param name="op">'-' or '+'.</param>
        /// <param name="operand">The value the sign applies to.</param>
        public UnaryNode(char op, ExpressionNode operand)
        {
            this.op = op;
            this.operand = operand;
        }

        /// <summary>Returns the value, negated for '-'.</summary>
        /// <param name="scope">Where variable values are looked up.</param>
        /// <returns>The number.</returns>
        public override object Evaluate(IVariableScope scope)
        {
            double value = ToNumber(operand.Evaluate(scope));
            return op == '-' ? -value : value;
        }

        /// <summary>Returns the variables used by the operand.</summary>
        /// <returns>The variable names.</returns>
        public override IEnumerable<string> VariableNames() => operand.VariableNames();
    }
}