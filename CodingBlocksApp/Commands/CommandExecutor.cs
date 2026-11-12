using CodingBlocksApp;
using CodingBlocksApp.Commands;
using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{

    public class CommandExecutor : ICommandHandlerStrategy
    {
        private List<Command> commands = new List<Command>();

        
        public void AddCommand(Command command)
        {
            commands.Add(command);
        }

        public void GetTemplate()
        {
            ProgramTemplates templates = new ProgramTemplates();
            commands = templates.GetRandomTemplate();
        }

        public void UseCommands(World world)
        {
            foreach (Command command in commands)
            {
                command.Execute(world);
            }
        }
    }
}

