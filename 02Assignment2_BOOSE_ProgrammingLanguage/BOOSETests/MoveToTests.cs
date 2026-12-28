using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for the MoveTo command (moveto x,y).</summary>
[TestClass]
public sealed class MoveToTests
{
    /// <summary>moveto stores the new pen position in Xpos and Ypos.</summary>
    [TestMethod]
    public void MoveTo_SetsPenPosition()
    {
        FakeCanvas canvas = TestRunner.Run("moveto 100,150");

        Assert.AreEqual(100, canvas.Xpos);
        Assert.AreEqual(150, canvas.Ypos);
    }

    /// <summary>moveto moves the pen without drawing a line.</summary>
    [TestMethod]
    public void MoveTo_DoesNotDraw()
    {
        FakeCanvas canvas = TestRunner.Run("moveto 100,150");

        Assert.AreEqual(0, canvas.Lines.Count);
    }

    /// <summary>moveto with one parameter is a syntax error.</summary>
    [TestMethod]
    public void MoveTo_WithOneParameter_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("moveto 100"));
    }

    /// <summary>
    /// moveto with an undeclared name is now a syntax error (caught at compile time with a
    /// line number) because parameters are parsed as expressions.
    /// </summary>
    [TestMethod]
    public void MoveTo_WithUndeclaredVariable_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("moveto abc,10"));
    }

    /// <summary>moveto accepts variables and expressions as parameters.</summary>
    [TestMethod]
    public void MoveTo_WithExpressions_UsesTheirValues()
    {
        FakeCanvas canvas = TestRunner.Run("int r = 20\nmoveto r * 2, r + 5");

        Assert.AreEqual(40, canvas.Xpos);
        Assert.AreEqual(25, canvas.Ypos);
    }
}