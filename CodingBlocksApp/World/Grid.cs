using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{
    class Grid
    {
        private int Width;
        private int Height;

        public Grid(int width, int height)
        {
            Width = width;
            Height = height;
        }
        void SetGridDimensions(int width, int height)
        {
            Width = width;
            Height = height;
        }
    }
}
