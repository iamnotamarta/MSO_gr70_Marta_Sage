using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp.Commands.Command_Functionality
{
    public class TurnCommand : Command
    {
        private readonly bool turnLeft;
        
        public TurnCommand(bool left)
        {
            turnLeft = left;
        }

        public string Execute(Character character)
        {
            character.Turn(turnLeft);
            return Label();
        }

        public string Label()
        {
            string direction = "right";

            if (turnLeft)
            {
                direction = "left";
            }

            return "Turn " + direction;
        }
    }

    public class MoveCommand : Command
    {
        private readonly int steps;
        public MoveCommand(int amount)
        {
            steps = amount;
        }

        public string Execute(Character character)
        {
           character.Move(steps);
           return "Move " + steps;
        }

    }

    public class RepeatCommand : BaseRepeat
    {
        private readonly int num;
        public RepeatCommand(int number, List<Command> commandList) : base(commandList)
        {
            num = number;

            commands = commandList;
        }

        public override string Execute(Character character)
        {
            string commandLabels = string.Empty;
            
            for (int i = 0; i < num; i++ )
            {
                foreach (Command command in commands)
                {
                    commandLabels += command.Execute(character) + ", ";
                }
            }

            return commandLabels.Trim(new char[] { ' ', ',' });
        }
    }

    public class RepeatUntilCommand : BaseRepeat
    {
        private readonly string condition;

        public RepeatUntilCommand(string cond, List<Command> commandList) : base(commandList)
        {
            commands = commandList;
            condition = cond;
        }

        private bool ConditionMet()
        {
            // Check (with the character) if the condition has been met
            return true;
        }

        public override string Execute(Character character)
        {
            string commandLabels = string.Empty;
            
            while (!ConditionMet()) 
            {
                foreach(Command command in commands)
                {
                    commandLabels += command.Execute(character) + ", ";
                }
            }

            return commandLabels.Trim(new char[] {' ', ','});
        }


    }
}
