using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "rect w,h": draws the outline of a rectangle of width w and height h
    /// with its top-left corner at the pen position. The pen does not move.
    /// </summary>
    public class Rect : CanvasCommand
    {
        /// <summary>rect needs two parameters: width and height.</summary>
        protected override int ExpectedParameterCount => 2;

        /// <summary>The command word.</summary>
        protected override string CommandName => "rect";

        /// <summary>Draws the rectangle on the canvas.</summary>
        /// <exception cref="CommandException">Thrown if the width or height is negative.</exception>
        public override void Execute()
        {
            int width = IntParameter(0);
            int height = IntParameter(1);
            if (width < 0 || height < 0)
                throw new CommandException($"Invalid size {width},{height} in rect command: width and height cannot be negative.");
            Canvas.Rect(width, height, false);
        }
    }
}