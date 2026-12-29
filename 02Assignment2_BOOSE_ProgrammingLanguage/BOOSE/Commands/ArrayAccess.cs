using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// Shared code for peek and poke: reading "arrayName index[,index2]", checking at compile
    /// time that the array exists, and working out the index values at run time.
    /// </summary>
    public abstract class ArrayAccess : Command
    {
        private ExpressionNode[] indexNodes = Array.Empty<ExpressionNode>();

        /// <summary>The name of the array being accessed.</summary>
        protected string ArrayName { get; private set; } = string.Empty;

        /// <summary>
        /// Parses "arrayName index[,index2]" and checks that the array has been declared.
        /// </summary>
        /// <param name="text">The array part of the command, e.g. "nums 5".</param>
        /// <exception cref="CommandException">Thrown if the array or index is missing or invalid.</exception>
        protected void ParseArrayReference(string text)
        {
            string[] parts = text.Trim().Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
                throw new CommandException($"Expected 'arrayName index' but found '{text.Trim()}'.");
            ArrayName = parts[0];
            if (!Program.VariableExists(ArrayName) || Program.GetVariable(ArrayName) is not ArrayVariable)
                throw new CommandException($"Array '{ArrayName}' has not been declared.");
            indexNodes = parts[1].Split(',').Select(s => ParseExpression(s.Trim())).ToArray();
        }

        /// <summary>Returns the array object.</summary>
        protected ArrayVariable TargetArray => (ArrayVariable)Program.GetVariable(ArrayName);

        /// <summary>Works out the current index values.</summary>
        /// <returns>One or two whole-number indexes.</returns>
        /// <exception cref="CommandException">Thrown if an index is not a whole number.</exception>
        protected int[] Indexes()
        {
            return indexNodes.Select(node =>
            {
                double index = ExpressionNode.ToNumber(node.Evaluate(Program));
                if (index != Math.Floor(index))
                    throw new CommandException($"Array index {ExpressionNode.Format(index)} must be a whole number.");
                return (int)index;
            }).ToArray();
        }

        /// <summary>Parameters are checked in Compile, so this does nothing extra.</summary>
        /// <param name="Parameters">Not used.</param>
        public override void CheckParameters(string[] Parameters)
        {
        }
    }
}