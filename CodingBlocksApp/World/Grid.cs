namespace CodingBlocksApp
{
    public class Grid
    {
        private int Width;
        private int Height;
        // Where the character can and cant walk in the grid
        public bool[,] CanWalkThere { get; private set; }
        // The goal position in the grid
        public Point Finish { get; private set; }

        public Grid(int width, int height)
        {
            Width = width;
            Height = height;
            CanWalkThere = new bool[Width, Height];
            Finish = new Point(-1, -1);
        }

        private Point ClampToGrid(Point pos)
        {
            return new Point(
                Math.Clamp(pos.X, 0, Width - 1),
                Math.Clamp(pos.Y, 0, Height - 1)
            );
        }

        /// <summary>
        /// Sets a safe walking spot in the grid
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void SetSafeWalkingSpot(int x, int y)
        {
            Point pos = ClampToGrid(new Point(x, y));
            CanWalkThere[pos.X, pos.Y] = true;
        }

        /// <summary>
        /// Sets the goal position in the grid
        /// </summary>
        /// <param name="finish"></param>
        public void SetFinish(Point finish)
        {
            Finish = ClampToGrid(finish);
        }

        /// <summary>
        /// Checks if any position in or outside the grid is a valid position
        /// </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        public virtual bool CheckWalkingSpot(Point pos)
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
            catch (OutOfGridException)
            {
                return false;
            }
            catch (InvalidGridPositionException)
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if a position is a valid or bad square
        /// </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        public bool InWall (Point pos)
        {
            if (ValidateBounds(pos))
                return false;
            return !CanWalkThere[pos.X, pos.Y];
        }

        /// <summary>
        /// Checks if any given position is inside the grid
        /// </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        public bool ValidateBounds(Point pos)
        {
            return pos.X < 0 || pos.Y < 0 || pos.X >= Width || pos.Y >= Height;
        }

    }
}
