using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// Abstract base class for drawing commands that take a fixed number of comma-separated
    /// parameters (e.g. "moveto x, y * 2"). Each parameter can be a number, a variable or an
    /// expression. The count and the expressions are checked at compile time; the values are
    /// worked out at run time. Subclasses only say how many parameters they need and what they
    /// do (Template Method pattern).
    /// </summary>
    public abstract class CanvasCommand : Command
    {
        private ExpressionNode[] parameterNodes = Array.Empty<ExpressionNode>();

        /// <summary>How many parameters this command must have.</summary>
        protected abstract int ExpectedParameterCount { get; }

        /// <summary>The command word, used in error messages, e.g. "moveto".</summary>
        protected abstract string CommandName { get; }

        /// <summary>Splits and counts the parameters, then parses each one as an expression.</summary>
        public override void Compile()
        {
            base.Compile();
            parameterNodes = Parameters.Select(ParseExpression).ToArray();
        }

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

        /// <summary>
        /// Works out one parameter's value and returns it as a whole number, rounded to the
        /// nearest pixel.
        /// </summary>
        /// <param name="index">Which parameter (0 for the first).</param>
        /// <returns>The parameter's value.</returns>
        /// <exception cref="CommandException">Thrown if the value is not a number or is too large.</exception>
        protected int IntParameter(int index)
        {
            object value = parameterNodes[index].Evaluate(Program);
            double rounded = Math.Round(ExpressionNode.ToNumber(value));
            if (double.IsNaN(rounded) || rounded < int.MinValue || rounded > int.MaxValue)
                throw new CommandException($"{ExpressionNode.Format(value)} is too large in the {CommandName} command.");
            return (int)rounded;
        }
    }
}