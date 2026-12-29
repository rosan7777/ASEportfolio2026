namespace BOOSE.Expressions
{
    /// <summary>
    /// Something that can look up the current value of a variable by name. The expression
    /// evaluator only depends on this interface, so it can be used with a StoredProgram or,
    /// in unit tests, with a simple dictionary.
    /// </summary>
    public interface IVariableScope
    {
        /// <summary>Returns the current value of a variable (an int, double or string).</summary>
        /// <param name="name">The variable name.</param>
        /// <returns>The variable's value.</returns>
        object GetValue(string name);

        /// <summary>Returns true if a variable with this name exists.</summary>
        /// <param name="name">The variable name.</param>
        /// <returns>True if it exists.</returns>
        bool VariableExists(string name);
    }
}