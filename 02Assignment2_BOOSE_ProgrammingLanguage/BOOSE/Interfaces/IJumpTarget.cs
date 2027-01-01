namespace BOOSE.Interfaces
{
    /// <summary>
    /// A command that the program can jump to when an if (or else if) condition is false:
    /// an "else", an "else if" or an "end if". Each one decides what happens when it is
    /// entered this way, so the if command doesn't need to know which one comes next.
    /// </summary>
    public interface IJumpTarget
    {
        /// <summary>Called instead of Execute() when an earlier condition in the same if was false.</summary>
        void Enter();
    }
}