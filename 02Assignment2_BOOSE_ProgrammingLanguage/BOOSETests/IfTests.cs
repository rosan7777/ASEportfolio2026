using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for if, else if, else and end if.</summary>
[TestClass]
public sealed class IfTests
{
    /// <summary>When the condition is true, the lines inside the if run.</summary>
    [TestMethod]
    public void If_TrueCondition_RunsBody()
    {
        FakeCanvas canvas = TestRunner.Run("int x = 5\nif x < 10\ncircle 20\nend if");

        Assert.AreEqual(1, canvas.Circles.Count);
    }

    /// <summary>When the condition is false, the lines inside the if are skipped.</summary>
    [TestMethod]
    public void If_FalseCondition_SkipsBody()
    {
        FakeCanvas canvas = TestRunner.Run("int x = 50\nif x < 10\ncircle 20\nend if\nrect 5,5");

        Assert.AreEqual(0, canvas.Circles.Count);
        Assert.AreEqual(1, canvas.Rects.Count);
    }

    /// <summary>if/else runs exactly one of the two branches.</summary>
    /// <param name="value">The value of x.</param>
    /// <param name="expectedRadius">The circle the program should draw.</param>
    [TestMethod]
    [DataRow(5, 20)]
    [DataRow(50, 100)]
    public void IfElse_RunsOneBranch(int value, int expectedRadius)
    {
        FakeCanvas canvas = TestRunner.Run($"int x = {value}\nif x < 10\ncircle 20\nelse\ncircle 100\nend if");

        Assert.AreEqual(1, canvas.Circles.Count);
        Assert.AreEqual(expectedRadius, canvas.Circles[0].Radius);
    }

    /// <summary>else if picks the first branch whose condition is true.</summary>
    /// <param name="value">The value of x.</param>
    /// <param name="expectedRadius">The circle the program should draw.</param>
    [TestMethod]
    [DataRow(1, 10)]
    [DataRow(15, 20)]
    [DataRow(25, 30)]
    [DataRow(99, 40)]
    public void ElseIf_PicksFirstTrueBranch(int value, int expectedRadius)
    {
        string program = $"int x = {value}\nif x < 10\ncircle 10\nelse if x < 20\ncircle 20\nelse if x < 30\ncircle 30\nelse\ncircle 40\nend if";

        FakeCanvas canvas = TestRunner.Run(program);

        Assert.AreEqual(1, canvas.Circles.Count);
        Assert.AreEqual(expectedRadius, canvas.Circles[0].Radius);
    }

    /// <summary>Ifs can be nested inside each other.</summary>
    [TestMethod]
    public void NestedIf_Works()
    {
        FakeCanvas canvas = TestRunner.Run("int x = 3\nif x < 10\nif x < 5\npen 255,0,0\nelse\npen 0,0,255\nend if\ncircle 20\nend if");

        Assert.AreEqual((255, 0, 0), canvas.Colour);
        Assert.AreEqual(1, canvas.Circles.Count);
    }

    /// <summary>An if without end if is a syntax error.</summary>
    [TestMethod]
    public void If_WithoutEnd_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("int x\nif x < 10\ncircle 20"));
    }

    /// <summary>end if without an if is a syntax error.</summary>
    [TestMethod]
    public void EndIf_WithoutIf_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("circle 20\nend if"));
    }

    /// <summary>else outside an if is a syntax error.</summary>
    [TestMethod]
    public void Else_WithoutIf_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("else\ncircle 20"));
    }

    /// <summary>A second plain else in the same if is a syntax error.</summary>
    [TestMethod]
    public void TwoElses_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("int x\nif x < 1\ncircle 1\nelse\ncircle 2\nelse\ncircle 3\nend if"));
    }

    /// <summary>An if with no condition is a syntax error.</summary>
    [TestMethod]
    public void If_WithoutCondition_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("if\ncircle 20\nend if"));
    }

    /// <summary>Closing an if with end while is a syntax error.</summary>
    [TestMethod]
    public void If_ClosedByEndWhile_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("int x\nif x < 10\ncircle 20\nend while"));
    }
}