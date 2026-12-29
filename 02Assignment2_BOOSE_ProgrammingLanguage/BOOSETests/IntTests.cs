using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for the Int command (int name [= expression]).</summary>
[TestClass]
public sealed class IntTests
{
    /// <summary>An int with a starting value can be used by a drawing command.</summary>
    [TestMethod]
    public void Int_WithValue_CanBeUsed()
    {
        FakeCanvas canvas = TestRunner.Run("int radius = 50\ncircle radius");

        Assert.AreEqual(50, canvas.Circles[0].Radius);
    }

    /// <summary>An int without a value starts at 0.</summary>
    [TestMethod]
    public void Int_WithoutValue_StartsAtZero()
    {
        FakeCanvas canvas = TestRunner.Run("int x\nwrite x");

        Assert.AreEqual("0", canvas.Texts[0].Text);
    }

    /// <summary>An int drops the decimal part of a value.</summary>
    [TestMethod]
    public void Int_WithDecimal_IsTruncated()
    {
        FakeCanvas canvas = TestRunner.Run("int x = 7.9\nwrite x");

        Assert.AreEqual("7", canvas.Texts[0].Text);
    }

    /// <summary>Declaring the same variable twice is a syntax error.</summary>
    [TestMethod]
    public void Int_DeclaredTwice_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("int x\nint x"));
    }

    /// <summary>A name that starts with a digit is a syntax error.</summary>
    [TestMethod]
    public void Int_WithInvalidName_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("int 9x"));
    }

    /// <summary>Using an undeclared variable in the starting value is a syntax error.</summary>
    [TestMethod]
    public void Int_UsingUndeclaredVariable_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("int x = y + 1"));
    }

    /// <summary>Dividing by zero in the starting value is a runtime error.</summary>
    [TestMethod]
    public void Int_DivisionByZero_IsRuntimeError()
    {
        Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("int x = 0\nint y = 10 / x"));
    }
}