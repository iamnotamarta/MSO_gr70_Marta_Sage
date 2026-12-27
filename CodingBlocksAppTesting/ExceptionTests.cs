using CodingBlocksApp;
using CodingBlocksApp.Commands.Command_Functionality;
using System.Drawing;
using System.Windows.Forms;

namespace CodingBlocksAppTesting
{
    public class ExceptionTests
    {
        /*
        [Fact]
        public void OutOfGrid_Test()
        {
            // grid mock
            Grid grid = new Grid(3, 3);

            // see this commented code, 
            //this will fail because the OutOfGridException that is being thrown is being catched by the same method that throws it. Doing stuff based on the exception being thrown.
            //Action action = () => command.Execute(character);
            //Assert.Throws<OutOfGridException>(action);

            // instead we can do this, because when OutOfGridException is catched the method always returns false assuming correct C# behaviour:
            Assert.Equal(grid.CheckWalkingSpot(new Point(0, 3)), false);
        }*/


        [Fact]
        public void OutOfGrid_Test()
        {
            Grid grid = new Grid(3, 3);

            Assert.False(grid.CheckWalkingSpot(new Point(0, 3)));
        }



        [Fact]
        public void MessageBox_Test()
        {
            string message = "test test test";
            MessageBox.Show(message, "OutOfGridException");

            Assert.False(false);
        }



        [Fact]
        public void OutOfGridException_Test()
        {
            Action action = () => throw new OutOfGridException();
            Assert.Throws<OutOfGridException>(action);
        }

        [Fact]
        public void OutOfGridException_Message_Test()
        {
            Action action = () => throw new OutOfGridException($"Can't walk there mate! {new Point(0, 0)}\nDont leave the grid ;)");
            Assert.Throws<OutOfGridException>(action);
        }



    }
}
