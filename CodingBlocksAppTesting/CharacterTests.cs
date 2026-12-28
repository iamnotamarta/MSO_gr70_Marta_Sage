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



        // test a left and right turn for each orientation
        [Theory]
        [InlineData(Facing.north, Facing.west)]
        [InlineData(Facing.west, Facing.south)]
        [InlineData(Facing.south, Facing.east)]
        [InlineData(Facing.east, Facing.north)]
        public void TurnLeft_Test(Facing orientation, Facing expected)
        {
            Character character = new Character(new Point(0, 0), orientation);

            character.Turn(true);

            Assert.Equal(expected, character.Orientation);
        }
        [Theory]
        [InlineData(Facing.north, Facing.east)]
        [InlineData(Facing.east, Facing.south)]
        [InlineData(Facing.south, Facing.west)]
        [InlineData(Facing.west, Facing.north)]
        public void TurnRight_Test(Facing orientation, Facing expected)
        {
            Character character = new Character(new Point(0, 0), orientation);

            character.Turn(false);

            Assert.Equal(expected, character.Orientation);
        }

        // CanCommand test for turn
        [Theory]
        [InlineData(Facing.north, true)]
        [InlineData(Facing.north, false)]
        [InlineData(Facing.east, true)]
        [InlineData(Facing.east, false)]
        [InlineData(Facing.south, true)]
        [InlineData(Facing.south, false)]
        [InlineData(Facing.west, true)]
        [InlineData(Facing.west, false)]
        public void Turn_CanCommand_Test(Facing orientation, bool turnLeft)
        {
            Character character = new Character(new Point(0, 0), orientation);

            // https://stackoverflow.com/questions/5508050/how-to-get-a-property-value-based-on-the-name
            character.GetType().GetProperty(nameof(Character.CanCommand)).SetValue(character, false);

            character.Turn(turnLeft);

            // check if orientation hasnt changed
            Assert.Equal(orientation, character.Orientation);
        }



    }
}
