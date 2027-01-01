using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "while condition". The lines up to "end while" run again and again while
    /// the condition is true. The condition is checked before each pass, so the lines may not
    /// run at all.
    /// </summary>
    public class While : ConditionalCommand, IBlockStart
    {
        /// <summary>A while is closed by "end while".</summary>
        public string BlockType => "while";

        /// <summary>The "end while" that closes this loop, once the parser has found it.</summary>
        public End? EndCommand { get; private set; }

        /// <summary>Stores the "end while" so the loop knows where to jump when it finishes.</summary>
        /// <param name="end">The end while command.</param>
        public void Close(End end)
        {
            EndCommand = end;
        }

        /// <summary>Carries on into the loop if the condition is true, otherwise jumps past "end while".</summary>
        public override void Execute()
        {
            if (!ConditionIsTrue())
                Program.PC = EndCommand!.Index + 1;
        }

        /// <summary>At "end while", goes back to this line so the condition is checked again.</summary>
        public void OnEnd()
        {
            Program.PC = Index;
        }
    }
}