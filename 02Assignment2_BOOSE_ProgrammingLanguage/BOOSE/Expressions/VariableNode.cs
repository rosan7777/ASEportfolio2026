namespace BOOSE.Expressions
{
    /// <summary>A variable name used in the expression, e.g. radius.</summary>
    public class VariableNode : ExpressionNode
    {
        /// <summary>The variable name.</summary>
        public string Name { get; }

        /// <summary>Creates a variable node.</summary>
        /// <param name="name">The variable name.</param>
        public VariableNode(string name)
        {
            Name = name;
        }

        /// <summary>Looks up the variable's current value.</summary>
        /// <param name="scope">Where variable values are looked up.</param>
        /// <returns>The value.</returns>
        public override object Evaluate(IVariableScope scope) => scope.GetValue(Name);

        /// <summary>Returns this variable's name.</summary>
        /// <returns>A list with one name.</returns>
        public override IEnumerable<string> VariableNames() => new[] { Name };
    }
}