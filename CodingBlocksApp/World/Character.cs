using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;
using System.Drawing;

namespace CodingBlocksApp.World
{
    class Character
    {
        Point Position;
        Facing Orientation;

        Character(Point position, Facing orientation)
        {
            Position = position;
            Orientation = orientation;
        }

        void Move(int steps)
        {
            switch (Orientation)
            {
                case (Facing.NORTH):
                    Position.Y += steps; break;
                case (Facing.EAST):
                    Position.X += steps; break;
                case (Facing.SOUTH):
                    Position.Y -= steps; break;
                case (Facing.WEST):
                    Position.X -= steps; break;
                default:
                    break;
            }

        }
    }

    enum Facing 
    { 
        NORTH, EAST, SOUTH, WEST
    }


}
