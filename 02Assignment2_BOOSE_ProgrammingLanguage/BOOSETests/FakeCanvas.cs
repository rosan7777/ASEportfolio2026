using BOOSE.Interfaces;

namespace BOOSETests;

/// <summary>
/// Test double for ICanvas. Draws nothing; it records the pen position, the colour,
/// and every line, circle, rectangle and piece of text, so tests can check what a
/// BOOSE program did without a window.
/// </summary>
public sealed class FakeCanvas : ICanvas
{
    /// <summary>The pen's X position.</summary>
    public int Xpos { get; set; }

    /// <summary>The pen's Y position.</summary>
    public int Ypos { get; set; }

    /// <summary>Every line drawn, as (from X, from Y, to X, to Y).</summary>
    public List<(int FromX, int FromY, int ToX, int ToY)> Lines { get; } = new();

    /// <summary>Every circle drawn, as (centre X, centre Y, radius).</summary>
    public List<(int X, int Y, int Radius)> Circles { get; } = new();

    /// <summary>Every rectangle drawn, as (left X, top Y, width, height).</summary>
    public List<(int X, int Y, int Width, int Height)> Rects { get; } = new();

    /// <summary>Every piece of text written, as (X, Y, text).</summary>
    public List<(int X, int Y, string Text)> Texts { get; } = new();

    /// <summary>The last colour set.</summary>
    public (int Red, int Green, int Blue) Colour { get; private set; }

    /// <summary>Does nothing: the fake canvas has no size.</summary>
    public void Set(int width, int height) { }

    /// <summary>Records the colour.</summary>
    public void SetColour(int red, int green, int blue) => Colour = (red, green, blue);

    /// <summary>Records the new pen position.</summary>
    public void MoveTo(int x, int y)
    {
        Xpos = x;
        Ypos = y;
    }

    /// <summary>Records a line from the pen to (x, y) and moves the pen there.</summary>
    public void DrawTo(int x, int y)
    {
        Lines.Add((Xpos, Ypos, x, y));
        Xpos = x;
        Ypos = y;
    }

    /// <summary>Does nothing.</summary>
    public void Clear() { }

    /// <summary>Moves the pen back to (0, 0).</summary>
    public void Reset()
    {
        Xpos = 0;
        Ypos = 0;
    }

    /// <summary>Records a circle centred on the pen position.</summary>
    public void Circle(int radius, bool filled) => Circles.Add((Xpos, Ypos, radius));

    /// <summary>Records a rectangle with its top-left corner at the pen position.</summary>
    public void Rect(int width, int height, bool filled) => Rects.Add((Xpos, Ypos, width, height));

    /// <summary>Does nothing.</summary>
    public void Tri(int width, int height) { }

    /// <summary>Records text written at the pen position.</summary>
    public void WriteText(string text) => Texts.Add((Xpos, Ypos, text));

    /// <summary>Returns a dummy object: there is no real bitmap.</summary>
    public object getBitmap() => new object();
}