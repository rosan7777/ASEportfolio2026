using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSEApp
{
    /// <summary>
    /// WinForms implementation of ICanvas. Draws on an off-screen Bitmap with System.Drawing,
    /// keeps the pen position and colour, and gives the Bitmap to the form through getBitmap().
    /// </summary>
    public sealed class AppCanvas : ICanvas, IDisposable
    {
        private Font textFont = new("Segoe UI", 22F, FontStyle.Bold);
        private Bitmap? bitmap;
        private Graphics? graphics;
        private Color penColour = Color.Black;

        /// <summary>The colour used when the canvas is cleared.</summary>
        public Color BackgroundColour { get; set; } = Color.LightGray;

        /// <summary>
        /// The font used by WriteText. Defaults to large bold Segoe UI. Setting a new font
        /// releases the old one.
        /// </summary>
        public Font TextFont
        {
            get => textFont;
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                if (!ReferenceEquals(value, textFont))
                {
                    textFont.Dispose();
                    textFont = value;
                }
            }
        }

        /// <summary>The pen's current X position.</summary>
        public int Xpos { get; set; }

        /// <summary>The pen's current Y position.</summary>
        public int Ypos { get; set; }

        /// <summary>Creates a canvas of the given size.</summary>
        /// <param name="width">Width in pixels.</param>
        /// <param name="height">Height in pixels.</param>
        public AppCanvas(int width, int height)
        {
            Set(width, height);
        }

        /// <summary>Creates (or re-creates) the drawing surface, then resets and clears it.</summary>
        /// <param name="width">Width in pixels.</param>
        /// <param name="height">Height in pixels.</param>
        /// <exception cref="CanvasException">Thrown if the size is not positive.</exception>
        public void Set(int width, int height)
        {
            if (width <= 0 || height <= 0)
                throw new CanvasException($"Invalid canvas size {width}x{height}.");
            graphics?.Dispose();
            bitmap?.Dispose();
            bitmap = new Bitmap(width, height);
            graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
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
            penColour = Color.FromArgb(red, green, blue);
        }

        /// <summary>Moves the pen without drawing.</summary>
        /// <param name="x">New X position.</param>
        /// <param name="y">New Y position.</param>
        public void MoveTo(int x, int y)
        {
            Xpos = x;
            Ypos = y;
        }

        /// <summary>Draws a line from the pen position to (x, y) and moves the pen there.</summary>
        /// <param name="x">End X position.</param>
        /// <param name="y">End Y position.</param>
        public void DrawTo(int x, int y)
        {
            using var pen = new Pen(penColour);
            Surface.DrawLine(pen, Xpos, Ypos, x, y);
            Xpos = x;
            Ypos = y;
        }

        /// <summary>Fills the whole canvas with the background colour.</summary>
        public void Clear()
        {
            Surface.Clear(BackgroundColour);
        }

        /// <summary>Moves the pen to (0, 0) and sets the colour back to black.</summary>
        public void Reset()
        {
            Xpos = 0;
            Ypos = 0;
            penColour = Color.Black;
        }

        /// <summary>Draws a circle centred on the pen position.</summary>
        /// <param name="radius">The radius in pixels.</param>
        /// <param name="filled">True to fill the circle.</param>
        /// <exception cref="CanvasException">Thrown if the radius is negative.</exception>
        public void Circle(int radius, bool filled)
        {
            if (radius < 0)
                throw new CanvasException($"Invalid circle radius {radius}.");
            if (filled)
            {
                using var brush = new SolidBrush(penColour);
                Surface.FillEllipse(brush, Xpos - radius, Ypos - radius, radius * 2, radius * 2);
            }
            else
            {
                using var pen = new Pen(penColour);
                Surface.DrawEllipse(pen, Xpos - radius, Ypos - radius, radius * 2, radius * 2);
            }
        }

        /// <summary>Draws a rectangle with its top-left corner at the pen position.</summary>
        /// <param name="width">Width in pixels.</param>
        /// <param name="height">Height in pixels.</param>
        /// <param name="filled">True to fill the rectangle.</param>
        /// <exception cref="CanvasException">Thrown if width or height is negative.</exception>
        public void Rect(int width, int height, bool filled)
        {
            if (width < 0 || height < 0)
                throw new CanvasException($"Invalid rectangle size {width},{height}.");
            if (filled)
            {
                using var brush = new SolidBrush(penColour);
                Surface.FillRectangle(brush, Xpos, Ypos, width, height);
            }
            else
            {
                using var pen = new Pen(penColour);
                Surface.DrawRectangle(pen, Xpos, Ypos, width, height);
            }
        }

        /// <summary>
        /// Draws a triangle inside the box whose top-left corner is the pen position:
        /// the apex is at the top centre and the base along the bottom.
        /// </summary>
        /// <param name="width">Width of the base.</param>
        /// <param name="height">Height of the triangle.</param>
        /// <exception cref="CanvasException">Thrown if width or height is negative.</exception>
        public void Tri(int width, int height)
        {
            if (width < 0 || height < 0)
                throw new CanvasException($"Invalid triangle size {width},{height}.");
            Point[] points =
            {
                new(Xpos + width / 2, Ypos),
                new(Xpos, Ypos + height),
                new(Xpos + width, Ypos + height)
            };
            using var pen = new Pen(penColour);
            Surface.DrawPolygon(pen, points);
        }

        /// <summary>Writes text in <see cref="TextFont"/> with its top-left corner at the pen position.</summary>
        /// <param name="text">The text to write.</param>
        public void WriteText(string text)
        {
            using var brush = new SolidBrush(penColour);
            Surface.DrawString(text ?? string.Empty, textFont, brush, Xpos, Ypos);
        }

        /// <summary>Returns the Bitmap being drawn on, for the form to display.</summary>
        /// <returns>The Bitmap, as an object so the interface stays UI-independent.</returns>
        /// <exception cref="CanvasException">Thrown if the canvas has not been set up.</exception>
        public object getBitmap()
        {
            return bitmap ?? throw new CanvasException("The canvas has not been set up.");
        }

        /// <summary>Releases the Bitmap, Graphics and Font.</summary>
        public void Dispose()
        {
            graphics?.Dispose();
            bitmap?.Dispose();
            textFont.Dispose();
        }

        /// <summary>The Graphics object to draw with, or an error if Set() was never called.</summary>
        private Graphics Surface => graphics ?? throw new CanvasException("The canvas has not been set up.");

        /// <summary>True if the value is a valid colour channel (0 to 255).</summary>
        private static bool IsChannel(int value) => value >= 0 && value <= 255;
    }
}