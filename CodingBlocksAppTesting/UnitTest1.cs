using CodingBlocksApp;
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
        public void MoveCharacter()
        {
            World world = new World(new Point(0, 0), 10, 10);

            MoveCommand command = new MoveCommand(3);
            command.Execute(world);

            Assert.Equal(world.GetCharacterPosition(), new Point(3, 0));
        }

        [Fact]
        public void TurnCharacterRight()
        {
            World world = new World(new Point(0, 0), 10, 10);

            TurnCommand command = new TurnCommand(false);
            command.Execute(world);

            Assert.Equal(world.GetCharacterDirection(), Facing.south);
        }

    }
}
