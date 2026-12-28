using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Abstract base class for commands that work with a named variable: declarations such as
    /// "int total" and assignments such as "total = total + 1".
    /// </summary>
    public abstract class Evaluation : Command, IEvaluation
    {
        /// <summary>The name of the variable, e.g. "total".</summary>
        public string VarName { get; set; } = string.Empty;

        /// <summary>The current value of the variable.</summary>
        public object Value { get; set; } = 0;

        /// <summary>The expression after the "=", e.g. "total + 1". Empty if there is none.</summary>
        public string Expression { get; set; } = string.Empty;

        /// <summary>
        /// Stores a new value in the variable. Subclasses override this to convert the value
        /// to their own type (e.g. an int variable drops the decimal part).
        /// </summary>
        /// <param name="value">The new value.</param>
        public virtual void SetValue(object value)
        {
            Value = value;
        }
    }
}