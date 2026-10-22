using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp.Commands
{
    public class Metrics
    {
        public int GetNumCommands(List<Command> commands)
        {
            int num = 0;

            foreach (Command command in commands)
            {
                if (command is CommandComposite comp)
                {
                    num += 1 + comp.Length();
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
                if (command is RepeatCommand repeat)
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

                if (command is CommandComposite comp)
                {
                    num += 1 + comp.Nesting();

                    if (num > max)
                    {
                        max = num;
                    }
                }
            }

            return max;
        }
    }
}
