using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "write text": draws text at the pen position. Everything after "write"
    /// is one parameter, so commas inside the text are kept. Surrounding double quotes are removed.
    /// </summary>
    public class Write : Command
    {
        /// <summary>The text to draw, worked out at compile time.</summary>
        private string text = string.Empty;

        /// <summary>
        /// Treats the whole parameter text as one parameter (no splitting on commas),
        /// checks it and removes surrounding quotes.
        /// </summary>
        public override void Compile()
        {
            CheckParameters(new[] { ParameterList });
            text = Unquote(ParameterList);
        }

        /// <summary>Checks that there is something to write.</summary>
        /// <param name="Parameters">The single parameter (the whole text).</param>
        /// <exception cref="CommandException">Thrown if there is nothing to write.</exception>
        public override void CheckParameters(string[] Parameters)
        {
            if (Parameters.Length != 1 || string.IsNullOrWhiteSpace(Parameters[0]))
                throw new CommandException("Invalid number of parameters in write command: it needs something to write.");
        }

        /// <summary>Draws the text on the canvas at the pen position.</summary>
        public override void Execute()
        {
            Canvas.WriteText(text);
        }

        /// <summary>Removes one pair of surrounding double quotes, if there are any.</summary>
        /// <param name="value">The raw parameter text.</param>
        /// <returns>The text without its surrounding quotes.</returns>
        private static string Unquote(string value)
        {
            string trimmed = value.Trim();
            if (trimmed.Length >= 2 && trimmed.StartsWith('"') && trimmed.EndsWith('"'))
                return trimmed.Substring(1, trimmed.Length - 2);
            return trimmed;
        }
    }
}