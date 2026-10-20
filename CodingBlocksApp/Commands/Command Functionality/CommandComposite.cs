using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp.Commands.Command_Functionality
{
    public abstract class CommandComposite : Command
    {
        protected List<Command> commands = new List<Command>();

        public void Add(Command command)
        {
            commands.Add(command);
        }

        public void Remove(Command command)
        {
            commands.Remove(command);
        }

        public override void Execute()
        {
            foreach (Command command in commands)
            {
                command.Execute();
            }
        }
    }
}
