using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;
using System.Drawing;

namespace CodingBlocksApp
{
    class Character
    {
        Point Position;
        Facing Orientation;

        public Character(Point position, Facing orientation)
        {
            Position = position;
            Orientation = orientation;
        }

        void Move(int steps)
        {
            switch (Orientation)
            {
                case (Facing.NORTH):
                    Position.Y -= steps; break;
                case (Facing.EAST):
                    Position.X += steps; break;
                case (Facing.SOUTH):
                    Position.Y += steps; break;
                case (Facing.WEST):
                    Position.X -= steps; break;
                default:
                    break;
            }
        }

        void Turn(bool turnLeft)
        {
            if (turnLeft)
            {
                if (Orientation != Facing.NORTH)
                    Orientation -= 1;
                else
                    Orientation = Facing.WEST;
                return;
            }
            else
            {
                if (Orientation != Facing.WEST)
                    Orientation += 1;
                else
                    Orientation = Facing.NORTH;
                return;
            }
           
        }

    }

    enum Facing 
    { 
        NORTH, EAST, SOUTH, WEST
    }


}
