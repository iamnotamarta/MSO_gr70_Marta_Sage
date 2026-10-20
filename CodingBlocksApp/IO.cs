using System;
using System.ComponentModel.Design;
using System.Globalization;
using System.Drawing;

namespace CodingBlocksApp
{
    class IO
    {
        private List<Command> commands = new List<Command>();
        World world = new World(new Point(0, 0), 5, 5);

        static void Main()
        {
            Console.WriteLine("Select a random example program (S) or import from a text file (I)");
            string action1 = Console.ReadLine();

            if (action1 == "S")
            {

            }
            else if (action1 == "I")
            {

            }
            else
            {
                Console.WriteLine("Invalid input; Please try again.");
                return;
            }

            Console.WriteLine("Execute (X) or calculate metrics (M)");
            string action2 = Console.ReadLine();

            if (action2 == "X")
            {

            }
            else if (action2 == "M")
            {

            }
            else
            {
                Console.WriteLine("Invalid input; Please try again.");
                return;
            }

        }
    }
}