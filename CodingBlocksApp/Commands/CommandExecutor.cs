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
        //public List<Command> commands { get; private set; }

        public CommandExecutor() 
        {
            //commands = new List<Command>();
        }


        //public void AddCommand(Command command)
        //{
        //    commands.Add(command);
        //}

        //public void GetTemplate()
        //{
        //    ProgramTemplates templates = new ProgramTemplates();
        //    commands = templates.GetRandomTemplate();
        //}

        public string UseCommands(List<Command> commands, Character character)
        {
            string output = "Run";
            
            foreach (Command command in commands)
            {
                command.Execute(character);
            }

            return output;
        }

        public string UseCommands(List<Command> commands)
        {
            string output = "Run";

            foreach (Command command in commands)
            {
                // Execute the commands
            }

            return output;
        }
    }
}

