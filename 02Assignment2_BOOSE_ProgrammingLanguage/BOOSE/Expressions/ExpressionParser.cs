using System.Globalization;
using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>
    /// Turns expression text such as "2 * pi * radius" or "\"£\" + y" into a tree of
    /// <see cref="ExpressionNode"/>s. It splits the text into tokens, then uses recursive descent,
    /// so * and / are done before + and -, and brackets are done first.
    /// Supported: numbers, "text", variable names, + - * / %, brackets, comparisons
    /// (&lt; &gt; &lt;= &gt;= = == != &lt;&gt;) and &amp;&amp; ||.
    /// </summary>
    public static class ExpressionParser
    {
        private static readonly string[] TwoCharOperators = { "<=", ">=", "==", "!=", "<>", "&&", "||" };
        private const string OneCharOperators = "+-*/%()<>=";

        /// <summary>Parses expression text into an expression tree.</summary>
        /// <param name="text">The expression text.</param>
        /// <returns>The root node of the tree.</returns>
        /// <exception cref="CommandException">Thrown if the expression is empty or has a syntax error.</exception>
        public static ExpressionNode Parse(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new CommandException("An expression is missing.");
            List<string> tokens = Tokenise(text);
            int position = 0;
            ExpressionNode node = ParseOr(tokens, ref position);
            if (position < tokens.Count)
                throw new CommandException($"Unexpected '{tokens[position]}' in expression '{text.Trim()}'.");
            return node;
        }

        /// <summary>Splits the text into numbers, "text", names and operators.</summary>
        private static List<string> Tokenise(string text)
        {
            var tokens = new List<string>();
            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                if (char.IsWhiteSpace(c))
                {
                    i++;
                }
                else if (char.IsDigit(c) || (c == '.' && i + 1 < text.Length && char.IsDigit(text[i + 1])))
                {
                    int start = i;
                    while (i < text.Length && (char.IsDigit(text[i]) || text[i] == '.'))
                        i++;
                    tokens.Add(text.Substring(start, i - start));
                }
                else if (char.IsLetter(c) || c == '_')
                {
                    int start = i;
                    while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_'))
                        i++;
                    tokens.Add(text.Substring(start, i - start));
                }
                else if (c == '"')
                {
                    int end = text.IndexOf('"', i + 1);
                    if (end < 0)
                        throw new CommandException($"Missing closing quote in expression '{text.Trim()}'.");
                    tokens.Add(text.Substring(i, end - i + 1));
                    i = end + 1;
                }
                else if (i + 1 < text.Length && TwoCharOperators.Contains(text.Substring(i, 2)))
                {
                    tokens.Add(text.Substring(i, 2));
                    i += 2;
                }
                else if (OneCharOperators.IndexOf(c) >= 0)
                {
                    tokens.Add(c.ToString());
                    i++;
                }
                else
                {
                    throw new CommandException($"Unexpected character '{c}' in expression '{text.Trim()}'.");
                }
            }
            return tokens;
        }

        /// <summary>or := and ( "||" and )*</summary>
        private static ExpressionNode ParseOr(List<string> tokens, ref int position)
        {
            ExpressionNode left = ParseAnd(tokens, ref position);
            while (Peek(tokens, position) == "||")
            {
                position++;
                left = new BinaryNode("||", left, ParseAnd(tokens, ref position));
            }
            return left;
        }

        /// <summary>and := comparison ( "&amp;&amp;" comparison )*</summary>
        private static ExpressionNode ParseAnd(List<string> tokens, ref int position)
        {
            ExpressionNode left = ParseComparison(tokens, ref position);
            while (Peek(tokens, position) == "&&")
            {
                position++;
                left = new BinaryNode("&&", left, ParseComparison(tokens, ref position));
            }
            return left;
        }

        /// <summary>comparison := additive ( comparison-operator additive )?</summary>
        private static ExpressionNode ParseComparison(List<string> tokens, ref int position)
        {
            ExpressionNode left = ParseAdditive(tokens, ref position);
            string? op = Peek(tokens, position);
            if (op is "<" or ">" or "<=" or ">=" or "=" or "==" or "!=" or "<>")
            {
                position++;
                left = new BinaryNode(op, left, ParseAdditive(tokens, ref position));
            }
            return left;
        }

        /// <summary>additive := term ( ("+" | "-") term )*</summary>
        private static ExpressionNode ParseAdditive(List<string> tokens, ref int position)
        {
            ExpressionNode left = ParseTerm(tokens, ref position);
            while (Peek(tokens, position) is "+" or "-")
            {
                string op = tokens[position++];
                left = new BinaryNode(op, left, ParseTerm(tokens, ref position));
            }
            return left;
        }

        /// <summary>term := unary ( ("*" | "/" | "%") unary )*</summary>
        private static ExpressionNode ParseTerm(List<string> tokens, ref int position)
        {
            ExpressionNode left = ParseUnary(tokens, ref position);
            while (Peek(tokens, position) is "*" or "/" or "%")
            {
                string op = tokens[position++];
                left = new BinaryNode(op, left, ParseUnary(tokens, ref position));
            }
            return left;
        }

        /// <summary>unary := ("-" | "+") unary | primary</summary>
        private static ExpressionNode ParseUnary(List<string> tokens, ref int position)
        {
            string? token = Peek(tokens, position);
            if (token is "-" or "+")
            {
                position++;
                return new UnaryNode(token[0], ParseUnary(tokens, ref position));
            }
            return ParsePrimary(tokens, ref position);
        }

        /// <summary>primary := number | "text" | name | "(" or ")"</summary>
        private static ExpressionNode ParsePrimary(List<string> tokens, ref int position)
        {
            string? token = Peek(tokens, position);
            if (token == null)
                throw new CommandException("The expression ends too early.");
            position++;

            if (token == "(")
            {
                ExpressionNode inner = ParseOr(tokens, ref position);
                if (Peek(tokens, position) != ")")
                    throw new CommandException("Missing closing bracket ')' in expression.");
                position++;
                return inner;
            }
            if (token.StartsWith('"'))
                return new StringNode(token.Substring(1, token.Length - 2));
            if (char.IsDigit(token[0]) || token[0] == '.')
            {
                if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
                    throw new CommandException($"'{token}' is not a valid number.");
                return new NumberNode(number);
            }
            if (char.IsLetter(token[0]) || token[0] == '_')
                return new VariableNode(token);
            throw new CommandException($"Unexpected '{token}' in expression.");
        }

        /// <summary>Returns the token at the position, or null at the end.</summary>
        private static string? Peek(List<string> tokens, int position) => position < tokens.Count ? tokens[position] : null;
    }
}