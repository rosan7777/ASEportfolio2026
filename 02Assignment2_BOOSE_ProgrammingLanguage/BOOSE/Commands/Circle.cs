using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "circle r": draws the outline of a circle of radius r,
    /// centred on the pen position. The pen does not move.
    /// </summary>
    public class Circle : CanvasCommand
    {
        /// <summary>circle needs one parameter: the radius.</summary>
        protected override int ExpectedParameterCount => 1;

        /// <summary>The command word.</summary>
        protected override string CommandName => "circle";

        /// <summary>Draws the circle on the canvas.</summary>
        /// <exception cref="CommandException">Thrown if the radius is negative.</exception>
        public override void Execute()
        {
            int radius = IntParameter(0);
            if (radius < 0)
                throw new CommandException($"Invalid radius {radius} in circle command: it cannot be negative.");
            Canvas.Circle(radius, false);
        }
    }
}