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

        public Character(Point position, Facing orientation)
        {
            Position = position;
            Orientation = orientation;
            Visited = new List<Point>();
        }

        public Character(Point position, Facing orientation, Grid grid)
        {
            Position = position;
            Orientation = orientation;
            Grid = grid;
            Visited = new List<Point>();
        }

        public void Move(int steps)
        {
            Point TempPos = new Point(Position.X, Position.Y);
            switch (Orientation)
            {
                case (Facing.north):
                    TempPos.Y -= steps; break;
                case (Facing.east):
                    TempPos.X += steps; break;
                case (Facing.south):
                    TempPos.Y += steps; break;
                default:
                    TempPos.X -= steps; break;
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
            }
        }

        public void Turn(bool turnLeft)
        {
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
