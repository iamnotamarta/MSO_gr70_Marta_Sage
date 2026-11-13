using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp.Commands
{
    public class Metrics : ICommandHandlerStrategy
    {
        //private readonly List<Command> commands = new List<Command>();
        
        public string UseCommands(List<Command> commands, Character character)
        {
            int lines = GetNumCommands(commands);
            int repeats = GetNumRepeats(commands);
            int nesting = GetMaxNesting(commands);

            string output = "Number of commands: " + lines + Environment.NewLine
                + "Number of repeats: " + repeats + Environment.NewLine
                + "Max nesting: " + nesting + Environment.NewLine;

            return output;
        }

           
        public int GetNumCommands(List<Command> commands)
        {
            int num = 0;

            foreach (Command command in commands)
            {
                if (command is BaseRepeat repeat)
                {
                    num += 1 + repeat.Length();
                }
                else
                {
                    num++;
                }
            }

            return num;
        }

        public int GetNumRepeats(List<Command> commands)
        {
            int num = 0;

            foreach (Command command in commands)
            {
                if (command is BaseRepeat repeat)
                {
                    num += 1 + repeat.RepeatsInList();
                }
            }

            return num;
        }

        public int GetMaxNesting(List<Command> commands)
        {
            int num = 0;
            int max = 0;

            foreach (Command command in commands)
            {
                num = 0;

                if (command is BaseRepeat repeat)
                {
                    num += 1 + repeat.Nesting();

                    if (num > max)
                    {
                        max = num;
                    }
                }
            }

            return max;
        }

        //public void AddCommand(Command command)
        //{
        //    commands.Add(command);
        //}
    }
}
