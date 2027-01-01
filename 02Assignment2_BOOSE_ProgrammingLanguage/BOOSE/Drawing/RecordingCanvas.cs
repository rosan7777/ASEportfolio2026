using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.Drawing
{
    /// <summary>
    /// An ICanvas that records every drawing step as a <see cref="DrawOperation"/> instead of
    /// drawing pixels. It checks colours and sizes in the same way as the desktop canvas, so a
    /// program gives the same errors whichever front end runs it. Used by the web version,
    /// which replays the steps in the browser.
    /// </summary>
    public sealed class RecordingCanvas : ICanvas
    {
        /// <summary>The most steps one run may record (so a huge drawing can't swamp a web page).</summary>
        public const int MaxOperations = 100_000;

        private readonly List<DrawOperation> operations = new();
        private string colour = "#000000";

        /// <summary>Creates a recording canvas of the given size.</summary>
        /// <param name="width">Width in pixels.</param>
        /// <param name="height">Height in pixels.</param>
        public RecordingCanvas(int width = 640, int height = 480)
        {
            Set(width, height);
        }

        /// <summary>The canvas width in pixels.</summary>
        public int Width { get; private set; }

        /// <summary>The canvas height in pixels.</summary>
        public int Height { get; private set; }

        /// <summary>The pen's current X position.</summary>
        public int Xpos { get; set; }

        /// <summary>The pen's current Y position.</summary>
        public int Ypos { get; set; }

        /// <summary>The steps recorded so far, in the order they were drawn.</summary>
        public IReadOnlyList<DrawOperation> Operations => operations;

        /// <summary>Sets the canvas size, then resets the pen and clears the recorded steps.</summary>
        /// <param name="width">Width in pixels.</param>
        /// <param name="height">Height in pixels.</param>
        /// <exception cref="CanvasException">Thrown if the size is not positive.</exception>
        public void Set(int width, int height)
        {
            if (width <= 0 || height <= 0)
                throw new CanvasException($"Invalid canvas size {width}x{height}.");
            Width = width;
            Height = height;
            Reset();
            Clear();
        }

        /// <summary>Sets the pen colour.</summary>
        /// <param name="red">Red, 0 to 255.</param>
        /// <param name="green">Green, 0 to 255.</param>
        /// <param name="blue">Blue, 0 to 255.</param>
        /// <exception cref="CanvasException">Thrown if any value is outside 0 to 255.</exception>
        public void SetColour(int red, int green, int blue)
        {
            if (!IsChannel(red) || !IsChannel(green) || !IsChannel(blue))
                throw new CanvasException($"Invalid colour {red},{green},{blue}: each value must be 0 to 255.");
            colour = $"#{red:x2}{green:x2}{blue:x2}";
        }

        /// <summary>Moves the pen without drawing.</summary>
        /// <param name="x">New X position.</param>
        /// <param name="y">New Y position.</param>
        public void MoveTo(int x, int y)
        {
            Xpos = x;
            Ypos = y;
        }

        /// <summary>Records a line from the pen position to (x, y) and moves the pen there.</summary>
        /// <param name="x">End X position.</param>
        /// <param name="y">End Y position.</param>
        public void DrawTo(int x, int y)
        {
            Record("line", x, y, false, null);
            Xpos = x;
            Ypos = y;
        }

        /// <summary>Removes every recorded step (the web page clears its canvas before replaying).</summary>
        public void Clear()
        {
            operations.Clear();
        }

        /// <summary>Moves the pen to (0, 0) and sets the colour back to black.</summary>
        public void Reset()
        {
            Xpos = 0;
            Ypos = 0;
            colour = "#000000";
        }

        /// <summary>Records a circle centred on the pen position.</summary>
        /// <param name="radius">The radius in pixels.</param>
        /// <param name="filled">True to fill the circle.</param>
        /// <exception cref="CanvasException">Thrown if the radius is negative.</exception>
        public void Circle(int radius, bool filled)
        {
            if (radius < 0)
                throw new CanvasException($"Invalid circle radius {radius}.");
            Record("circle", radius, 0, filled, null);
        }

        /// <summary>Records a rectangle with its top-left corner at the pen position.</summary>
        /// <param name="width">Width in pixels.</param>
        /// <param name="height">Height in pixels.</param>
        /// <param name="filled">True to fill the rectangle.</param>
        /// <exception cref="CanvasException">Thrown if width or height is negative.</exception>
        public void Rect(int width, int height, bool filled)
        {
            if (width < 0 || height < 0)
                throw new CanvasException($"Invalid rectangle size {width},{height}.");
            Record("rect", width, height, filled, null);
        }

        /// <summary>Records a triangle inside the box whose top-left corner is the pen position.</summary>
        /// <param name="width">Width of the base.</param>
        /// <param name="height">Height of the triangle.</param>
        /// <exception cref="CanvasException">Thrown if width or height is negative.</exception>
        public void Tri(int width, int height)
        {
            if (width < 0 || height < 0)
                throw new CanvasException($"Invalid triangle size {width},{height}.");
            Record("tri", width, height, false, null);
        }

        /// <summary>Records text with its top-left corner at the pen position.</summary>
        /// <param name="text">The text to write.</param>
        public void WriteText(string text)
        {
            Record("text", 0, 0, false, text ?? string.Empty);
        }

        /// <summary>Returns the recorded steps (there is no bitmap on this canvas).</summary>
        /// <returns>The list of <see cref="DrawOperation"/>s.</returns>
        public object getBitmap()
        {
            return Operations;
        }

        /// <summary>Adds one step, using the current pen position and colour.</summary>
        /// <exception cref="CanvasException">Thrown if too many steps have been recorded.</exception>
        private void Record(string kind, int width, int height, bool filled, string? text)
        {
            if (operations.Count >= MaxOperations)
                throw new CanvasException($"The drawing has more than {MaxOperations} steps, which is too many to show.");
            operations.Add(new DrawOperation(kind, Xpos, Ypos, width, height, colour, filled, text));
        }

        /// <summary>Returns true if the value is a valid colour channel (0 to 255).</summary>
        private static bool IsChannel(int value) => value is >= 0 and <= 255;
    }
}