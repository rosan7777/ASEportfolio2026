using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for the Write command (write text).</summary>
[TestClass]
public sealed class WriteTests
{
    /// <summary>Quoted text is written at the pen position without the quotes.</summary>
    [TestMethod]
    public void Write_QuotedText_WritesWithoutQuotes()
    {
        FakeCanvas canvas = TestRunner.Run("moveto 10,20\nwrite \"Hello\"");

        Assert.AreEqual(1, canvas.Texts.Count);
        Assert.AreEqual((10, 20, "Hello"), canvas.Texts[0]);
    }

    /// <summary>A comma inside the text does not split it.</summary>
    [TestMethod]
    public void Write_TextWithComma_IsKeptWhole()
    {
        FakeCanvas canvas = TestRunner.Run("write \"Hello, world\"");

        Assert.AreEqual("Hello, world", canvas.Texts[0].Text);
    }

    /// <summary>An unquoted number is written as it is.</summary>
    [TestMethod]
    public void Write_Number_WritesNumber()
    {
        FakeCanvas canvas = TestRunner.Run("write 42");

        Assert.AreEqual("42", canvas.Texts[0].Text);
    }

    /// <summary>write with nothing after it is a syntax error.</summary>
    [TestMethod]
    public void Write_WithNothing_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("write"));
    }
}