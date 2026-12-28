using CodingBlocksApp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace CodingBlocksAppTesting
{
    public class GridTests
    {
        // check if bounds are calculated correctly
        [Theory]
        [InlineData(-1, 0)]
        [InlineData(0, -1)]
        [InlineData(3, 0)]
        [InlineData(0, 3)]
        public void OutOfBoundsTest(int x, int y)
        {
            Grid grid = new Grid(3, 3);

            Assert.True(grid.ValidateBounds(new Point(x, y)));
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(0, 2)]
        [InlineData(2, 0)]
        [InlineData(2, 2)]
        public void InBoundsTest(int x, int y)
        {
            Grid grid = new Grid(3, 3);

            Assert.False(grid.ValidateBounds(new Point(x, y)));
        }

        // check if the in wall checks are correct
        [Theory]
        [InlineData(0, 0, true)]
        [InlineData(0, 1, false)]
        public void InWallTest(int x, int y, bool expected)
        {
            Grid grid = new Grid(3, 3);
            grid.SetSafeWalkingSpot(0, 1);

            Assert.Equal(expected, grid.InWall(new Point(x, y)));
        }

        // check if the method that combines them works correctly
        [Theory]
        [InlineData(-1, 0, false)] // out of bounds
        [InlineData(0, -1, false)] // out of bounds
        [InlineData(3, 0, false)]  // out of bounds
        [InlineData(0, 3, false)]  // out of bounds
        [InlineData(0, 0, false)]  // wall
        [InlineData(1, 1, true)]   // valid
        public void CheckWalkingSpotTest(int x, int y, bool expected)
        {
            Grid grid = new Grid(3, 3);

            grid.SetSafeWalkingSpot(1, 1);

            UIdetector.CloseUI(100); // close the ui grid.CheckWalkingSpot spawns

            Assert.Equal(expected, grid.CheckWalkingSpot(new Point(x, y)));
        }

    }
}
