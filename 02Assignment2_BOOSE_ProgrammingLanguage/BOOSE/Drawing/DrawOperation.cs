namespace BOOSE.Drawing
{
    /// <summary>
    /// One drawing step recorded by <see cref="RecordingCanvas"/>, e.g. "circle of radius 50 at
    /// (100,100) in #00ff00". A front end that can't use System.Drawing (such as a web page)
    /// replays these steps on its own canvas.
    /// </summary>
    /// <param name="Kind">What to draw: "line", "circle", "rect", "tri" or "text".</param>
    /// <param name="X">The pen's X position when the step was drawn (for a line, the start).</param>
    /// <param name="Y">The pen's Y position when the step was drawn (for a line, the start).</param>
    /// <param name="Width">For a line, the end X; for a circle, the radius; for a rect or tri, the width.</param>
    /// <param name="Height">For a line, the end Y; for a rect or tri, the height; otherwise 0.</param>
    /// <param name="Colour">The pen colour as a web colour, e.g. "#ff0000".</param>
    /// <param name="Filled">True if the shape is filled.</param>
    /// <param name="Text">The text to write, for a "text" step; otherwise null.</param>
    public sealed record DrawOperation(string Kind, int X, int Y, int Width, int Height, string Colour, bool Filled, string? Text);
}