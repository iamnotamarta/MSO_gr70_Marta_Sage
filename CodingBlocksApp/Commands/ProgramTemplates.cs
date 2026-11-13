using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{
    public class ProgramTemplates
    {
        private readonly Random random = new Random();

        private readonly List<Command> easyTemplate = new List<Command> { new MoveCommand(10),
                                                             new TurnCommand(false),
                                                             new MoveCommand(10),
                                                             new TurnCommand(false),
                                                             new MoveCommand(10),
                                                             new TurnCommand(false),
                                                             new MoveCommand(10),
                                                             new TurnCommand(false) };

        private readonly List<Command> mediumTemplate = new List<Command> { new RepeatCommand(4, new List<Command> { new MoveCommand(10), 
                                                                                                            new TurnCommand(false) }) };

        private readonly List<Command> hardTemplate = new List<Command> { new MoveCommand(5),
                                                                 new TurnCommand(true),
                                                                 new TurnCommand(true),
                                                                 new MoveCommand(3),
                                                                 new TurnCommand(false),
                                                                 new RepeatCommand(3, new List<Command> { new MoveCommand(1),
                                                                                                          new TurnCommand(false),
                                                                                                          new RepeatCommand(5, new List<Command> { new MoveCommand(2) })}),
                                                                 new TurnCommand(true) };


        public List<Command> GetRandomTemplate()
        {
            int selection = random.Next(3);

            switch (selection)
            {
                case 0:
                    {
                        Console.WriteLine("Easy template selected!");
                        return easyTemplate;
                    }
                case 1:
                    {
                        Console.WriteLine("Medium template selected!");
                        return mediumTemplate;
                    }
                default:
                    {
                        Console.WriteLine("Advanced template selected!");
                        return hardTemplate;
                    }
            }
        }
    }
}