using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "if condition". If the condition is true, the lines after it run. If not,
    /// the program jumps to the next "else if", "else" or "end if" of this if.
    /// Ifs can be nested, and can be used inside loops.
    /// </summary>
    public class If : ConditionalCommand, IBlockStart
    {
        private readonly List<Else> branches = new();
        private IJumpTarget? firstTarget;

        /// <summary>An if is closed by "end if".</summary>
        public string BlockType => "if";

        /// <summary>The "end if" that closes this if, once the parser has found it.</summary>
        public End? EndCommand { get; private set; }

        /// <summary>
        /// Called by the parser for every "else" or "else if" inside this if, in order.
        /// Each branch is linked to the one before it.
        /// </summary>
        /// <param name="branch">The else or else if command.</param>
        /// <exception cref="CommandException">Thrown if a branch comes after a plain "else".</exception>
        public void AddBranch(Else branch)
        {
            Else? last = branches.LastOrDefault();
            if (last != null && !last.HasCondition)
                throw new CommandException($"'else' can't come after the 'else' on line {last.LineNumber}.");
            if (last == null)
                firstTarget = branch;
            else
                last.Next = branch;
            branches.Add(branch);
        }

        /// <summary>Links the last branch (or the if itself) and every branch to the "end if".</summary>
        /// <param name="end">The end if command.</param>
        public void Close(End end)
        {
            EndCommand = end;
            if (branches.Count == 0)
                firstTarget = end;
            else
                branches[^1].Next = end;
            foreach (Else branch in branches)
                branch.EndCommand = end;
        }

        /// <summary>Runs the lines after the if when the condition is true, otherwise jumps to the next branch.</summary>
        public override void Execute()
        {
            if (!ConditionIsTrue())
                firstTarget!.Enter();
        }

        /// <summary>Nothing needs to happen when an if block ends.</summary>
        public void OnEnd()
        {
        }
    }
}