using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Creates BOOSE commands by name. Singleton: there is only ever one factory, reached through
    /// <see cref="Instance"/>. The standard BOOSE commands are registered when the factory is
    /// created; extra commands can be added with <see cref="Register"/>, so the parser and
    /// runtime never need to change.
    /// </summary>
    public sealed class CommandFactory : ICommandFactory
    {
        private static readonly Lazy<CommandFactory> instance = new(() => new CommandFactory());
        private readonly Dictionary<string, Func<ICommand>> creators = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Private so no other code can create a second factory. Registers the standard commands.</summary>
        private CommandFactory()
        {
            RegisterStandardCommands();
        }

        /// <summary>The single shared factory.</summary>
        public static CommandFactory Instance => instance.Value;

        /// <summary>Registers (or replaces) the creator for a command name.</summary>
        /// <param name="commandName">The command word, e.g. "circle". Case-insensitive.</param>
        /// <param name="creator">A function that returns a new command object.</param>
        /// <exception cref="FactoryException">Thrown if the name or creator is missing.</exception>
        public void Register(string commandName, Func<ICommand> creator)
        {
            if (string.IsNullOrWhiteSpace(commandName))
                throw new FactoryException("A command name must be provided.");
            creators[commandName.Trim()] = creator ?? throw new FactoryException($"No creator given for command '{commandName}'.");
        }

        /// <summary>Returns true if a command with this name has been registered.</summary>
        /// <param name="commandName">The command word.</param>
        /// <returns>True if it can be made.</returns>
        public bool IsRegistered(string commandName)
        {
            return !string.IsNullOrWhiteSpace(commandName) && creators.ContainsKey(commandName.Trim());
        }

        /// <summary>Creates a new command object for the given command word.</summary>
        /// <param name="commandType">The command word, e.g. "circle".</param>
        /// <returns>A new command object.</returns>
        /// <exception cref="FactoryException">Thrown if no such command is registered.</exception>
        public ICommand MakeCommand(string commandType)
        {
            if (!IsRegistered(commandType))
                throw new FactoryException($"No such command '{commandType}'.");
            return creators[commandType.Trim()]();
        }

        /// <summary>Registers the standard BOOSE commands that every program can use.</summary>
        private void RegisterStandardCommands()
        {
            Register("moveto", () => new MoveTo());
            Register("drawto", () => new DrawTo());
            Register("circle", () => new Circle());
            Register("rect", () => new Rect());
            Register("pen", () => new Pen());
            Register("pencolour", () => new Pen());
            Register("write", () => new Write());
            Register("int", () => new Int());
            Register("real", () => new Real());
            Register(Parser.AssignmentCommand, () => new Assign());
            Register("array", () => new ArrayVariable());
            Register("poke", () => new Poke());
            Register("peek", () => new Peek());
            Register("if", () => new If());
            Register("else", () => new Else());
            Register("while", () => new While());
            Register("for", () => new For());
            Register("end", () => new End());
            Register("method", () => new Method());
            Register("call", () => new Call());
        }
    }
}