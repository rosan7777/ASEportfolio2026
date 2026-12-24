using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for the Parser: multi-line programs, comments and syntax errors.</summary>
[TestClass]
public sealed class ParserTests
{
    /// <summary>A multi-line program runs every line in order (draws a square).</summary>
    [TestMethod]
    public void MultiLineProgram_RunsEveryLineInOrder()
    {
        FakeCanvas canvas = TestRunner.Run(
            "moveto 0,0\ndrawto 100,0\ndrawto 100,100\ndrawto 0,100\ndrawto 0,0");

        Assert.AreEqual(4, canvas.Lines.Count);
        Assert.AreEqual((0, 100, 0, 0), canvas.Lines[3]);
        Assert.AreEqual(0, canvas.Xpos);
        Assert.AreEqual(0, canvas.Ypos);
    }

    /// <summary>Comment lines and blank lines are skipped.</summary>
    [TestMethod]
    public void CommentsAndBlankLines_AreSkipped()
    {
        FakeCanvas canvas = TestRunner.Run("* a comment\n\nmoveto 5,6\n");

        Assert.AreEqual(5, canvas.Xpos);
        Assert.AreEqual(6, canvas.Ypos);
    }

    /// <summary>Windows line endings (\r\n) work the same as \n.</summary>
    [TestMethod]
    public void WindowsLineEndings_AreHandled()
    {
        FakeCanvas canvas = TestRunner.Run("moveto 1,2\r\ndrawto 3,4");

        Assert.AreEqual(3, canvas.Xpos);
        Assert.AreEqual(4, canvas.Ypos);
    }

    /// <summary>An unknown command is reported with its line number.</summary>
    [TestMethod]
    public void UnknownCommand_ReportsLineNumber()
    {
        var ex = Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("moveto 1,1\nxmoveto 2,2"));

        Assert.IsTrue(ex.Message.Contains("Line 2"));
        Assert.IsTrue(ex.Message.Contains("xmoveto"));
    }

    /// <summary>All syntax errors are reported together, not just the first.</summary>
    [TestMethod]
    public void AllSyntaxErrors_AreReportedTogether()
    {
        var ex = Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("moveto 1\ndrawto 2"));

        Assert.IsTrue(ex.Message.Contains("Line 1"));
        Assert.IsTrue(ex.Message.Contains("Line 2"));
    }

    /// <summary>Command names are not case-sensitive.</summary>
    [TestMethod]
    public void CommandNames_AreCaseInsensitive()
    {
        FakeCanvas canvas = TestRunner.Run("MOVETO 7,8");

        Assert.AreEqual(7, canvas.Xpos);
    }
}