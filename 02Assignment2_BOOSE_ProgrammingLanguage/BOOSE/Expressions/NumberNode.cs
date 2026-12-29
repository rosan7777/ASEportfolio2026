namespace BOOSE.Expressions
{
    /// <summary>A number written in the expression, e.g. 15.5.</summary>
    public class NumberNode : ExpressionNode
    {
        private readonly double value;

        /// <summary>Creates a number node.</summary>
        /// <param name="value">The number.</param>
        public NumberNode(double value)
        {
            this.value = value;
        }

        /// <summary>Returns the number.</summary>
        /// <param name="scope">Not used.</param>
        /// <returns>The number as a double.</returns>
        public override object Evaluate(IVariableScope scope) => value;

        /// <summary>A number uses no variables.</summary>
        /// <returns>An empty list.</returns>
        public override IEnumerable<string> VariableNames() => Enumerable.Empty<string>();
    }
}