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

        public void Execute(World world)
        {
            world.TurnCharacter(turnLeft);
        }
    }

    public class MoveCommand : Command
    {
        private int steps;
        public MoveCommand(int amount)
        {
            steps = amount;
        }

        public void Execute(World world)
        {
            world.MoveCharacter(steps);
        }

    }

    public class RepeatCommand : CommandComposite
    {
        private int num;
        public RepeatCommand(int number, List<Command> commandList)
        {
            num = number;

            commands = commandList;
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

        public override void Execute(World world)
        {
            for (int i = 0; i < num; i++ )
            {
                foreach (Command command in commands)
                {
                    command.Execute(world);
                }
            }
        }
    }

    public class RepeatUntilCommand : Command
    {
        private List<Command> commands = new List<Command>();
        private bool wall;

        public RepeatUntilCommand(bool wallCondition, List<Command> commandList)
        {
            commands = commandList;

            wall = wallCondition;
        }

        private bool ConditionMet()
        {
            // Check (with the character) if the condition has been met
            return false;
        }

        public void Execute(World world)
        {
            while (!ConditionMet()) 
            {
                foreach(Command command in commands)
                {
                    command.Execute(world);
                }
            }
        }


    }
}
