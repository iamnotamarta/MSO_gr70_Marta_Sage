// File used for the different types of commands instancing 'Command', alot is self explanatory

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

        public virtual string Execute(Character character)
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

        public virtual string Execute(Character character)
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

    public enum ConditionType { GridEdge, WallAhead };

    public class RepeatUntilCommand : BaseRepeat
    {
        private readonly ConditionType condition;


        public RepeatUntilCommand(ConditionType cond, List<Command> commandList) : base(commandList)
        {
            commands = commandList;
            condition = cond;
        }

        /// <summary>
        /// If the character meets the stop condition or not
        /// </summary>
        /// <param name="character"></param>
        /// <returns></returns>
        public bool ConditionMet(Character character)
        {
            Point pointAhead = PointAhead(character);

            switch (condition)
            {
                case ConditionType.GridEdge:
                    {
                        return character.Grid.ValidateBounds(pointAhead);
                    }
                default:
                    {
                        return character.Grid.InWall(pointAhead);
                    }
            }
        }

        public Point PointAhead (Character character)
        {
            Point currentPos = character.Position;
            Point dirPoint;

            switch (character.Orientation)
            {
                case Facing.east: 
                    { 
                        dirPoint = new Point (1, 0); 
                    } break;
                case Facing.north:
                    {
                        dirPoint = new Point (0, -1);
                    } break;
                case Facing.south:
                    {
                        dirPoint = new Point (0, 1);
                    } break;
                default: // default is west
                    {
                        dirPoint = new Point (-1, 0);
                    } break;
            }

            Point pointAhead = new Point (currentPos.X + dirPoint.X, currentPos.Y + dirPoint.Y);
            return pointAhead;
        }

        public override string Execute(Character character)
        {
            string commandLabels = string.Empty;

            // we must not allow for commands that let the character walk in a circle, that will never terminate, so we store every point the character visited at the start of each iteration
            HashSet<(Point, Facing)> visited = new HashSet<(Point, Facing)>();

            while (!ConditionMet(character) && character.CanCommand) 
            {
                // throw an exception if the character is at a position it already visited, indicating an infinite loop
                if (!visited.Add((character.Position, character.Orientation)))
                {
                    try
                    {
                        throw new InfiniteCommandException("RepeatUntil entered an infinite loop.\nMake sure it is able to terminate");
                    }
                    catch (InfiniteCommandException) 
                    {
                        return commandLabels.Trim(new char[] { ' ', ',' });
                    }
                }

                foreach (Command command in commands)
                {
                    commandLabels += command.Execute(character) + ", ";
                }
            }

            return commandLabels.Trim(new char[] {' ', ','});
        }


    }
}
