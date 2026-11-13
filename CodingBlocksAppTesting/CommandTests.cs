using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

using CodingBlocksApp;
using CodingBlocksApp.Commands;
using CodingBlocksApp.Commands.Command_Functionality;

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

            Assert.Equal(command.Execute(character), result);
        }

        
        // Test for the move command; It's not worth it to try this with different input data, since there isn't really any logic involved
        [Fact]
        public void MoveCommandExecute()
        {
            MoveCommand command = new MoveCommand(3);

            Character character = new Character(new Point(0, 0), Facing.east);

            Assert.Equal(command.Execute(character), "Move 3");
        }

        // Test to see if repeat command returns a compilation of its contents (meaning it also executes correctly)
        // We only need to check with >1 commands to check that the list is fully executed, and with >1 iterations to check that it reveals
        [Fact]
        public void RepeatCommandExecute()
        {
            RepeatCommand command = new RepeatCommand(2, new List<Command> { new MoveCommand(2), new TurnCommand(false) });

            Character character = new Character(new Point(0, 0), Facing.east);

            Assert.Equal(command.Execute(character), "Move 2, Turn right, Move 2, Turn right");
        }

    }
}
