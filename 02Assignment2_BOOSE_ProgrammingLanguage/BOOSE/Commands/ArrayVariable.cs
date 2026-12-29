using System.Text.RegularExpressions;
using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "array int name size" or "array real name size", e.g. "array int nums 10".
    /// An optional second size makes a two-dimensional array, e.g. "array int grid 10,2".
    /// Elements are numbered from 0, and start at 0 (int) or 0.0 (real). Elements are read with
    /// peek and written with poke.
    /// </summary>
    public class ArrayVariable : Evaluation
    {
        private static readonly Regex NamePattern = new("^[A-Za-z_][A-Za-z0-9_]*$");
        private ExpressionNode[] sizeNodes = Array.Empty<ExpressionNode>();
        private int[] sizes = Array.Empty<int>();
        private object[] elements = Array.Empty<object>();

        /// <summary>True for "array int", false for "array real".</summary>
        public bool IsInt { get; private set; }

        /// <summary>
        /// Splits "type name size[,size2]", checks each part and registers the array.
        /// </summary>
        /// <exception cref="CommandException">Thrown for a bad type, name or size.</exception>
        public override void Compile()
        {
            string[] parts = ParameterList.Split((char[]?)null, 3, StringSplitOptions.RemoveEmptyEntries);
            CheckParameters(parts);
            IsInt = parts[0].Equals("int", StringComparison.OrdinalIgnoreCase);
            VarName = parts[1];
            Expression = parts[2];
            sizeNodes = parts[2].Split(',').Select(s => ParseExpression(s.Trim())).ToArray();
            if (sizeNodes.Length > 2)
                throw new CommandException($"Array '{VarName}' can have at most two dimensions.");
            Program.AddVariable(this);
        }

        /// <summary>Checks the type is int or real and the name is valid.</summary>
        /// <param name="Parameters">The type, the name and the size text.</param>
        /// <exception cref="CommandException">Thrown if a part is missing or invalid.</exception>
        public override void CheckParameters(string[] Parameters)
        {
            if (Parameters.Length != 3)
                throw new CommandException("Invalid array declaration: it should be 'array int|real name size'.");
            if (!Parameters[0].Equals("int", StringComparison.OrdinalIgnoreCase) &&
                !Parameters[0].Equals("real", StringComparison.OrdinalIgnoreCase))
                throw new CommandException($"Invalid array type '{Parameters[0]}': it must be int or real.");
            if (!NamePattern.IsMatch(Parameters[1]))
                throw new CommandException($"Invalid array name '{Parameters[1]}'.");
        }

        /// <summary>Works out the size(s) and creates the elements, all set to zero.</summary>
        /// <exception cref="CommandException">Thrown if a size is not a positive whole number.</exception>
        public override void Execute()
        {
            sizes = new int[sizeNodes.Length];
            for (int i = 0; i < sizeNodes.Length; i++)
            {
                double size = ExpressionNode.ToNumber(sizeNodes[i].Evaluate(Program));
                if (size < 1 || size != Math.Floor(size) || size > 1_000_000)
                    throw new CommandException($"Invalid size {ExpressionNode.Format(size)} for array '{VarName}': it must be a whole number from 1 to 1000000.");
                sizes[i] = (int)size;
            }
            int total = sizes.Aggregate(1, (a, b) => a * b);
            elements = new object[total];
            for (int i = 0; i < total; i++)
                elements[i] = IsInt ? 0 : 0.0;
            Value = this;
        }

        /// <summary>Arrays can't be assigned with "=": poke must be used.</summary>
        /// <param name="value">Not used.</param>
        /// <exception cref="CommandException">Always thrown.</exception>
        public override void SetValue(object value)
        {
            throw new CommandException($"'{VarName}' is an array: use poke to change one of its elements.");
        }

        /// <summary>Returns one element.</summary>
        /// <param name="indexes">One index, or two for a two-dimensional array.</param>
        /// <returns>The element's value.</returns>
        public object GetElement(int[] indexes) => elements[Offset(indexes)];

        /// <summary>Stores one element, converted to the array's type.</summary>
        /// <param name="indexes">One index, or two for a two-dimensional array.</param>
        /// <param name="value">The value to store.</param>
        public void SetElement(int[] indexes, object value)
        {
            double number = ExpressionNode.ToNumber(value);
            elements[Offset(indexes)] = IsInt ? (int)Math.Truncate(number) : number;
        }

        /// <summary>Turns one or two indexes into a position in the element list, checking the bounds.</summary>
        /// <exception cref="CommandException">Thrown for the wrong number of indexes or an index out of range.</exception>
        private int Offset(int[] indexes)
        {
            if (sizes.Length == 0)
                throw new CommandException($"Array '{VarName}' is used before its declaration has run.");
            if (indexes.Length != sizes.Length)
                throw new CommandException($"Array '{VarName}' needs {sizes.Length} index(es) but was given {indexes.Length}.");
            int offset = 0;
            for (int i = 0; i < sizes.Length; i++)
            {
                if (indexes[i] < 0 || indexes[i] >= sizes[i])
                    throw new CommandException($"Index {indexes[i]} is outside array '{VarName}' (valid: 0 to {sizes[i] - 1}).");
                offset = offset * sizes[i] + indexes[i];
            }
            return offset;
        }
    }
}