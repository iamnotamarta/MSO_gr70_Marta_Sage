using CodingBlocksApp;
using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksAppTesting
{
    public class CommandHandlingTests
    {
        [Fact]
        public void ParsingBasicCommands()
        {
            CommandParser parser = new CommandParser();

            List<string> stringCommands = new List<string> { "Move 2", "Turn right" };

            List<Command> expectedResults = new List<Command> { new MoveCommand(2), new TurnCommand(false) };

            Assert.Equivalent(parser.ConvertStrings(stringCommands), expectedResults);
        }

        [Fact]
        public void ParsingRepeatCommand()
        {
            CommandParser parser = new CommandParser();

            List<string> stringCommands = new List<string> { "Repeat 3 times", "    Move 1" };

            List<Command> expectedResults = new List<Command> { new RepeatCommand(3, new List<Command> { new MoveCommand(1) } ) };

            Assert.Equivalent(parser.ConvertStrings(stringCommands), expectedResults);
        }

        [Fact]
        public void ParsingNestedRepeat()
        {
            CommandParser parser = new CommandParser();

            List<string> stringCommands = new List<string> { "Repeat 2 times", "    Repeat 3 times", "        Move 1" };

            List<Command> expectedResults = new List<Command> { new RepeatCommand(3, new List<Command> 
                                                                                       { new RepeatCommand(3, new List<Command> 
                                                                                                                { new MoveCommand(1) })}) };

            Assert.Equivalent(parser.ConvertStrings(stringCommands), expectedResults);
        }
    }
}
