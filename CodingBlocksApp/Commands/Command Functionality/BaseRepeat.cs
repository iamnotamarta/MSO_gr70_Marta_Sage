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

        /// <summary>
        /// Adds 'command' to the commands list
        /// </summary>
        /// <param name="command"></param>
        public void Add(Command command)
        {
            commands.Add(command);
        }

        /// <summary>
        /// Removes 'command' from the commands list
        /// </summary>
        /// <param name="command"></param>
        public void Remove(Command command)
        {
            commands.Remove(command);
        }

        /// <summary>
        /// Returns the amount of commands in the commands list including the nested ones
        /// </summary>
        /// <returns></returns>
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

        /// <summary>
        /// Calculates the amount of nesting
        /// </summary>
        /// <returns></returns>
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

        /// <summary>
        /// Calculates the amount of repeats
        /// </summary>
        /// <returns></returns>
        public int RepeatsInList()
        {
            int amount = 0;

            foreach (Command command in commands)
            {
                if (command is BaseRepeat repeat)
                {
                    amount += 1 + repeat.RepeatsInList();
                }
            }

            return amount;
        }

        public abstract string Execute(Character character);
    }
}
