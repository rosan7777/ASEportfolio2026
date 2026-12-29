namespace BOOSE.Expressions
{
    /// <summary>Text written in double quotes in the expression, e.g. "£".</summary>
    public class StringNode : ExpressionNode
    {
        private readonly string text;

        /// <summary>Creates a text node.</summary>
        /// <param name="text">The text, without the quotes.</param>
        public StringNode(string text)
        {
            this.text = text;
        }

        /// <summary>Returns the text.</summary>
        /// <param name="scope">Not used.</param>
        /// <returns>The text.</returns>
        public override object Evaluate(IVariableScope scope) => text;

        /// <summary>Text uses no variables.</summary>
        /// <returns>An empty list.</returns>
        public override IEnumerable<string> VariableNames() => Enumerable.Empty<string>();
    }
}