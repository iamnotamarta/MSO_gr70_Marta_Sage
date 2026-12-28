using CodingBlocksApp;
using CodingBlocksApp.Commands.Command_Functionality;
using NSubstitute;
using System.Drawing;

namespace CodingBlocksAppTesting
{

    public class CommandTests
    {

        // Test for turning in both directions
        [Theory]
        [InlineData(true, "Turn left")]
        [InlineData(false, "Turn right")]
        public void TurnCommandExecute(bool turnLeft, string result)
        {
            TurnCommand command = new TurnCommand(turnLeft);

            // Mock for Character so we don't run into any issues when the character is turned
            var character = Substitute.For<Character>(new Point(0, 0), Facing.east);

            Assert.Equal(result, command.Execute(character));
        }

        
        // Test for the move command; It's not worth it to try this with different input data, since there isn't really any logic involved
        [Fact]
        public void MoveCommandExecute()
        {
            MoveCommand command = new MoveCommand(2);

            // mock for Character so we don't run into problems when the character is moved
            // also means we don't run into issues with the grid
            var character = Substitute.For<Character>(new Point(0, 0), Facing.east);

            Assert.Equal("Move 2", command.Execute(character));
        }

        // Test to see if repeat command returns a compilation of its contents (meaning it also executes correctly)
        // We only need to check with >1 commands to check that the list is fully executed, and with >1 iterations to check that it reveals
        [Fact]
        public void MultipleRepeats()
        {
            Character character = new Character(new Point(0, 0), Facing.east);

            // Mocks for the commands within the repeat command
            var move = Substitute.For<MoveCommand>(1);
            move.Execute(default).ReturnsForAnyArgs("Move 1");

            var turn = Substitute.For<TurnCommand>(false);
            turn.Execute(default).ReturnsForAnyArgs("Turn right");

            RepeatCommand command = new RepeatCommand(2, new List<Command> { move, turn });

            Assert.Equal("Move 1, Turn right, Move 1, Turn right", command.Execute(character));
        }

        // Check that the repeat command also works if we only want to repeat once
        [Fact]
        public void SingleRepeat()
        {
            Character character = new Character(new Point(0, 0), Facing.east);

            // Mocks for the commands within the repeat command
            var move = Substitute.For<MoveCommand>(1);
            move.Execute(default).ReturnsForAnyArgs("Move 1");

            var turn = Substitute.For<TurnCommand>(false);
            turn.Execute(default).ReturnsForAnyArgs("Turn right");

            RepeatCommand command = new RepeatCommand(1, new List<Command> { move, turn });

            Assert.Equal("Move 1, Turn right", command.Execute(character));
        }

        [Theory]
        [InlineData(0)] // repeat a command zero times
        [InlineData(-1)] // repeating a negative amount of times should also result in nothing happening
        public void NoRepeats(int amount)
        {
            Character character = new Character(new Point(0, 0), Facing.east);

            // Mocks for the commands within the repeat command
            var move = Substitute.For<MoveCommand>(1);
            move.Execute(default).ReturnsForAnyArgs("Move 1");

            var turn = Substitute.For<TurnCommand>(false);
            turn.Execute(default).ReturnsForAnyArgs("Turn right");

            RepeatCommand command = new RepeatCommand(amount, new List<Command> { move, turn });

            Assert.Equal("", command.Execute(character));
        }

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

            UIcloser.CloseUI(100); // close the ui grid.CheckWalkingSpot spawns

            Assert.Equal(expected, grid.CheckWalkingSpot(new Point(x, y)));
        }


    }
}
