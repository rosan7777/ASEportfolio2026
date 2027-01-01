using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "else" or "else if condition", inside an if block.
    /// It is reached in two ways:
    /// <list type="bullet">
    /// <item>By running on from the end of an earlier branch whose condition was true
    /// (<see cref="Execute"/>): the rest of the if is skipped.</item>
    /// <item>By a jump because every earlier condition was false (<see cref="Enter"/>):
    /// a plain else runs its lines; an else if checks its own condition first.</item>
    /// </list>
    /// </summary>
    public class Else : Command, IJumpTarget
    {
        private ExpressionNode? condition;

        /// <summary>True for "else if condition", false for a plain "else".</summary>
        public bool HasCondition => condition != null;

        /// <summary>The next else, else if or end if, used when this else if's condition is false.</summary>
        public IJumpTarget? Next { get; set; }

        /// <summary>The "end if" of the if this branch belongs to.</summary>
        public End? EndCommand { get; set; }

        /// <summary>Reads "if condition" after the word else, if it is there.</summary>
        /// <exception cref="CommandException">Thrown if there is other text after else, or the condition is invalid.</exception>
        public override void Compile()
        {
            if (ParameterList.Length == 0)
                return;
            string[] parts = ParameterList.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
            CheckParameters(parts);
            condition = ParseExpression(parts[1]);
        }

        /// <summary>Checks that anything after else is "if condition".</summary>
        /// <param name="Parameters">The word "if" and the condition.</param>
        /// <exception cref="CommandException">Thrown if the text after else is not "if condition".</exception>
        public override void CheckParameters(string[] Parameters)
        {
            if (Parameters.Length != 2 || !Parameters[0].Equals("if", StringComparison.OrdinalIgnoreCase))
                throw new CommandException("After 'else' there should be nothing, or 'if condition'.");
        }

        /// <summary>Reached after an earlier branch ran: skips to the line after "end if".</summary>
        public override void Execute()
        {
            Program.PC = EndCommand!.Index + 1;
        }

        /// <summary>Reached because earlier conditions were false: runs this branch, or moves on to the next one.</summary>
        public void Enter()
        {
            if (condition == null || ConditionalCommand.IsTrue(condition.Evaluate(Program)))
                Program.PC = Index + 1;
            else
                Next!.Enter();
        }
    }
}