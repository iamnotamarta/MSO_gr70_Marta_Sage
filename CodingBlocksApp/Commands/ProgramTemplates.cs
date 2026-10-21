using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{
    public enum Template
    {
        EASY,
        MEDIUM,
        ADVANCED
    }

    public class ProgramTemplates
    {
        private Random random = new Random();

        private List<Command> easyTemplate = new List<Command> { new MoveCommand(10),
                                                             new TurnCommand(false),
                                                             new MoveCommand(10),
                                                             new TurnCommand(false),
                                                             new MoveCommand(10),
                                                             new TurnCommand(false),
                                                             new MoveCommand(10),
                                                             new TurnCommand(false) };

        private List<Command> mediumTemplate = new List<Command>();

        private List<Command> hardTemplate = new List<Command> { new MoveCommand(5),
                                                             new TurnCommand(true),
                                                             new TurnCommand(true),
                                                             new MoveCommand(3),
                                                             new TurnCommand(false) };

        public void CreateMediumTemplate()
        {
            RepeatCommand command = new RepeatCommand(4);
            command.Add(new MoveCommand(10));
            command.Add(new TurnCommand(false));

            mediumTemplate.Add(command);
        }

        public void CreateHardTemplate()
        {
            RepeatCommand command1 = new RepeatCommand(3);
            command1.Add(new MoveCommand(1));
            command1.Add(new TurnCommand(false));

            RepeatCommand command2 = new RepeatCommand(5);
            command2.Add(new MoveCommand(2));

            command1.Add(command2);

            hardTemplate.Add(command1);
            hardTemplate.Add(new TurnCommand(true));
        }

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
                        CreateMediumTemplate();
                        return mediumTemplate;
                    }
                default:
                    {
                        Console.WriteLine("Advanced template selected!");
                        CreateHardTemplate();
                        return hardTemplate;
                    }
            }
        }
    }
}