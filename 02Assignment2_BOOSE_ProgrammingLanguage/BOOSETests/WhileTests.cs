using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for while and end while.</summary>
[TestClass]
public sealed class WhileTests
{
    /// <summary>The body runs while the condition is true.</summary>
    [TestMethod]
    public void While_RunsUntilConditionIsFalse()
    {
        FakeCanvas canvas = TestRunner.Run("int height = 100\nwhile height > 50\ncircle height\nheight = height - 15\nend while");

        CollectionAssert.AreEqual(new[] { 100, 85, 70, 55 }, canvas.Circles.Select(c => c.Radius).ToArray());
    }

    /// <summary>If the condition is false at the start, the body never runs.</summary>
    [TestMethod]
    public void While_FalseAtStart_NeverRuns()
    {
        FakeCanvas canvas = TestRunner.Run("int x = 10\nwhile x < 5\ncircle 10\nend while\nrect 1,1");

        Assert.AreEqual(0, canvas.Circles.Count);
        Assert.AreEqual(1, canvas.Rects.Count);
    }

    /// <summary>An if inside a while is checked on every pass.</summary>
    [TestMethod]
    public void IfInsideWhile_IsCheckedEachPass()
    {
        FakeCanvas canvas = TestRunner.Run("int n = 0\nwhile n < 4\nif n = 2\nwrite n\nend if\nn = n + 1\nend while");

        Assert.AreEqual(1, canvas.Texts.Count);
        Assert.AreEqual("2", canvas.Texts[0].Text);
    }

    /// <summary>Loops can be nested.</summary>
    [TestMethod]
    public void NestedWhile_RunsInnerLoopEachTime()
    {
        FakeCanvas canvas = TestRunner.Run("int i = 0\nint j\nwhile i < 3\nj = 0\nwhile j < 2\ncircle 5\nj = j + 1\nend while\ni = i + 1\nend while");

        Assert.AreEqual(6, canvas.Circles.Count);
    }

    /// <summary>A while without end while is a syntax error.</summary>
    [TestMethod]
    public void While_WithoutEnd_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("int x\nwhile x < 10\nx = x + 1"));
    }

    /// <summary>A condition using an undeclared variable is a syntax error.</summary>
    [TestMethod]
    public void While_WithUndeclaredVariable_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("while y < 10\nend while"));
    }

    /// <summary>A text condition is a runtime error.</summary>
    [TestMethod]
    public void While_WithTextCondition_IsRuntimeError()
    {
        Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("while \"yes\"\nend while"));
    }
}using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for while and end while.</summary>
[TestClass]
public sealed class WhileTests
{
    /// <summary>The body runs while the condition is true.</summary>
    [TestMethod]
    public void While_RunsUntilConditionIsFalse()
    {
        FakeCanvas canvas = TestRunner.Run("int height = 100\nwhile height > 50\ncircle height\nheight = height - 15\nend while");

        CollectionAssert.AreEqual(new[] { 100, 85, 70, 55 }, canvas.Circles.Select(c => c.Radius).ToArray());
    }

    /// <summary>If the condition is false at the start, the body never runs.</summary>
    [TestMethod]
    public void While_FalseAtStart_NeverRuns()
    {
        FakeCanvas canvas = TestRunner.Run("int x = 10\nwhile x < 5\ncircle 10\nend while\nrect 1,1");

        Assert.AreEqual(0, canvas.Circles.Count);
        Assert.AreEqual(1, canvas.Rects.Count);
    }

    /// <summary>An if inside a while is checked on every pass.</summary>
    [TestMethod]
    public void IfInsideWhile_IsCheckedEachPass()
    {
        FakeCanvas canvas = TestRunner.Run("int n = 0\nwhile n < 4\nif n = 2\nwrite n\nend if\nn = n + 1\nend while");

        Assert.AreEqual(1, canvas.Texts.Count);
        Assert.AreEqual("2", canvas.Texts[0].Text);
    }

    /// <summary>Loops can be nested.</summary>
    [TestMethod]
    public void NestedWhile_RunsInnerLoopEachTime()
    {
        FakeCanvas canvas = TestRunner.Run("int i = 0\nint j\nwhile i < 3\nj = 0\nwhile j < 2\ncircle 5\nj = j + 1\nend while\ni = i + 1\nend while");

        Assert.AreEqual(6, canvas.Circles.Count);
    }

    /// <summary>A while without end while is a syntax error.</summary>
    [TestMethod]
    public void While_WithoutEnd_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("int x\nwhile x < 10\nx = x + 1"));
    }

    /// <summary>A condition using an undeclared variable is a syntax error.</summary>
    [TestMethod]
    public void While_WithUndeclaredVariable_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("while y < 10\nend while"));
    }

    /// <summary>A text condition is a runtime error.</summary>
    [TestMethod]
    public void While_WithTextCondition_IsRuntimeError()
    {
        Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("while \"yes\"\nend while"));
    }
}using BOOSE.Exceptions;

namespace BOOSETests;

/// <summary>Unit tests for while and end while.</summary>
[TestClass]
public sealed class WhileTests
{
    /// <summary>The body runs while the condition is true.</summary>
    [TestMethod]
    public void While_RunsUntilConditionIsFalse()
    {
        FakeCanvas canvas = TestRunner.Run("int height = 100\nwhile height > 50\ncircle height\nheight = height - 15\nend while");

        CollectionAssert.AreEqual(new[] { 100, 85, 70, 55 }, canvas.Circles.Select(c => c.Radius).ToArray());
    }

    /// <summary>If the condition is false at the start, the body never runs.</summary>
    [TestMethod]
    public void While_FalseAtStart_NeverRuns()
    {
        FakeCanvas canvas = TestRunner.Run("int x = 10\nwhile x < 5\ncircle 10\nend while\nrect 1,1");

        Assert.AreEqual(0, canvas.Circles.Count);
        Assert.AreEqual(1, canvas.Rects.Count);
    }

    /// <summary>An if inside a while is checked on every pass.</summary>
    [TestMethod]
    public void IfInsideWhile_IsCheckedEachPass()
    {
        FakeCanvas canvas = TestRunner.Run("int n = 0\nwhile n < 4\nif n = 2\nwrite n\nend if\nn = n + 1\nend while");

        Assert.AreEqual(1, canvas.Texts.Count);
        Assert.AreEqual("2", canvas.Texts[0].Text);
    }

    /// <summary>Loops can be nested.</summary>
    [TestMethod]
    public void NestedWhile_RunsInnerLoopEachTime()
    {
        FakeCanvas canvas = TestRunner.Run("int i = 0\nint j\nwhile i < 3\nj = 0\nwhile j < 2\ncircle 5\nj = j + 1\nend while\ni = i + 1\nend while");

        Assert.AreEqual(6, canvas.Circles.Count);
    }

    /// <summary>A while without end while is a syntax error.</summary>
    [TestMethod]
    public void While_WithoutEnd_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("int x\nwhile x < 10\nx = x + 1"));
    }

    /// <summary>A condition using an undeclared variable is a syntax error.</summary>
    [TestMethod]
    public void While_WithUndeclaredVariable_IsSyntaxError()
    {
        Assert.ThrowsExactly<ParserException>(() => TestRunner.Run("while y < 10\nend while"));
    }

    /// <summary>A text condition is a runtime error.</summary>
    [TestMethod]
    public void While_WithTextCondition_IsRuntimeError()
    {
        Assert.ThrowsExactly<StoredProgramException>(() => TestRunner.Run("while \"yes\"\nend while"));
    }
}