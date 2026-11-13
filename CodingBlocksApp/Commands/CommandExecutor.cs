using CodingBlocksApp;
using CodingBlocksApp.Commands;
using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Drawing;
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
            string output = string.Empty;

            foreach (Command command in commands)
            {
                output += command.Execute(character) + ", ";
            }

            string endState = Environment.NewLine + "End state (" + character.Position.X + ", " + character.Position.Y + ") facing " + character.Orientation;

            return output + endState;
        }
    }
}

