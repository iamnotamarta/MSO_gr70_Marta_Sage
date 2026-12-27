using CodingBlocksApp;
using CodingBlocksApp.Commands.Command_Functionality;
using NSubstitute;
using System.Drawing;
using System.Windows.Forms;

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

            Character character = new Character(new Point(0,0), Facing.east);

            Assert.Equal(result, command.Execute(character));
        }

        
        // Test for the move command; It's not worth it to try this with different input data, since there isn't really any logic involved
        [Fact]
        public void MoveCommandExecute()
        {
            // Mock for Grid
            var grid = Substitute.For<Grid>(3,3);
            grid.CheckWalkingSpot(new Point(1, 0)).Returns(true);
            grid.CheckWalkingSpot(new Point(2, 0)).Returns(true);

            MoveCommand command = new MoveCommand(2);

            Character character = new Character(new Point(0, 0), Facing.east, grid);

            Assert.Equal("Move 2", command.Execute(character));
        }

        // Test to see if repeat command returns a compilation of its contents (meaning it also executes correctly)
        // We only need to check with >1 commands to check that the list is fully executed, and with >1 iterations to check that it reveals
        [Fact]
        public void RepeatCommandExecute()
        {
            // Mock for Grid
            var grid = Substitute.For<Grid>(2, 2);
            grid.CheckWalkingSpot(new Point(1, 0)).Returns(true);
            grid.CheckWalkingSpot(new Point(1, 1)).Returns(true);

            Character character = new Character(new Point(0, 0), Facing.east, grid);

            // Mocks for the commands within the repeat command
            var move = Substitute.For<MoveCommand>(1);
            move.Execute(default).ReturnsForAnyArgs("Move 1");

            var turn = Substitute.For<TurnCommand>(false);
            turn.Execute(default).ReturnsForAnyArgs("Turn right");

            RepeatCommand command = new RepeatCommand(2, new List<Command> { move, turn });

            Assert.Equal("Move 1, Turn right, Move 1, Turn right", command.Execute(character));
        }

    }
}
