using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// Assignment "name = expression", e.g. "width = 2 * radius". The variable must already
    /// be declared; the value is converted to the variable's type when it is stored.
    /// </summary>
    public class Assign : Evaluation
    {
        private ExpressionNode? valueNode;

        /// <summary>Splits the line at "=", checks the variable exists and parses the expression.</summary>
        /// <exception cref="CommandException">Thrown for a missing "=", an undeclared variable or a bad expression.</exception>
        public override void Compile()
        {
            int equals = ParameterList.IndexOf('=');
            if (equals <= 0)
                throw new CommandException("Invalid assignment: it should be 'variable = expression'.");
            VarName = ParameterList.Substring(0, equals).Trim();
            Expression = ParameterList.Substring(equals + 1).Trim();
            CheckParameters(new[] { VarName });
            valueNode = ParseExpression(Expression);
        }

        /// <summary>Checks that the variable being assigned to has been declared.</summary>
        /// <param name="Parameters">One parameter: the variable name.</param>
        /// <exception cref="CommandException">Thrown if the variable has not been declared.</exception>
        public override void CheckParameters(string[] Parameters)
        {
            if (!Program.VariableExists(Parameters[0]))
                throw new CommandException($"Variable '{Parameters[0]}' has not been declared.");
        }

        /// <summary>Evaluates the expression and stores the result in the variable.</summary>
        public override void Execute()
        {
            Evaluation target = Program.GetVariable(VarName);
            target.SetValue(valueNode!.Evaluate(Program));
            Value = target.Value;
        }
    }
}