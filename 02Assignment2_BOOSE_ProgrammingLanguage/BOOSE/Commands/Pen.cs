using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "pen r,g,b" (also "pencolour r,g,b"): sets the colour used by later
    /// drawing commands. Each value must be between 0 and 255.
    /// </summary>
    public class Pen : CanvasCommand
    {
        /// <summary>pen needs three parameters: red, green and blue.</summary>
        protected override int ExpectedParameterCount => 3;

        /// <summary>The command word.</summary>
        protected override string CommandName => "pen";

        /// <summary>Sets the canvas colour.</summary>
        /// <exception cref="CommandException">Thrown if any value is outside 0 to 255.</exception>
        public override void Execute()
        {
            int red = IntParameter(0);
            int green = IntParameter(1);
            int blue = IntParameter(2);
            if (!IsChannel(red) || !IsChannel(green) || !IsChannel(blue))
                throw new CommandException($"Invalid colour {red},{green},{blue} in pen command: each value must be 0 to 255.");
            Canvas.SetColour(red, green, blue);
        }

        /// <summary>True if the value is a valid colour channel (0 to 255).</summary>
        /// <param name="value">The value to check.</param>
        /// <returns>True if 0 to 255.</returns>
        private static bool IsChannel(int value) => value >= 0 && value <= 255;
    }
}