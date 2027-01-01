using BOOSE.Commands;

namespace BOOSE.Interfaces
{
    /// <summary>
    /// A command that opens a block which must be closed by a matching "end" line,
    /// e.g. "if ... end if", "while ... end while" or "for ... end for".
    /// The parser uses this interface to match blocks without knowing the concrete classes,
    /// so a new kind of block (such as a method) can be added without changing the parser.
    /// </summary>
    public interface IBlockStart
    {
        /// <summary>The word that must follow "end" to close this block, e.g. "if".</summary>
        string BlockType { get; }

        /// <summary>The line number of the command, used in error messages.</summary>
        int LineNumber { get; }

        /// <summary>Called by the parser when the matching "end" line has been found.</summary>
        /// <param name="end">The end command that closes this block.</param>
        void Close(End end);

        /// <summary>Called at run time when the program reaches the block's "end" line.</summary>
        void OnEnd();
    }
}