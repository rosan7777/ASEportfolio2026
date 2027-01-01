using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// Abstract base class for commands controlled by a condition, such as "if control &lt; 10"
    /// or "while height &gt; 50". The condition is parsed once at compile time and worked out
    /// every time the command runs.
    /// </summary>
    public abstract class ConditionalCommand : Command
    {
        private ExpressionNode? condition;

        /// <summary>
        /// Parses the whole parameter text as one condition. Commas are not split, because a
        /// condition is a single expression.
        /// </summary>
        /// <exception cref="CommandException">Thrown if the condition is missing or invalid.</exception>
        public override void Compile()
        {
            CheckParameters(new[] { ParameterList });
            condition = ParseExpression(ParameterList);
        }

        /// <summary>Checks that a condition has been given.</summary>
        /// <param name="Parameters">One parameter: the condition text.</param>
        /// <exception cref="CommandException">Thrown if the condition is empty.</exception>
        public override void CheckParameters(string[] Parameters)
        {
            if (Parameters.Length != 1 || string.IsNullOrWhiteSpace(Parameters[0]))
                throw new CommandException("A condition is missing, e.g. 'x < 10'.");
        }

        /// <summary>Works out the condition using the current variable values.</summary>
        /// <returns>True if the condition holds.</returns>
        /// <exception cref="CommandException">Thrown if the condition is text rather than true/false or a number.</exception>
        protected bool ConditionIsTrue()
        {
            return IsTrue(condition!.Evaluate(Program));
        }

        /// <summary>
        /// Turns a value into true or false: comparisons give true/false directly, and a number
        /// is true when it isn't zero.
        /// </summary>
        /// <param name="value">The value of a condition.</param>
        /// <returns>True or false.</returns>
        /// <exception cref="CommandException">Thrown for text.</exception>
        public static bool IsTrue(object value)
        {
            return value is bool b ? b : ExpressionNode.ToNumber(value) != 0;
        }
    }
}