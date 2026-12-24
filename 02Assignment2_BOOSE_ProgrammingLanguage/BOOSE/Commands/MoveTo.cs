namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "moveto x,y": moves the pen to (x, y) without drawing.
    /// </summary>
    public class MoveTo : CanvasCommand
    {
        /// <summary>moveto needs two parameters: x and y.</summary>
        protected override int ExpectedParameterCount => 2;

        /// <summary>The command word.</summary>
        protected override string CommandName => "moveto";

        /// <summary>Moves the canvas pen to the given position.</summary>
        public override void Execute()
        {
            Canvas.MoveTo(IntParameter(0), IntParameter(1));
        }
    }
}