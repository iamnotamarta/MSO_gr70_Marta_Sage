using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{
    public class CommandHandler
    {
        private ICommandHandlerStrategy handlerStrategy;

        public void SetStrategy(ICommandHandlerStrategy strategy)
        {
            handlerStrategy = strategy;
        }

        public string StartCommands(List<string> stringList, Character character)
        {
            CommandParser parser = new CommandParser();
            List<Command> commandList = parser.ConvertStrings(stringList);
            string output = handlerStrategy.UseCommands(commandList, character);

            return output;
        }
    }
}
