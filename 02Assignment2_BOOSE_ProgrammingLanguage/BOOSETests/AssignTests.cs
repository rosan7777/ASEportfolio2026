using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for assignment (name = expression).</summary>
[TestClass]
public sealed class AssignTests
{
    /// <summary>An assignment stores the value of an expression.</summary>
    [TestMethod]
    public void Assign_StoresExpressionValue()
    {
        FakeCanvas canvas = TestRunner.Run("int radius = 50\nint width\nwidth = 2*radius\nwrite width");

        Assert.AreEqual("100", canvas.Texts[0].Text);
    }

    /// <summary>A variable can use its own value (height = height - 15).</summary>
    [TestMethod]
    public void Assign_CanUseOwnValue()
    {
        FakeCanvas canvas = TestRunner.Run("int height = 100\nheight = height - 15\nwrite height");

        Assert.AreEqual("85", canvas.Texts[0].Text);
    }

    /// <summary>An assignment without spaces (x=5) is recognised.</summary>
    [TestMethod]
    public void Assign_WithoutSpaces_Works()
    {
        FakeCanvas canvas = TestRunner.Run("int x\nx=5\nwrite x");

        Assert.AreEqual("5", canvas.Texts[0].Text);
    }

    /// <summary>Assigning a decimal to an int drops the decimal part.</summary>
    [TestMethod]
    public void Assign_DecimalToInt_IsTruncated()
    {
        FakeCanvas canvas = TestRunner.Run("int x\nx = 10 / 4\nwrite x");

        Assert.AreEqual("2", canvas.Texts[0].Text);
    }

    /// <summary>Assigning to an undeclared variable is a syntax error.</summary>
    [TestMethod]
    public void Assign_ToUndeclaredVariable_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("y = 5"));
    }
}