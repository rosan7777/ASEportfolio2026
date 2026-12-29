namespace BOOSETests;

/// <summary>Unit tests for the Real command (real name [= expression]).</summary>
[TestClass]
public sealed class RealTests
{
    /// <summary>Reals keep their decimal part.</summary>
    [TestMethod]
    public void Real_KeepsDecimals()
    {
        FakeCanvas canvas = TestRunner.Run("real pi = 3.14159\nwrite pi");

        Assert.AreEqual("3.14159", canvas.Texts[0].Text);
    }

    /// <summary>write can show the result of an expression using reals.</summary>
    [TestMethod]
    public void Real_InExpression_IsCalculated()
    {
        FakeCanvas canvas = TestRunner.Run("real length = 15.5\nreal width = 10.0\nwrite length * width");

        Assert.AreEqual("155", canvas.Texts[0].Text);
    }

    /// <summary>A real without a value starts at 0.</summary>
    [TestMethod]
    public void Real_WithoutValue_StartsAtZero()
    {
        FakeCanvas canvas = TestRunner.Run("real more\nwrite more");

        Assert.AreEqual("0", canvas.Texts[0].Text);
    }
}