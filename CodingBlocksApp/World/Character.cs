using System.CodeDom.Compiler;

namespace CodingBlocksApp
{
    public class Character
    {
        public Point Position;
        public Facing Orientation;
        public Grid Grid;
        // The points in the grid the character has visited in order
        public List<Point> Visited { get; private set; }
        // If the character is allowed to execute a command
        public bool CanCommand { get; private set; }

        public Character(Point position, Facing orientation)
        {
            Position = position;
            Orientation = orientation;
            Visited = new List<Point>();
            CanCommand = true;
        }

        public Character(Point position, Facing orientation, Grid grid)
        {
            Position = position;
            Orientation = orientation;
            Grid = grid;
            Visited = new List<Point>();
            CanCommand = true;
        }


        /// <summary>
        /// Moves the character in a grid by 'steps'.
        /// It does this by taking a fake step, validating the step, when valid taking the actual step.
        /// </summary>
        /// <param name="steps"></param> The amount of steps to take
        public virtual void Move(int steps)
        {
            if (!CanCommand)
                return;
            for (int step = 0; step < steps; step++)
            {
                Point TempPos = new Point(Position.X, Position.Y);
                switch (Orientation)
                {
                    case (Facing.north):
                        TempPos.Y -= 1; break;
                    case (Facing.east):
                        TempPos.X += 1; break;
                    case (Facing.south):
                        TempPos.Y += 1; break;
                    default:
                        TempPos.X -= 1; break;
                }
                if (Grid.CheckWalkingSpot(TempPos))
                {
                    Visited.Add(Position);
                    Position = TempPos;
                    Visited.Add(Position);
                }
                else
                {
                    CanCommand = false;
                    return;
                }
            }
        }

        /// <summary>
        /// Turns the character
        /// </summary>
        /// <param name="turnLeft"></param> If true, turns left. Turns right when false
        public virtual void Turn(bool turnLeft)
        {
            if (!CanCommand)
                return;
            if (turnLeft)
            {
                if (Orientation != Facing.north)
                    Orientation -= 1;
                else
                    Orientation = Facing.west;
                return;
            }
            else
            {
                if (Orientation != Facing.west)
                    Orientation += 1;
                else
                    Orientation = Facing.north;
                return;
            }
           
        }

    }

    public enum Facing 
    { 
        north, east, south, west
    }


}
