using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;
using System.Drawing;

namespace CodingBlocksApp
{
    internal class World
    {
        Character character;
        Grid grid;

        public World(Point startPoint, int gridWidth, int gridHeight)
        {
            character = new Character(startPoint, Facing.EAST);
            grid = new Grid(gridWidth, gridHeight);
        }

    }
}
