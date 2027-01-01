namespace BOOSE.Storage
{
    /// <summary>
    /// Somewhere BOOSE programs can be saved and loaded by name. The desktop app uses files on
    /// disk; another front end (e.g. a web page) or a unit test can provide its own store
    /// without any change to the code that uses it.
    /// </summary>
    public interface IProgramStore
    {
        /// <summary>Loads the program saved under this name.</summary>
        /// <param name="name">The name (for files, the path).</param>
        /// <returns>The program text.</returns>
        string Load(string name);

        /// <summary>Saves a program under this name, replacing any program already there.</summary>
        /// <param name="name">The name (for files, the path).</param>
        /// <param name="program">The program text.</param>
        void Save(string name, string program);

        /// <summary>Returns true if a program has been saved under this name.</summary>
        /// <param name="name">The name (for files, the path).</param>
        /// <returns>True if it exists.</returns>
        bool Exists(string name);
    }
}