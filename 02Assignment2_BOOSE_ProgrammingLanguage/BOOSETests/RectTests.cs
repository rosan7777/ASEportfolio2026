using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for the Rect command (rect w,h).</summary>
[TestClass]
public sealed class RectTests
{
    /// <summary>rect draws a rectangle with its top-left corner at the pen position.</summary>
    [TestMethod]
    public void Rect_DrawsWithTopLeftAtPen()
    {
        FakeCanvas canvas = TestRunner.Run("moveto 150,50\nrect 50,100");

        Assert.AreEqual(1, canvas.Rects.Count);
        Assert.AreEqual((150, 50, 50, 100), canvas.Rects[0]);
    }

    /// <summary>rect does not move the pen.</summary>
    [TestMethod]
    public void Rect_DoesNotMovePen()
    {
        FakeCanvas canvas = TestRunner.Run("moveto 150,50\nrect 50,100");

        Assert.AreEqual(150, canvas.Xpos);
        Assert.AreEqual(50, canvas.Ypos);
    }

    /// <summary>rect with one parameter is a syntax error.</summary>
    [TestMethod]
    public void Rect_WithOneParameter_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("rect 50"));
    }

    /// <summary>A negative width or height is a runtime error.</summary>
    [TestMethod]
    public void Rect_WithNegativeSize_IsRuntimeError()
    {
        Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("rect 50,-10"));
    }
}