using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{
    public interface ICommandHandlerStrategy
    {
        public string UseCommands(List<Command> commands, Character character);
    }
}
