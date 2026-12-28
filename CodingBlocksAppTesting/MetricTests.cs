using CodingBlocksApp;
using CodingBlocksApp.Commands;
using CodingBlocksApp.Commands.Command_Functionality;
using System.Drawing;

namespace CodingBlocksAppTesting
{
    public class MetricTests
    {
        [Fact]
        public void NumberOfCommandsMetric()
        {
            List<Command> commands = new List<Command> { new MoveCommand(1),
                                                         new TurnCommand(false),
                                                         new RepeatCommand(3, new List<Command> { new MoveCommand(2),
                                                                                                  new TurnCommand(true) })};


            Metrics metrics = new Metrics();

            Assert.Equal(metrics.GetNumCommands(commands), 5);
        }

        [Fact]
        public void NumberOfRepeatsMetric()
        {
            List<Command> commands = new List<Command> { new  MoveCommand(3),
                                                         new RepeatCommand(2, new List<Command> { new TurnCommand(false),
                                                                                                  new RepeatCommand(3, new List<Command> { new MoveCommand(1) })}),
                                                         new RepeatCommand(2, new List<Command> { new MoveCommand(1) })};

            Metrics metrics = new Metrics();

            Assert.Equal(metrics.GetNumRepeats(commands), 3);
        }

        [Fact]
        public void MaxNestingMetric()
        {
            List<Command> commands = new List<Command> { new MoveCommand(3),
                                                         new RepeatCommand(2, new List<Command> { new TurnCommand(false),
                                                                                                  new RepeatCommand(3, new List<Command> { new MoveCommand(1),
                                                                                                                                           new RepeatCommand(2, new List<Command> { new MoveCommand(1) })})}),
                                                         new RepeatCommand(2, new List<Command> { new RepeatCommand(2, new List<Command> { new MoveCommand(2) }) })};


            Metrics metrics = new Metrics();

            Assert.Equal(metrics.GetMaxNesting(commands), 3);
        }
    }
}
