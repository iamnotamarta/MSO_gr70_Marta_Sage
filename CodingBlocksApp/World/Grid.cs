using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace CodingBlocksApp
{
    public class Grid
    {
        private int Width;
        private int Height;
        public bool[,] CanWalkThere { get; private set; }
        public Point Finish { get; private set; }

        public Grid(int width, int height)
        {
            Width = width;
            Height = height;
            CanWalkThere = new bool[Width, Height];
            Finish = new Point(-1, -1);
        }
        void SetGridDimensions(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public void SetSafeWalkingSpot(int x, int y)
        {
            CanWalkThere[x, y] = true;
        }

        public bool CheckWalkingSpot(Point pos)
        {
            bool CanWalk = false;
            try
            {
                if (ValidateBounds(pos))
                    throw new OutOfGridException($"Can't walk there mate! {pos}\nDont leave the grid ;)"); //Out of grid bounds
                CanWalk = CanWalkThere[pos.X, pos.Y];
                if (!CanWalk)
                    throw new InvalidGridPositionException($"Can't walk there mate! {pos}\nThe red squares can not be walked on ;)"); //bad square
                return CanWalk;
            }
            catch (OutOfGridException ex)
            {
                return false;
            }
            catch (InvalidGridPositionException ex)
            {
                return false;
            }
        }


        public bool OutOfBounds(Point pos)
        {
            bool CanWalk = false;
            try
            {
                if (ValidateBounds(pos))
                    return true;
                return false;
            }
            catch (OutOfGridException ex)
            {
                return false;
            }
            catch (InvalidGridPositionException ex)
            {
                return false;
            }
        }

        public bool InWall (Point pos)
        {
            bool CanWalk = false;
            try
            {
                if (ValidateBounds(pos))
                    return false;
                CanWalk = CanWalkThere[pos.X, pos.Y];
                return !CanWalk;
            }
            catch (OutOfGridException ex)
            {
                return false;
            }
            catch (InvalidGridPositionException ex)
            {
                return false;
            }
        }

        public bool ValidateBounds(Point pos)
        {
            return pos.X < 0 || pos.Y < 0 || pos.X >= CanWalkThere.GetLength(0) || pos.Y >= CanWalkThere.GetLength(1);
        }

        public void SetFinish(Point finish)
        {
            Finish = finish;
        }

    }
}
