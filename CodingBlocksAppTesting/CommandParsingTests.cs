using CodingBlocksApp;
using CodingBlocksApp.Commands.Command_Functionality;

using NSubstitute;

namespace CodingBlocksAppTesting
{
    public class CommandParsingTests
    {
        [Fact]
        public void ParsingBasicCommands()
        {
            CommandParser parser = new CommandParser();

            List<string> stringCommands = new List<string> { "Move 2", "Turn right" };

            List<Command> expectedResults = new List<Command> { new MoveCommand(2), new TurnCommand(false) };

            Assert.Equivalent(expectedResults, parser.ConvertStrings(stringCommands));
        }

        [Fact]
        public void ParsingRepeatCommand()
        {
            CommandParser parser = new CommandParser();

            List<string> stringCommands = new List<string> { "Repeat 3 times", "    Move 1" };

            List<Command> expectedResults = new List<Command> { new RepeatCommand(3, new List<Command> { new MoveCommand(1) }) };

            Assert.Equivalent(expectedResults, parser.ConvertStrings(stringCommands));
        }

        [Fact]
        public void ParsingNestedRepeat()
        {
            CommandParser parser = new CommandParser();

            List<string> stringCommands = new List<string> { "Repeat 2 times", "    Repeat 3 times", "        Move 1" };

            List<Command> expectedResults = new List<Command> { new RepeatCommand(3, new List<Command>
                                                                                       { new RepeatCommand(3, new List<Command>
                                                                                                                { new MoveCommand(1) })}) };

            Assert.Equivalent(expectedResults, parser.ConvertStrings(stringCommands));
        }


        [Fact]
        public void ReadCommandTypeMove()
        {
            CommandParser parser = new CommandParser();

            List<string> commandsList = new List<string> { "Move 1" };
            string[] input = { "Move", "1" };

            Command expectedOutput = new MoveCommand(1);

            Assert.Equivalent(expectedOutput, parser.ReadCommandType(input, commandsList, 0, 0));
        }

        [Theory]
        [InlineData("left", true)]
        [InlineData("right", false)]
        public void ReadCommandTypeTurn(string direction, bool expectedTurnLeft)
        {
            CommandParser parser = new CommandParser();

            List<string> commandsList = new List<string> { "Turn " + direction };
            string[] input = { "Turn", direction };

            Command expectedOutput = new TurnCommand(expectedTurnLeft);

            Assert.Equivalent(expectedOutput, parser.ReadCommandType(input, commandsList, 0, 0));
        }

        [Theory]
        [InlineData("baba")] // not a valid command
        [InlineData("Move baba")] // valid command with an invalid argument
        [InlineData("Turn baba")]
        public void ParsingExceptionTest(string input)
        {
            CommandParser parser = new CommandParser();

            List<string> commandList = new List<string> { input };
            string[] inputArray = input.Split(' ');

            Action action = () => parser.ReadCommandType(inputArray, commandList, 0, 0);

            UIdetector.CloseUI(200);

            Assert.Throws<InvalidSyntaxException>(action);
        }

        [Theory]
        [InlineData("GridEdge", ConditionType.GridEdge)]
        [InlineData("WallAhead", ConditionType.WallAhead)]
        public void ReadConditionTest(string condition, ConditionType expected)
        {
            CommandParser parser = new CommandParser();

            Assert.Equal(expected, parser.ReadCondition(condition));
        }

        [Fact]
        public void InvalidConditionSyntax()
        {
            CommandParser parser = new CommandParser();

            string invalidCondition = "baba";
            Action action = () => parser.ReadCondition(invalidCondition);

            UIdetector.CloseUI(100);

            Assert.Throws<InvalidSyntaxException>(action);
        }

        [Fact]
        public void ParseRepeat()
        {
            CommandParser parser = new CommandParser();

            List<string> commandList = new List<string> { "Repeat 2 times", "    Move 1" };

            RepeatCommand repeatCommand = new RepeatCommand(2, new List<Command> { });
            RepeatCommand expectedResult = new RepeatCommand(2, new List<Command> { new MoveCommand(2) });

            parser.InterpretRepeat(repeatCommand, commandList, 0, 4);

            Assert.Equivalent(expectedResult, repeatCommand);
        }

        [Fact]
        public void ParseNestedrepeat()
        {
            CommandParser parser = new CommandParser();

            List<string> commandList = new List<string> { "Repeat 2 times", "    Repeat 3 times", "        Move 1" };

            RepeatCommand repeatCommand = new RepeatCommand(2, new List<Command> { });
            RepeatCommand expectedResult = new RepeatCommand(2, 
                new List<Command> { new RepeatCommand(3, 
                    new List<Command> { new MoveCommand(1) })});

            parser.InterpretRepeat(repeatCommand, commandList, 0, 4);

            Assert.Equivalent(expectedResult, repeatCommand);
        }


        // RepeatUntil should be parsed in the same way as a repeat command
        // This tests checks that assumption
        [Fact]
        public void ParseRepeatUntil()
        {
            CommandParser parser = new CommandParser();

            List<string> commandList = new List<string> { "RepeatUntil GridEdge", "    Move 1" };

            RepeatUntilCommand repeatUntil = new RepeatUntilCommand(ConditionType.GridEdge, new List<Command> { });
            RepeatUntilCommand expectedResult = new RepeatUntilCommand(ConditionType.GridEdge, new List<Command> { new MoveCommand(1) });

            parser.InterpretRepeat(repeatUntil, commandList, 0, 4);

            Assert.Equivalent(expectedResult, repeatUntil);
        }
    }
}
