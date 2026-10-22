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

        public Character(Point position, Facing orientation)
        {
            Position = position;
            Orientation = orientation;
        }

        public void Move(int steps)
        {
            switch (Orientation)
            {
                case (Facing.north):
                    Position.Y -= steps; break;
                case (Facing.east):
                    Position.X += steps; break;
                case (Facing.south):
                    Position.Y += steps; break;
                case (Facing.west):
                    Position.X -= steps; break;
                default:
                    break;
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
