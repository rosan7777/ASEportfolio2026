using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSETests;

/// <summary>
/// A simple IVariableScope backed by a dictionary, so the expression parser can be tested
/// on its own without a StoredProgram.
/// </summary>
public sealed class DictionaryScope : IVariableScope
{
    private readonly Dictionary<string, object> values = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Adds or changes a variable.</summary>
    /// <param name="name">The variable name.</param>
    /// <param name="value">Its value.</param>
    /// <returns>This scope, so calls can be chained.</returns>
    public DictionaryScope With(string name, object value)
    {
        values[name] = value;
        return this;
    }

    /// <summary>Returns a variable's value.</summary>
    /// <param name="name">The variable name.</param>
    /// <returns>The value.</returns>
    /// <exception cref="VarException">Thrown if the variable doesn't exist.</exception>
    public object GetValue(string name) =>
        values.TryGetValue(name, out object? value) ? value : throw new VarException($"Variable '{name}' does not exist.");

    /// <summary>Returns true if the variable exists.</summary>
    /// <param name="name">The variable name.</param>
    /// <returns>True if it exists.</returns>
    public bool VariableExists(string name) => values.ContainsKey(name);
}