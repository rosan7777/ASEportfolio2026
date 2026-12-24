using System.Globalization;
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// Abstract base class for drawing commands that take a fixed number of comma-separated
    /// parameters (e.g. "moveto 100,150"). Checks the parameter count at compile time and
    /// converts parameters to whole numbers at run time. Subclasses only say how many
    /// parameters they need and what they do (Template Method pattern).
    /// </summary>
    public abstract class CanvasCommand : Command
    {
        /// <summary>How many parameters this command must have.</summary>
        protected abstract int ExpectedParameterCount { get; }

        /// <summary>The command word, used in error messages, e.g. "moveto".</summary>
        protected abstract string CommandName { get; }

        /// <summary>
        /// Checks that the command has exactly the expected number of non-empty parameters.
        /// </summary>
        /// <param name="Parameters">The parameters after splitting on commas.</param>
        /// <exception cref="CommandException">Thrown if a parameter is missing or the count is wrong.</exception>
        public override void CheckParameters(string[] Parameters)
        {
            if (Parameters.Length != ExpectedParameterCount)
                throw new CommandException(
                    $"Invalid number of parameters in {CommandName} command: it should have {ExpectedParameterCount} but has {Parameters.Length}.");
            if (Parameters.Any(string.IsNullOrWhiteSpace))
                throw new CommandException($"Missing parameter in {CommandName} command.");
        }

        /// <summary>Returns one parameter as a whole number.</summary>
        /// <param name="index">Which parameter (0 for the first).</param>
        /// <returns>The parameter's value.</returns>
        /// <exception cref="CommandException">Thrown if the parameter is not a whole number.</exception>
        protected int IntParameter(int index)
        {
            string text = Parameters[index];
            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                return value;
            throw new CommandException($"'{text}' is not a whole number in the {CommandName} command.");
        }
    }
}