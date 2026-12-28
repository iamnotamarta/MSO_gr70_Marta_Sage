using CodingBlocksApp;
using CodingBlocksApp.Commands.Command_Functionality;

using NSubstitute;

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
        public void ParsingException(string input)
        {
            var mockException = Substitute.For<InvalidSyntaxException>();
            mockException.When(x => x.ShowPopup(Arg.Any<string>())).DoNotCallBase();

            CommandParser parser = new CommandParser();

            List<string> commandList = new List<string> { input };
            string[] inputArray = input.Split(' ');

            Action action = () => parser.ReadCommandType(inputArray, commandList, 0, 0);

            Assert.Throws<InvalidSyntaxException>(action);
        }
    }
}
