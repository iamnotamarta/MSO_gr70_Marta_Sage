namespace CodingBlocksApp
{
    public interface ICommandHandlerStrategy
    {
        public string UseCommands(List<Command> commands, Character character);
    }
}
