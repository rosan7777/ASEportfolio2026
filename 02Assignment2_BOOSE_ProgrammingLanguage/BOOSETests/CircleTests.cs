using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for the Circle command (circle r).</summary>
[TestClass]
public sealed class CircleTests
{
    /// <summary>circle draws a circle centred on the pen position with the given radius.</summary>
    [TestMethod]
    public void Circle_DrawsCentredOnPen()
    {
        FakeCanvas canvas = TestRunner.Run("moveto 100,100\ncircle 50");

        Assert.AreEqual(1, canvas.Circles.Count);
        Assert.AreEqual((100, 100, 50), canvas.Circles[0]);
    }

    /// <summary>circle does not move the pen.</summary>
    [TestMethod]
    public void Circle_DoesNotMovePen()
    {
        FakeCanvas canvas = TestRunner.Run("moveto 100,100\ncircle 50");

        Assert.AreEqual(100, canvas.Xpos);
        Assert.AreEqual(100, canvas.Ypos);
    }

    /// <summary>circle with no radius is a syntax error.</summary>
    [TestMethod]
    public void Circle_WithNoParameters_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("circle"));
    }

    /// <summary>circle with two parameters is a syntax error.</summary>
    [TestMethod]
    public void Circle_WithTwoParameters_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("circle 10,20"));
    }

    /// <summary>A negative radius is a runtime error.</summary>
    [TestMethod]
    public void Circle_WithNegativeRadius_IsRuntimeError()
    {
        Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("circle -5"));
    }
}