using System.Text;
using BOOSE.Exceptions;

namespace BOOSE.Storage
{
    /// <summary>
    /// Saves and loads BOOSE programs as text files (normally with the .boose extension).
    /// Files are written as UTF-8 so characters such as the pound sign survive, and any problem is reported
    /// as a <see cref="ProgramFileException"/> with a message the user can understand.
    /// </summary>
    public class FileProgramStore : IProgramStore
    {
        /// <summary>The extension used for BOOSE program files.</summary>
        public const string Extension = ".boose";

        /// <summary>The largest file that will be loaded (1 MB), so a wrong file can't fill the editor.</summary>
        public const long MaxFileSize = 1024 * 1024;

        /// <summary>Loads the program from a file.</summary>
        /// <param name="name">The file path.</param>
        /// <returns>The program text.</returns>
        /// <exception cref="ProgramFileException">Thrown if the path is empty, the file doesn't exist, is too big or can't be read.</exception>
        public string Load(string name)
        {
            string path = CheckPath(name);
            if (!File.Exists(path))
                throw new ProgramFileException($"The file '{path}' does not exist.");
            try
            {
                if (new FileInfo(path).Length > MaxFileSize)
                    throw new ProgramFileException($"The file '{Path.GetFileName(path)}' is too big to be a BOOSE program (over 1 MB).");
                return File.ReadAllText(path, Encoding.UTF8);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new ProgramFileException($"The file '{Path.GetFileName(path)}' could not be read: {ex.Message}");
            }
        }

        /// <summary>Saves the program to a file, replacing it if it already exists.</summary>
        /// <param name="name">The file path.</param>
        /// <param name="program">The program text.</param>
        /// <exception cref="ProgramFileException">Thrown if the path is empty or the file can't be written.</exception>
        public void Save(string name, string program)
        {
            string path = CheckPath(name);
            try
            {
                File.WriteAllText(path, program ?? string.Empty, new UTF8Encoding(false));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new ProgramFileException($"The file '{Path.GetFileName(path)}' could not be saved: {ex.Message}");
            }
        }

        /// <summary>Returns true if the file exists.</summary>
        /// <param name="name">The file path.</param>
        /// <returns>True if it exists.</returns>
        public bool Exists(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && File.Exists(name.Trim());
        }

        /// <summary>Checks the path isn't empty and contains no invalid characters.</summary>
        /// <exception cref="ProgramFileException">Thrown if the path can't be used.</exception>
        private static string CheckPath(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ProgramFileException("No file name was given.");
            string path = name.Trim();
            if (path.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
                throw new ProgramFileException($"'{path}' is not a valid file name.");
            return path;
        }
    }
}
}