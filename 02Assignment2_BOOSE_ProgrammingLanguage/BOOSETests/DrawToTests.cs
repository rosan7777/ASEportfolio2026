using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for the DrawTo command (drawto x,y).</summary>
[TestClass]
public sealed class DrawToTests
{
    /// <summary>After drawto the pen is at the end of the line.</summary>
    [TestMethod]
    public void DrawTo_MovesPenToEndPoint()
    {
        FakeCanvas canvas = TestRunner.Run("moveto 10,20\ndrawto 110,220");

        Assert.AreEqual(110, canvas.Xpos);
        Assert.AreEqual(220, canvas.Ypos);
    }

    /// <summary>drawto draws one line from the previous pen position.</summary>
    [TestMethod]
    public void DrawTo_DrawsLineFromPreviousPosition()
    {
        FakeCanvas canvas = TestRunner.Run("moveto 10,20\ndrawto 110,220");

        Assert.AreEqual(1, canvas.Lines.Count);
        Assert.AreEqual((10, 20, 110, 220), canvas.Lines[0]);
    }

    /// <summary>drawto with one parameter is a syntax error.</summary>
    [TestMethod]
    public void DrawTo_WithOneParameter_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("drawto 5"));
    }
}