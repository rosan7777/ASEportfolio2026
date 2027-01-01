using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for for and end for.</summary>
[TestClass]
public sealed class ForTests
{
    /// <summary>A for loop counts up by the step, including the end value when it is reached.</summary>
    [TestMethod]
    public void For_CountsUpWithStep()
    {
        FakeCanvas canvas = TestRunner.Run("for count = 1 to 10 step 2\ncircle count * 10\nend for");

        CollectionAssert.AreEqual(new[] { 10, 30, 50, 70, 90 }, canvas.Circles.Select(c => c.Radius).ToArray());
    }

    /// <summary>Without a step, a for loop counts up by 1.</summary>
    [TestMethod]
    public void For_WithoutStep_CountsByOne()
    {
        FakeCanvas canvas = TestRunner.Run("for i = 1 to 3\ncircle i\nend for");

        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, canvas.Circles.Select(c => c.Radius).ToArray());
    }

    /// <summary>A negative step counts down.</summary>
    [TestMethod]
    public void For_NegativeStep_CountsDown()
    {
        FakeCanvas canvas = TestRunner.Run("for count = 20 to 14 step -2\ncircle count\nend for");

        CollectionAssert.AreEqual(new[] { 20, 18, 16, 14 }, canvas.Circles.Select(c => c.Radius).ToArray());
    }

    /// <summary>If the start is already past the end, the body never runs.</summary>
    [TestMethod]
    public void For_StartPastEnd_NeverRuns()
    {
        FakeCanvas canvas = TestRunner.Run("for i = 10 to 1\ncircle i\nend for");

        Assert.AreEqual(0, canvas.Circles.Count);
    }

    /// <summary>Two loops can use the same counter name.</summary>
    [TestMethod]
    public void TwoLoops_CanShareCounterName()
    {
        FakeCanvas canvas = TestRunner.Run("for i = 1 to 2\ncircle i\nend for\nfor i = 5 to 6\ncircle i\nend for");

        CollectionAssert.AreEqual(new[] { 1, 2, 5, 6 }, canvas.Circles.Select(c => c.Radius).ToArray());
    }

    /// <summary>A declared variable can be used as the counter, and keeps going after the loop.</summary>
    [TestMethod]
    public void For_WithDeclaredVariable_UsesIt()
    {
        FakeCanvas canvas = TestRunner.Run("int i = 99\nfor i = 1 to 3\nend for\nwrite i");

        Assert.AreEqual("4", canvas.Texts[0].Text);
    }

    /// <summary>The start, end and step can be expressions.</summary>
    [TestMethod]
    public void For_WithExpressions_Works()
    {
        FakeCanvas canvas = TestRunner.Run("int n = 3\nfor i = n - 2 to n * 2 step n\ncircle i\nend for");

        CollectionAssert.AreEqual(new[] { 1, 4 }, canvas.Circles.Select(c => c.Radius).ToArray());
    }

    /// <summary>A step of 0 is a runtime error.</summary>
    [TestMethod]
    public void For_StepZero_IsRuntimeError()
    {
        Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("for i = 1 to 10 step 0\nend for"));
    }

    /// <summary>A badly written for line is a syntax error.</summary>
    /// <param name="line">The bad for line.</param>
    [TestMethod]
    [DataRow("for i = 1 10")]
    [DataRow("for = 1 to 10")]
    [DataRow("for i 1 to 10")]
    public void For_BadFormat_IsSyntaxError(string line)
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run(line + "\nend for"));
    }

    /// <summary>A for without end for is a syntax error.</summary>
    [TestMethod]
    public void For_WithoutEnd_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("for i = 1 to 3\ncircle i"));
    }
}