using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for arrays: array, poke and peek.</summary>
[TestClass]
public sealed class ArrayTests
{
    /// <summary>A value poked into an int array can be peeked back out.</summary>
    [TestMethod]
    public void PokeThenPeek_IntArray_ReturnsValue()
    {
        FakeCanvas canvas = TestRunner.Run("int x\narray int nums 10\npoke nums 5 = 99\npeek x = nums 5\nwrite x");

        Assert.AreEqual("99", canvas.Texts[0].Text);
    }

    /// <summary>A real array keeps decimals.</summary>
    [TestMethod]
    public void PokeThenPeek_RealArray_KeepsDecimals()
    {
        FakeCanvas canvas = TestRunner.Run("real y\narray real prices 10\npoke prices 5 = 99.99\npeek y = prices 5\nwrite y");

        Assert.AreEqual("99.99", canvas.Texts[0].Text);
    }

    /// <summary>Elements start at 0.</summary>
    [TestMethod]
    public void NewArray_ElementsStartAtZero()
    {
        FakeCanvas canvas = TestRunner.Run("int x = 5\narray int nums 3\npeek x = nums 2\nwrite x");

        Assert.AreEqual("0", canvas.Texts[0].Text);
    }

    /// <summary>Indexes and values can be expressions.</summary>
    [TestMethod]
    public void PokeAndPeek_WithExpressions_Work()
    {
        FakeCanvas canvas = TestRunner.Run("int i = 2\nint x\narray int nums 10\npoke nums i * 2 = i + 40\npeek x = nums 4\nwrite x");

        Assert.AreEqual("42", canvas.Texts[0].Text);
    }

    /// <summary>A two-dimensional array stores each element separately.</summary>
    [TestMethod]
    public void TwoDimensionalArray_StoresEachElement()
    {
        FakeCanvas canvas = TestRunner.Run("int x\nint y\narray int grid 3,2\npoke grid 1,0 = 7\npoke grid 1,1 = 8\npeek x = grid 1,0\npeek y = grid 1,1\nwrite x\nwrite y");

        Assert.AreEqual("7", canvas.Texts[0].Text);
        Assert.AreEqual("8", canvas.Texts[1].Text);
    }

    /// <summary>Using an index past the end is a runtime error.</summary>
    [TestMethod]
    public void Poke_IndexOutOfRange_IsRuntimeError()
    {
        Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("array int nums 10\npoke nums 10 = 1"));
    }

    /// <summary>A negative index is a runtime error.</summary>
    [TestMethod]
    public void Peek_NegativeIndex_IsRuntimeError()
    {
        Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("int x\narray int nums 10\npeek x = nums -1"));
    }

    /// <summary>A size of zero is a runtime error.</summary>
    [TestMethod]
    public void Array_WithZeroSize_IsRuntimeError()
    {
        Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("array int nums 0"));
    }

    /// <summary>A type other than int or real is a syntax error.</summary>
    [TestMethod]
    public void Array_WithBadType_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("array text names 10"));
    }

    /// <summary>Poking an array that wasn't declared is a syntax error.</summary>
    [TestMethod]
    public void Poke_UndeclaredArray_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("poke nums 5 = 99"));
    }

    /// <summary>Peeking into an undeclared variable is a syntax error.</summary>
    [TestMethod]
    public void Peek_IntoUndeclaredVariable_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("array int nums 10\npeek x = nums 5"));
    }

    /// <summary>Using an array name directly in an expression is a runtime error (peek must be used).</summary>
    [TestMethod]
    public void ArrayName_InExpression_IsRuntimeError()
    {
        Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("array int nums 10\nwrite nums"));
    }
}