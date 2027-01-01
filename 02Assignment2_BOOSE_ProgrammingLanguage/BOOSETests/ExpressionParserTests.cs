using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSETests;

/// <summary>
/// Unit tests for ExpressionParser and the expression tree. They use a DictionaryScope,
/// which shows the evaluator only depends on the IVariableScope interface.
/// </summary>
[TestClass]
public sealed class ExpressionParserTests
{
    /// <summary>Parses and evaluates an expression with the given variables, returning the formatted result.</summary>
    private static string Eval(string expression, DictionaryScope? scope = null) =>
        ExpressionNode.Format(ExpressionParser.Parse(expression).Evaluate(scope ?? new DictionaryScope()));

    /// <summary>Arithmetic follows normal precedence and brackets.</summary>
    /// <param name="expression">The expression.</param>
    /// <param name="expected">The expected result.</param>
    [TestMethod]
    [DataRow("2 + 3 * 4", "14")]
    [DataRow("(2 + 3) * 4", "20")]
    [DataRow("10 - 4 - 3", "3")]
    [DataRow("7 / 2", "3.5")]
    [DataRow("10 % 3", "1")]
    [DataRow("-5 + 1", "-4")]
    [DataRow("15.5 * 10.0", "155")]
    public void Arithmetic_GivesCorrectResult(string expression, string expected)
    {
        Assert.AreEqual(expected, Eval(expression));
    }

    /// <summary>Variables are looked up in the scope.</summary>
    [TestMethod]
    public void Variables_AreLookedUpInScope()
    {
        var scope = new DictionaryScope().With("pi", 3.14159).With("radius", 27.7);

        Assert.AreEqual("174.044086", Eval("2 * pi * radius", scope));
    }

    /// <summary>+ with text joins the text and the number.</summary>
    [TestMethod]
    public void Plus_WithText_JoinsText()
    {
        var scope = new DictionaryScope().With("y", 99.99);

        Assert.AreEqual("£99.99", Eval("\"£\" + y", scope));
    }

    /// <summary>Comparisons give true or false.</summary>
    /// <param name="expression">The comparison.</param>
    /// <param name="expected">"true" or "false".</param>
    [TestMethod]
    [DataRow("3 < 5", "true")]
    [DataRow("3 > 5", "false")]
    [DataRow("5 <= 5", "true")]
    [DataRow("5 = 5", "true")]
    [DataRow("5 == 4", "false")]
    [DataRow("5 != 4", "true")]
    [DataRow("1 < 2 && 3 < 4", "true")]
    [DataRow("1 > 2 || 3 > 4", "false")]
    public void Comparisons_GiveTrueOrFalse(string expression, string expected)
    {
        Assert.AreEqual(expected, Eval(expression));
    }

    /// <summary>Badly formed expressions are rejected with a CommandException.</summary>
    /// <param name="expression">The bad expression.</param>
    [TestMethod]
    [DataRow("5 +")]
    [DataRow("(2 + 3")]
    [DataRow("2 3")]
    [DataRow("\"no closing quote")]
    [DataRow("5 # 2")]
    [DataRow("")]
    public void BadExpression_ThrowsCommandException(string expression)
    {
        Assert.ThrowsExactly<CommandException>(() => ExpressionParser.Parse(expression));
    }

    /// <summary>Dividing by zero is a CommandException.</summary>
    [TestMethod]
    public void DivisionByZero_ThrowsCommandException()
    {
        Assert.ThrowsExactly<CommandException>(() => Eval("10 / 0"));
    }

    /// <summary>VariableNames lists every variable used, for compile-time checking.</summary>
    [TestMethod]
    public void VariableNames_ListsEveryVariable()
    {
        var names = ExpressionParser.Parse("a + b * (c - 1)").VariableNames().ToList();

        Assert.AreEqual(3, names.Count);
        Assert.IsTrue(names.Contains("a") && names.Contains("b") && names.Contains("c"));
    }
}