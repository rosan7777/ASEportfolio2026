using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "write expression": draws the value of an expression at the pen position,
    /// e.g. write "Hello", write length * width, write "£" + price. Everything after "write" is
    /// one expression, so commas inside text are kept.
    /// </summary>
    public class Write : Command
    {
        /// <summary>The parsed expression, evaluated each time the command runs.</summary>
        private ExpressionNode? expression;

        /// <summary>Treats the whole parameter text as one expression and parses it.</summary>
        public override void Compile()
        {
            CheckParameters(new[] { ParameterList });
            expression = ParseExpression(ParameterList);
        }

        /// <summary>Checks that there is something to write.</summary>
        /// <param name="Parameters">The single parameter (the whole expression).</param>
        /// <exception cref="CommandException">Thrown if there is nothing to write.</exception>
        public override void CheckParameters(string[] Parameters)
        {
            if (Parameters.Length != 1 || string.IsNullOrWhiteSpace(Parameters[0]))
                throw new CommandException("Invalid number of parameters in write command: it needs something to write.");
        }

        /// <summary>Works out the expression's current value and draws it as text.</summary>
        public override void Execute()
        {
            Canvas.WriteText(ExpressionNode.Format(expression!.Evaluate(Program)));
        }
    }
}