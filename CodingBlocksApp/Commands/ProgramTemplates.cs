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
        public List<Command> easyTemplate = new List<Command> { new MoveCommand(10),
                                                            new TurnCommand(false),
                                                            new MoveCommand(10),
                                                            new TurnCommand(false),
                                                            new MoveCommand(10),
                                                            new TurnCommand(false),
                                                            new MoveCommand(10),
                                                            new TurnCommand(false)};


        public void GetRandomTemplate()
        {

        }
    }
}