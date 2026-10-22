using CodingBlocksApp;
using CodingBlocksApp.Commands;
using CodingBlocksApp.Commands.Command_Functionality;
using CodingBlocksApp.Output;
using System.Drawing;

namespace CodingBlocksAppTesting
{
    public class UnitTest1
    {
        // To do this test, the Txt files folder needs to be put into the bin/debug/net10.0 folder of CodingBlocksAppTesting as well!!!
        [Theory]
        [InlineData("Txt files/1.txt", new string[] {"Move 10", "Repeat 3 times", "    Move 2", "    Turn right", "Turn left", "Move 3"})]
        [InlineData("Txt files/2.txt", new string[] {"Repeat 5 times", "    Turn left", "    Turn left", "    Repeat 2 times", "        Move 2", "        Turn right", "        Move 4"})]
        public void FileToString(string path, string[] expectation)
        { 
            TxtInput input = new TxtInput();


            Assert.Equal(input.ReadInput(path).ToArray(), expectation);
        }

        [Fact]
        public void UnsupportedCommandError()
        {
            List<string> input = new List<string> { "baba" };

            CommandExecutor executor = new CommandExecutor();
            CommandParser parser = new CommandParser(executor);

            Action action = () => parser.ConvertStrings(input);

            Assert.Throws<NotSupportedException>(action);
        }

        [Fact]
        public void MoveCharacter()
        {
            World world = new World(new Point(0, 0), 10, 10);

            MoveCommand command = new MoveCommand(3);
            command.Execute(world);

            Assert.Equal(world._character.Position, new Point(3, 0));
        }

        [Theory]
        [InlineData(true, Facing.north)]
        [InlineData(false, Facing.south)]
        public void TurnCharacter(bool turnLeft, Facing facing)
        {
            World world = new World(new Point(0, 0), 10, 10);

            TurnCommand command = new TurnCommand(turnLeft);
            command.Execute(world);

            Assert.Equal(world._character.Orientation, facing);
        }

        [Fact]
        public void ExecutingCommandList()
        {
            CommandExecutor reader = new CommandExecutor();

            reader.AddCommand(new MoveCommand(10));
            reader.AddCommand(new TurnCommand(false));
            reader.AddCommand(new MoveCommand(5));

            World world = new World(new Point(0, 0), 10, 10);

            reader.ExecuteCommands(world);

            Assert.Equal(world._character.Position, new Point(10,5));
        }

        [Fact]
        public void ExecutingRepeat()
        {
            World world = new World(new Point(0, 0), 10, 10);

            RepeatCommand repeat = new RepeatCommand(3);
            repeat.Add(new MoveCommand(2));
            repeat.Add(new TurnCommand(false));

            repeat.Execute(world);

            Assert.Equal(world._character.Position, new Point(0, 2));
        }


        [Fact]
        public void NumberOfCommandsMetric()
        {
            List<Command> commands = new List<Command>();

            commands.Add(new MoveCommand(1));
            commands.Add(new TurnCommand(false));
            commands.Add(new MoveCommand(2));

            RepeatCommand repeat = new RepeatCommand(3);
            repeat.Add(new MoveCommand(2));
            repeat.Add(new TurnCommand(true));

            commands.Add(repeat);

            Metrics metrics = new Metrics();

            Assert.Equal(metrics.GetNumCommands(commands), 6);
        }

        [Fact]
        public void NumberOfRepeatsMetric()
        {
            List<Command> commands = new List<Command>();

            commands.Add(new MoveCommand(3));

            RepeatCommand repeat1 = new RepeatCommand(2);

            repeat1.Add(new MoveCommand(1));
            repeat1.Add(new TurnCommand(false));

            RepeatCommand repeat2 = new RepeatCommand(3);

            repeat2.Add(new MoveCommand(2));

            repeat1.Add(repeat2);

            commands.Add(repeat1);

            RepeatCommand repeat3 = new RepeatCommand(2);

            repeat3.Add(new MoveCommand(1));

            commands.Add(repeat3);

            Metrics metrics = new Metrics();

            Assert.Equal(metrics.GetNumRepeats(commands), 3);
        }

        [Fact]
        public void MaxNestingMetric()
        {
            List<Command> commands = new List<Command>();

            commands.Add(new MoveCommand(3));

            RepeatCommand repeat1 = new RepeatCommand(2);

            repeat1.Add(new MoveCommand(1));
            repeat1.Add(new TurnCommand(false));

            RepeatCommand repeat2 = new RepeatCommand(3);

            repeat2.Add(new MoveCommand(2));

            RepeatCommand repeat3 = new RepeatCommand(2);

            repeat3.Add(new MoveCommand(1));

            repeat2.Add(repeat3);

            repeat1.Add(repeat2);

            commands.Add(repeat1);

            RepeatCommand repeat4 = new RepeatCommand(2);

            repeat4.Add(new MoveCommand(1));

            RepeatCommand repeat5 = new RepeatCommand(2);

            repeat5.Add(new MoveCommand(2));

            repeat4.Add(repeat5);

            commands.Add(repeat4);

            Metrics metrics = new Metrics();

            Assert.Equal(metrics.GetMaxNesting(commands), 3);
        }
    }
}
