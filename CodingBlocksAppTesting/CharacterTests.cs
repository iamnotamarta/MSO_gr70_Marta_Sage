using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

using CodingBlocksApp;

using NSubstitute;

namespace CodingBlocksAppTesting
{
    public class CharacterTests
    {
        // Test for character movement in all directions
        // The starting position is (3,3) so that grid edges aren't an issue
        [Theory]
        [InlineData(Facing.east, 4, 3)]
        [InlineData(Facing.north, 3, 2)]
        [InlineData(Facing.west, 2, 3)]
        [InlineData(Facing.south, 3, 4)]
        public void MoveCharacterInBoundsTest(Facing direction, int expectedX, int expectedY)
        {
            // Mock for grid
            var grid = Substitute.For<Grid>(3, 3);
            grid.CheckWalkingSpot(default).ReturnsForAnyArgs(true);

            Character character = new Character(new Point(3, 3), direction, grid);

            Point expectedPosition = new Point(expectedX, expectedY);
            character.Move(1);

            Assert.Equal(expectedPosition, character.Position);
        }

        // Trying to move out of bounds should prevent the movement from happening
        [Fact]
        public void MoveCharacterOutOfBoundsTest()
        {
            // Mock for grid to prevent exceptions from being thrown
            var grid = Substitute.For<Grid>(3, 3);
            grid.CheckWalkingSpot(default).ReturnsForAnyArgs(false);

            Point startingPosition = new Point(0, 0);
            Character character = new Character(startingPosition, Facing.north, grid);

            character.Move(1);

            // Check that character has not moved from starting position
            Assert.Equal(startingPosition, character.Position);
        }
    }
}
