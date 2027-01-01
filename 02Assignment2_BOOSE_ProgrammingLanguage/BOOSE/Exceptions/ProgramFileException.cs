namespace BOOSE.Exceptions
{
    /// <summary>
    /// Exception thrown when a BOOSE program can't be loaded or saved, e.g. the file doesn't
    /// exist, the name is empty, or the disk refuses the write. It extends the provided
    /// BOOSEException hierarchy, so a front end that catches BOOSEException also catches this.
    /// </summary>
    public class ProgramFileException : BOOSEException
    {
        /// <summary>Creates the exception with a message for the user.</summary>
        /// <param name="msg">What went wrong.</param>
        public ProgramFileException(string msg) : base(msg)
        {
        }
    }
}