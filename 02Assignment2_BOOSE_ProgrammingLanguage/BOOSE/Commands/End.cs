using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "end if", "end while", "end for" or "end method". The parser links it to the command
    /// that opened the block. When it runs, it lets that command decide what happens next:
    /// a loop jumps back, an if just carries on.
    /// </summary>
    public class End : Command, IJumpTarget
    {
        private static readonly string[] BlockTypes = { "if", "while", "for", "method" };

        /// <summary>The kind of block this line closes, e.g. "while".</summary>
        public string BlockType { get; private set; } = string.Empty;

        /// <summary>The command that opened the block, set by the parser.</summary>
        public IBlockStart? Start { get; set; }

        /// <summary>Reads and checks the block type after the word end.</summary>
        /// <exception cref="CommandException">Thrown if the block type is missing or unknown.</exception>
        public override void Compile()
        {
            CheckParameters(new[] { ParameterList });
            BlockType = ParameterList.ToLowerInvariant();
        }

        /// <summary>Checks that end is followed by if, while, for or method.</summary>
        /// <param name="Parameters">One parameter: the block type.</param>
        /// <exception cref="CommandException">Thrown if it isn't one of the known block types.</exception>
        public override void CheckParameters(string[] Parameters)
        {
            if (Parameters.Length != 1 || !BlockTypes.Contains(Parameters[0], StringComparer.OrdinalIgnoreCase))
                throw new CommandException($"'end' must be followed by {string.Join(", ", BlockTypes)}.");
        }

        /// <summary>Lets the command that opened the block decide what happens (loop again or carry on).</summary>
        public override void Execute()
        {
            Start!.OnEnd();
        }

        /// <summary>Reached because every condition of an if was false: carries on after this line.</summary>
        public void Enter()
        {
            Program.PC = Index + 1;
        }
    }
}