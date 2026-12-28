using System;
using System.Collections.Generic;
using System.Text;

using System.Drawing;

using CodingBlocksApp;
using CodingBlocksApp.Commands.Command_Functionality;
using NSubstitute;

namespace CodingBlocksAppTesting
{
    // A class that checks method unique to repeating commands
    // For general Command methods like Execute(), see CommandTests
    public class RepeatCommandsPropertiesTests
    {
        /* Length */
        
        [Fact]
        public void RepeatLengthTest()
        {
            List<Command> commandList = new List<Command> { new MoveCommand(1), new TurnCommand(true), new MoveCommand(2) };

            // It doesn't matter if we use a RepeatCommand or RepeatUntilCommand
            // as neither class overrides the Length() method in BaseRepeat
            RepeatCommand repeat = new RepeatCommand(1, commandList);

            Assert.Equal(3, repeat.Length());
        }

        [Fact]
        public void LengthWithNesting()
        {
            List<Command> commandList = new List<Command> { new RepeatCommand(1,
                new List<Command> { new MoveCommand(1), new TurnCommand(true) } ), new MoveCommand(1) };

            RepeatCommand repeat = new RepeatCommand(1, commandList);

            Assert.Equal(4, repeat.Length());
        }

        // When there are no commands in the command list of a repeat command, the length should be 0
        [Fact]
        public void LengthZeroCommands()
        {
            RepeatCommand repeat = new RepeatCommand(1, new List<Command> { });

            Assert.Equal(0, repeat.Length());
        }



        /* Nesting */


        // When there are no nested commands, nesting should be 0
        [Fact]
        public void NoNestingTest()
        {
            List<Command> commandList = new List<Command> { new MoveCommand(1), new TurnCommand(true), new MoveCommand(2) };

            // It doesn't matter if we use a RepeatCommand or RepeatUntilCommand
            // as neither class overrides the Nesting() method in BaseRepeat
            RepeatCommand repeat = new RepeatCommand(1, commandList);

            Assert.Equal(0, repeat.Nesting());
        }

        // Where there is only one instance of nesting
        [Fact]
        public void SimpleNestingTest()
        {
            List<Command> commandList = new List<Command> { new RepeatCommand(1,
                new List<Command> { new MoveCommand(1), new TurnCommand(true) } ), new MoveCommand(1) };

            RepeatCommand repeat = new RepeatCommand(1, commandList);

            Assert.Equal(1, repeat.Nesting());
        }

        // A test where there are two instances of nesting and one is bigger than the other
        [Fact]
        public void MultipleNestingInstancesTest()
        {
            List<Command> commandList = new List<Command> { new RepeatCommand(1,
                new List<Command> { new MoveCommand(1), new TurnCommand(true) } ), new MoveCommand(1), new RepeatUntilCommand(ConditionType.GridEdge, 
                    new List<Command> { new RepeatCommand(1, new List<Command> { new MoveCommand(1) } ) } ) };

            RepeatCommand repeat = new RepeatCommand(1, commandList);

            Assert.Equal(2, repeat.Nesting());
        }



        /* RepeatsInList */


        [Fact]
        public void NoRepeatsInListTest()
        {
            List<Command> commandList = new List<Command> { new MoveCommand(1), new TurnCommand(true), new MoveCommand(2) };

            // It doesn't matter if we use a RepeatCommand or RepeatUntilCommand
            // as neither class overrides the RepeatsInList() method in BaseRepeat
            RepeatCommand repeat = new RepeatCommand(1, commandList);

            Assert.Equal(0, repeat.RepeatsInList());
        }


        // A test where there are >0 repeats in the command list and there is no nesting
        [Fact]
        public void SimpleRepeatsInListTest()
        {
            List<Command> commandList = new List<Command> { new RepeatCommand(1,
                new List<Command> { new MoveCommand(1), new TurnCommand(true) } ), 
                new RepeatUntilCommand(ConditionType.GridEdge, new List<Command> { new TurnCommand(true) }),
                new RepeatCommand(2, new List<Command> {new MoveCommand(2) } )};

            RepeatCommand repeat = new RepeatCommand(1, commandList);

            Assert.Equal(3, repeat.RepeatsInList());
        }

        // A test where repeats are nested
        [Fact]
        public void NestedRepeatsInListTest()
        {
            List<Command> commandList = new List<Command> { new RepeatCommand(1,
                new List<Command> { new MoveCommand(1), new TurnCommand(true) } ), new MoveCommand(1), new RepeatUntilCommand(ConditionType.GridEdge,
                    new List<Command> { new RepeatCommand(1, new List<Command> { new MoveCommand(1) } ) } ) };

            RepeatCommand repeat = new RepeatCommand(1, commandList);

            Assert.Equal(3, repeat.RepeatsInList());
        }



        /* RepwatUntil methods */

        [Theory]
        [InlineData(0, 0, Facing.west, true)] // at the edge of the grid and facing it
        [InlineData(0, 0, Facing.east, false)] // at the edge of the grid but not facing it
        [InlineData(3, 3, Facing.east, false)] // not at the edge of the grid
        public void GridEdgeConditionMetTest(int x, int y, Facing direction, bool expected)
        {
            RepeatUntilCommand command = new RepeatUntilCommand(ConditionType.GridEdge, new List<Command> { new MoveCommand(1) });

            Character character = new Character(new Point(x, y), direction, new Grid(5, 5));

            Assert.Equal(expected, command.ConditionMet(character));
        }


        // A test for the WallAhead condition where there is a wall at position (3,3) of the grid
        [Theory]
        [InlineData(2, 3, Facing.east, true)] // standing next to a wall and facing it
        [InlineData(2, 3, Facing.south, false)] // standing next to a wall but not facing it
        [InlineData(1, 1, Facing.east, false)] // not near a wall
        public void WallAheadConditionMetTest(int x, int y, Facing direction, bool expected)
        {
            RepeatUntilCommand command = new RepeatUntilCommand(ConditionType.WallAhead, new List<Command> { new MoveCommand(1) });

            // Mock for Grid
            var grid = Substitute.For<Grid>(5, 5);
            grid.InWall(new Point(3, 3)).Returns(true); // The location of the wall
            grid.InWall(new Point(2, 4)).Returns(false);
            grid.InWall(new Point(2, 1)).Returns(false);
            
            Character character = new Character(new Point(x, y), direction, grid);

            Assert.Equal(expected, command.ConditionMet(character));
        }


        [Theory]
        [InlineData(2, 2, Facing.east, 3, 2)]
        [InlineData(2, 2, Facing.west, 1, 2)]
        [InlineData(2, 2, Facing.north, 2, 1)]
        [InlineData(2, 2, Facing.south, 2, 3)]
        [InlineData(0, 0, Facing.west, -1, 0)] // test to see if negative positions are recognized
        public void PointAheadTest(int startX, int startY, Facing direction, int expectedX, int expectedY)
        {
            RepeatUntilCommand command = new RepeatUntilCommand(ConditionType.WallAhead, new List<Command> { new MoveCommand(1) });

            Character character = new Character(new Point(startX, startY), direction);

            Assert.Equal(new Point(expectedX, expectedY), command.PointAhead(character));
        }
    }
}
