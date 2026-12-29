using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>
    /// Two values joined by an operator, e.g. width * height, "£" + price or count &lt; 10.
    /// Arithmetic gives a number, comparisons give true/false, and + with text joins the text.
    /// </summary>
    public class BinaryNode : ExpressionNode
    {
        private readonly string op;
        private readonly ExpressionNode left;
        private readonly ExpressionNode right;

        /// <summary>Creates a binary node.</summary>
        /// <param name="op">The operator, e.g. "+", "*", "&lt;=", "==", "&amp;&amp;".</param>
        /// <param name="left">The left value.</param>
        /// <param name="right">The right value.</param>
        public BinaryNode(string op, ExpressionNode left, ExpressionNode right)
        {
            this.op = op;
            this.left = left;
            this.right = right;
        }

        /// <summary>Works out the result of the operator.</summary>
        /// <param name="scope">Where variable values are looked up.</param>
        /// <returns>A double, a string or a bool.</returns>
        /// <exception cref="CommandException">Thrown for division by zero or the wrong kind of value.</exception>
        public override object Evaluate(IVariableScope scope)
        {
            object a = left.Evaluate(scope);
            object b = right.Evaluate(scope);

            switch (op)
            {
                case "+":
                    if (a is string || b is string)
                        return Format(a) + Format(b);
                    return ToNumber(a) + ToNumber(b);
                case "-":
                    return ToNumber(a) - ToNumber(b);
                case "*":
                    return ToNumber(a) * ToNumber(b);
                case "/":
                    double divisor = ToNumber(b);
                    if (divisor == 0)
                        throw new CommandException("Division by zero.");
                    return ToNumber(a) / divisor;
                case "%":
                    double modulus = ToNumber(b);
                    if (modulus == 0)
                        throw new CommandException("Division by zero.");
                    return ToNumber(a) % modulus;
                case "<":
                    return ToNumber(a) < ToNumber(b);
                case ">":
                    return ToNumber(a) > ToNumber(b);
                case "<=":
                    return ToNumber(a) <= ToNumber(b);
                case ">=":
                    return ToNumber(a) >= ToNumber(b);
                case "=":
                case "==":
                    return AreEqual(a, b);
                case "!=":
                case "<>":
                    return !AreEqual(a, b);
                case "&&":
                    return ToBool(a) && ToBool(b);
                case "||":
                    return ToBool(a) || ToBool(b);
                default:
                    throw new CommandException($"Unknown operator '{op}'.");
            }
        }

        /// <summary>Returns the variables used on both sides.</summary>
        /// <returns>The variable names.</returns>
        public override IEnumerable<string> VariableNames() => left.VariableNames().Concat(right.VariableNames());

        /// <summary>Compares two values: numbers by value, anything else as text.</summary>
        private static bool AreEqual(object a, object b)
        {
            if (a is string || b is string || a is bool || b is bool)
                return Format(a) == Format(b);
            return ToNumber(a) == ToNumber(b);
        }

        /// <summary>Converts a value to true/false, or throws if it is not a condition.</summary>
        private static bool ToBool(object value)
        {
            return value is bool b
                ? b
                : throw new CommandException($"'{Format(value)}' is not a true/false condition.");
        }
    }
}