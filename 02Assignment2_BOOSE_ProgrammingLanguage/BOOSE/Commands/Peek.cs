using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// BOOSE command "peek variable = arrayName index": copies one array element into a
    /// variable, e.g. "peek x = nums 5".
    /// </summary>
    public class Peek : ArrayAccess
    {
        private string targetName = string.Empty;

        /// <summary>Splits at "=", checks the target variable and parses the array reference.</summary>
        /// <exception cref="CommandException">Thrown if "=" is missing or a part is invalid.</exception>
        public override void Compile()
        {
            int equals = ParameterList.IndexOf('=');
            if (equals <= 0)
                throw new CommandException("Invalid peek: it should be 'peek variable = arrayName index'.");
            targetName = ParameterList.Substring(0, equals).Trim();
            if (!Program.VariableExists(targetName) || Program.GetVariable(targetName) is ArrayVariable)
                throw new CommandException($"Variable '{targetName}' has not been declared.");
            ParseArrayReference(ParameterList.Substring(equals + 1));
        }

        /// <summary>Reads the element and stores it in the target variable.</summary>
        public override void Execute()
        {
            Program.GetVariable(targetName).SetValue(TargetArray.GetElement(Indexes()));
        }
    }
}