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

        public void startCommands()
        {
            handlerStrategy.UseCommands();
        }
    }
}
