using BOOSE.Interfaces;

namespace BOOSETests;

/// <summary>
/// Test double for ICanvas. Draws nothing; it just records the pen position, the colour
/// and every line, so tests can check what a BOOSE program did without a window.
/// </summary>
public sealed class FakeCanvas : ICanvas
{
    /// <summary>The pen's X position.</summary>
    public int Xpos { get; set; }

    /// <summary>The pen's Y position.</summary>
    public int Ypos { get; set; }

    /// <summary>Every line drawn, as (from X, from Y, to X, to Y).</summary>
    public List<(int FromX, int FromY, int ToX, int ToY)> Lines { get; } = new();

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

    /// <summary>Does nothing (not recorded yet).</summary>
    public void Circle(int radius, bool filled) { }

    /// <summary>Does nothing (not recorded yet).</summary>
    public void Rect(int width, int height, bool filled) { }

    /// <summary>Does nothing.</summary>
    public void Tri(int width, int height) { }

    /// <summary>Does nothing (not recorded yet).</summary>
    public void WriteText(string text) { }

    /// <summary>Returns a dummy object: there is no real bitmap.</summary>
    public object getBitmap() => new object();
}