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
        public string UseCommands(List<Command> commands, Character character)
        {
            string output = string.Empty;

            foreach (Command command in commands)
            {
                output += command.Execute(character) + ", ";
            }

            output = output.Trim(new char[] { ' ', ',' }) + ".";

            string endState = Environment.NewLine + "End state (" + character.Position.X + ", " + character.Position.Y + ") facing " + character.Orientation;

            return output + endState;
        }
    }
}

