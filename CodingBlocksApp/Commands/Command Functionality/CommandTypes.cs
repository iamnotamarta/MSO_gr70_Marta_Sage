using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp.Commands.Command_Functionality
{
    public class TurnCommand : Command
    {
        private bool turnLeft;
        
        public TurnCommand(bool left)
        {
            turnLeft = left;
        }

        public override void Execute()
        {

        }
    }

    public class MoveCommand : Command
    {
        private int steps;
        public MoveCommand(int amount)
        {
            steps = amount;
        }

        public override void Execute()
        {
            
        }

    }

    public class RepeatCommand : CommandComposite
    {
        private int num;
        public RepeatCommand(int number)
        {
            num = number;
        }

        public int RepeatsInList()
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
    }
}
