namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "drawto x,y": draws a line from the pen position to (x, y)
    /// and leaves the pen at (x, y).
    /// </summary>
    public class DrawTo : CanvasCommand
    {
        /// <summary>drawto needs two parameters: x and y.</summary>
        protected override int ExpectedParameterCount => 2;

        /// <summary>The command word.</summary>
        protected override string CommandName => "drawto";

        /// <summary>Draws the line on the canvas.</summary>
        public override void Execute()
        {
            Canvas.DrawTo(IntParameter(0), IntParameter(1));
        }
    }
}