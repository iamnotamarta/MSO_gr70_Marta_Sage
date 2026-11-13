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

        public void Execute(Character character)
        {
            character.Turn(turnLeft);
        }
    }

    public class MoveCommand : Command
    {
        private int steps;
        public MoveCommand(int amount)
        {
            steps = amount;
        }

        public void Execute(Character character)
        {
           character.Move(steps);
        }

    }

    public class RepeatCommand : BaseRepeat
    {
        private int num;
        public RepeatCommand(int number, List<Command> commandList) : base(commandList)
        {
            num = number;

            commands = commandList;
        }

        public override void Execute(Character character)
        {
            for (int i = 0; i < num; i++ )
            {
                foreach (Command command in commands)
                {
                    command.Execute(character);
                }
            }
        }
    }

    public class RepeatUntilCommand : BaseRepeat
    {
        private string condition;

        public RepeatUntilCommand(string cond, List<Command> commandList) : base(commandList)
        {
            commands = commandList;
            condition = cond;
        }

        private bool ConditionMet()
        {
            // Check (with the character) if the condition has been met
            return false;
        }

        public void Execute(Character character)
        {
            while (!ConditionMet()) 
            {
                foreach(Command command in commands)
                {
                    command.Execute(character);
                }
            }
        }


    }
}
