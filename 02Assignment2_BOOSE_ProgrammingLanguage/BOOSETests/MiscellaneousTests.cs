using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>
/// Unit tests for miscellaneous behaviour: stopping loops that never end, and the way
/// syntax errors are listed.
/// </summary>
[TestClass]
public sealed class MiscellaneousTests
{
    /// <summary>A loop that never ends is stopped with a runtime error instead of freezing.</summary>
    [TestMethod]
    public void EndlessLoop_IsStoppedWithRuntimeError()
    {
        var ex = Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("int x = 0\nwhile 1 = 1\nx = x + 1\nend while"));

        Assert.IsTrue(ex.Message.Contains("never ends"));
    }

    /// <summary>A long but finite program still runs under the default step limit.</summary>
    [TestMethod]
    public void LongLoop_UnderLimit_Runs()
    {
        FakeCanvas canvas = TestRunner.Run("int total = 0\nfor i = 1 to 50000\ntotal = total + 1\nend for\nwrite total");

        Assert.AreEqual("50000", canvas.Texts[0].Text);
    }

    /// <summary>The step limit can be changed, and the program stops when it is reached.</summary>
    [TestMethod]
    public void StepLimit_CanBeChanged()
    {
        var program = new StoredProgram(new FakeCanvas()) { MaxSteps = 10 };
        var parser = new Parser(CommandFactory.Instance, program);
        parser.ParseProgram("for i = 1 to 100\ncircle i\nend for");

        Assert.ThrowsExactly<StoredProgramException>(() => program.Run());
    }

    /// <summary>All syntax errors are reported together, in line order.</summary>
    [TestMethod]
    public void SyntaxErrors_AreListedInLineOrder()
    {
        var ex = Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("int x\nwhile x < 10\ncircle 5\nxmoveto 1,1\ncircle"));

        string[] lines = ex.Message.Split(Environment.NewLine);
        Assert.AreEqual(3, lines.Length);
        Assert.IsTrue(lines[0].StartsWith("Line 2:"));
        Assert.IsTrue(lines[1].StartsWith("Line 4:"));
        Assert.IsTrue(lines[2].StartsWith("Line 5:"));
    }

    /// <summary>An if line with an error gives one error, not a second one for its else and end if.</summary>
    [TestMethod]
    public void BrokenIfLine_GivesOnlyOneError()
    {
        var ex = Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("if y < 3\ncircle 1\nelse\ncircle 2\nend if"));

        Assert.AreEqual(1, ex.Message.Split(Environment.NewLine).Length);
        Assert.IsTrue(ex.Message.StartsWith("Line 1:"));
    }
}