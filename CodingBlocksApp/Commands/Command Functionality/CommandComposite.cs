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

        public int Length()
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

        public int Nesting()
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

        public override void Execute(World world)
        {
            foreach (Command command in commands)
            {
                command.Execute(world);
            }
        }
    }
}
