using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;
using System.Drawing;

namespace CodingBlocksApp
{
    public class Character
    {
        public Point Position;
        public Facing Orientation;
        public Grid Grid;
        public List<Point> Visited { get; private set; }

        private bool CanCommand;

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

        public void Move(int steps)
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
                    MessageBox.Show($"Can't walk there mate! {TempPos}", "Exception Thrown");
                    CanCommand = false;
                    return;
                }
            }
        }

        public void Turn(bool turnLeft)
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
