using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp.Commands.Command_Functionality
{
    public abstract class BaseRepeat : Command
    {
        protected List<Command> commands;

        public BaseRepeat(List<Command> commandList) 
        {
            commands = commandList;
        }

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

        public int Nesting()
        {
            int num = 0;
            int max = 0;

            foreach (Command command in commands)
            {
                num = 0;

                if (command is BaseRepeat comp)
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

        public int RepeatsInList()
        {
            int amount = 0;

            foreach (Command command in commands)
            {
                if (command is RepeatCommand repeat)
                {
                    amount += 1 + repeat.RepeatsInList();
                }
            }

            return amount;
        }

        public virtual void Execute(Character character)
        {
            foreach (Command command in commands)
            {
                command.Execute(character);
            }
        }
    }
}
