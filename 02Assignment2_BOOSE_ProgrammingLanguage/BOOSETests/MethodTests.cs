using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for method, end method and call.</summary>
[TestClass]
public sealed class MethodTests
{
    /// <summary>A method returns its result through a variable with the method's name.</summary>
    [TestMethod]
    public void Call_SetsReturnValue()
    {
        FakeCanvas canvas = TestRunner.Run("method int testMethod int one, int two\ntestMethod = one * two\nend method\ncall testMethod 10 15\nwrite testMethod");

        Assert.AreEqual("150", canvas.Texts[0].Text);
    }

    /// <summary>The body doesn't run when the program reaches the definition, only when it is called.</summary>
    [TestMethod]
    public void MethodBody_OnlyRunsWhenCalled()
    {
        FakeCanvas canvas = TestRunner.Run("method drawIt\ncircle 10\nend method\nrect 5,5");

        Assert.AreEqual(0, canvas.Circles.Count);
        Assert.AreEqual(1, canvas.Rects.Count);
    }

    /// <summary>A method can be called many times, and the program carries on after each call.</summary>
    [TestMethod]
    public void Method_CanBeCalledRepeatedly()
    {
        FakeCanvas canvas = TestRunner.Run("method ring int size\ncircle size\nend method\nfor i = 1 to 3\ncall ring i * 10\nend for\nrect 1,1");

        CollectionAssert.AreEqual(new[] { 10, 20, 30 }, canvas.Circles.Select(c => c.Radius).ToArray());
        Assert.AreEqual(1, canvas.Rects.Count);
    }

    /// <summary>Values can be separated by commas, which allows expressions containing spaces.</summary>
    [TestMethod]
    public void Call_WithCommas_AllowsExpressions()
    {
        FakeCanvas canvas = TestRunner.Run("int w = 4\nmethod int area int a, int b\narea = a * b\nend method\ncall area w * 2, w + 1\nwrite area");

        Assert.AreEqual("40", canvas.Texts[0].Text);
    }

    /// <summary>A real method keeps decimals.</summary>
    [TestMethod]
    public void RealMethod_KeepsDecimals()
    {
        FakeCanvas canvas = TestRunner.Run("method real half real x\nhalf = x / 2\nend method\ncall half 5\nwrite half");

        Assert.AreEqual("2.5", canvas.Texts[0].Text);
    }

    /// <summary>A method can call itself; parameter values are put back after each call returns.</summary>
    [TestMethod]
    public void RecursiveMethod_Works()
    {
        string program = "method int fact int n\nif n <= 1\nfact = 1\nelse\ncall fact n - 1\nfact = fact * n\nend if\nend method\ncall fact 5\nwrite fact";

        FakeCanvas canvas = TestRunner.Run(program);

        Assert.AreEqual("120", canvas.Texts[0].Text);
    }

    /// <summary>Calling a method that hasn't been defined is a syntax error.</summary>
    [TestMethod]
    public void Call_UndefinedMethod_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("call nothing 1 2"));
    }

    /// <summary>Passing the wrong number of values is a syntax error.</summary>
    [TestMethod]
    public void Call_WrongNumberOfValues_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("method int m int a, int b\nm = a\nend method\ncall m 1"));
    }

    /// <summary>Defining the same method twice is a syntax error.</summary>
    [TestMethod]
    public void Method_DefinedTwice_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("method m\nend method\nmethod m\nend method"));
    }

    /// <summary>A badly written parameter is a syntax error.</summary>
    [TestMethod]
    public void Method_BadParameter_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("method int m text a\nend method"));
    }

    /// <summary>A method without end method is a syntax error.</summary>
    [TestMethod]
    public void Method_WithoutEnd_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("method m\ncircle 5"));
    }

    /// <summary>A method can't be defined inside a loop or an if.</summary>
    [TestMethod]
    public void Method_InsideLoop_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("for i = 1 to 2\nmethod m\nend method\nend for"));
    }

    /// <summary>A method that calls itself forever is stopped with a runtime error.</summary>
    [TestMethod]
    public void RunawayRecursion_IsRuntimeError()
    {
        Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("method forever\ncall forever\nend method\ncall forever"));
    }
}