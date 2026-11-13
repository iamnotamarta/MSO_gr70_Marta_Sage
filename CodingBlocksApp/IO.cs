using CodingBlocksApp.Commands;
using CodingBlocksApp.Output;
using System;
using System.ComponentModel.Design;
using System.Drawing;
using System.Globalization;

//using CommandUI;

namespace CodingBlocksApp
{
    class IO
    {
        [STAThread]
        static void Main()
        {
            //CommandUI.Program.Main();
            CommandExecutor executor = new CommandExecutor();
            //CommandParser parser = new CommandParser(executor);
            World world = new World(new Point(0, 0), 10, 10);

            Console.WriteLine("Select a random example program (S) or import from a text file (I)");
            string action1 = Console.ReadLine();

            if (action1 == "S")
            {
                //executor.GetTemplate();
            }
            else if (action1 == "I")
            {
                Console.WriteLine("Write the path to your file, e.g. \"Txt files/1.txt\"");
                TxtInput txtInput = new TxtInput();
                //parser.ConvertStrings(txtInput.ReadInput(Console.ReadLine().Trim('"')));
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
                //executor.UseCommands(world);
                world.SaveEndstate();
            }
            else if (action2 == "M")
            {
                //int[] metrics = executor.GetMetrics();

                //Console.WriteLine("These are the metrics of the program:");
                //Console.WriteLine("Number of commands: " + metrics[0]);
                //Console.WriteLine("Mumber of repeats: " + metrics[1]);
                //Console.WriteLine("Maximum number of nesting: " + metrics[2]);
            }
            else
            {
                Console.WriteLine("Invalid input; Please try again.");
                return;
            }
        }
    }
}