using System.Text.RegularExpressions;
using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "for variable = start to end [step amount]", e.g. "for count = 1 to 10 step 2".
    /// The step can be negative to count down, and is 1 if it is left out. If the variable hasn't
    /// been declared, it is declared as an int. The end and step are worked out once, when the
    /// loop starts.
    /// </summary>
    public class For : Command, IBlockStart
    {
        private static readonly Regex ForPattern = new(
            @"^(?<name>[A-Za-z_][A-Za-z0-9_]*)\s*=\s*(?<from>.+?)\s+to\s+(?<to>.+?)(?:\s+step\s+(?<step>.+))?$",
            RegexOptions.IgnoreCase);

        private Evaluation variable = null!;
        private ExpressionNode fromNode = null!;
        private ExpressionNode toNode = null!;
        private ExpressionNode? stepNode;
        private double toValue;
        private double stepValue;

        /// <summary>A for is closed by "end for".</summary>
        public string BlockType => "for";

        /// <summary>The "end for" that closes this loop, once the parser has found it.</summary>
        public End? EndCommand { get; private set; }

        /// <summary>
        /// Reads the variable, start, end and optional step. Declares the variable as an int if
        /// it doesn't exist yet, so two loops can use the same name.
        /// </summary>
        /// <exception cref="CommandException">Thrown if the line doesn't match the for format or an expression is invalid.</exception>
        public override void Compile()
        {
            Match match = ForPattern.Match(ParameterList);
            if (!match.Success)
                throw new CommandException("Invalid for: it should be 'for variable = start to end [step amount]'.");

            string name = match.Groups["name"].Value;
            fromNode = ParseExpression(match.Groups["from"].Value);
            toNode = ParseExpression(match.Groups["to"].Value);
            stepNode = match.Groups["step"].Success ? ParseExpression(match.Groups["step"].Value) : null;

            if (Program.VariableExists(name))
            {
                variable = Program.GetVariable(name);
                if (variable is ArrayVariable)
                    throw new CommandException($"'{name}' is an array, so it can't be used as a for loop counter.");
            }
            else
            {
                var counter = new Int { LineNumber = LineNumber };
                counter.Set(Program, name);
                counter.Compile();
                variable = counter;
            }
        }

        /// <summary>Parameters are checked in Compile, so this does nothing extra.</summary>
        /// <param name="Parameters">Not used.</param>
        public override void CheckParameters(string[] Parameters)
        {
        }

        /// <summary>Stores the "end for" so the loop knows where to jump.</summary>
        /// <param name="end">The end for command.</param>
        public void Close(End end)
        {
            EndCommand = end;
        }

        /// <summary>
        /// Starts the loop: works out the start, end and step, sets the variable, and skips the
        /// loop completely if the start is already past the end.
        /// </summary>
        /// <exception cref="CommandException">Thrown if the step is 0.</exception>
        public override void Execute()
        {
            double from = ExpressionNode.ToNumber(fromNode.Evaluate(Program));
            toValue = ExpressionNode.ToNumber(toNode.Evaluate(Program));
            stepValue = stepNode == null ? 1 : ExpressionNode.ToNumber(stepNode.Evaluate(Program));
            if (stepValue == 0)
                throw new CommandException("The step of a for loop can't be 0, or it would never finish.");

            variable.SetValue(from);
            if (!InRange())
                Program.PC = EndCommand!.Index + 1;
        }

        /// <summary>At "end for", adds the step and goes back into the loop if the end hasn't been passed.</summary>
        public void OnEnd()
        {
            variable.SetValue(ExpressionNode.ToNumber(variable.Value) + stepValue);
            if (InRange())
                Program.PC = Index + 1;
        }

        /// <summary>Returns true if the variable hasn't gone past the end value yet.</summary>
        private bool InRange()
        {
            double current = ExpressionNode.ToNumber(variable.Value);
            return stepValue > 0 ? current <= toValue : current >= toValue;
        }
    }
}