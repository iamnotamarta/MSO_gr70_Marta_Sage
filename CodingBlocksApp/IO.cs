using CodingBlocksApp.Commands;
using CodingBlocksApp.Output;
using System;
using System.ComponentModel.Design;
using System.Globalization;

class IO
{
    //private List<Command> commands = new List<Command>();

    static void Main()
    {
        CommandReader commandReader = new CommandReader();

        Console.WriteLine("Select a random example program (S) or import from a text file (I)");
        string action1 = Console.ReadLine();

        if (action1 == "S")
        {
            commandReader.GetTemplate();
        }
        else if (action1 == "I")
        {
            Console.WriteLine("Write the path to your file");
            TxtInput txtInput = new TxtInput();
            commandReader.ConvertStrings(txtInput.ReadInput(Console.ReadLine().Trim('"')));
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
            commandReader.ExecuteCommands();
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