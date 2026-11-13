using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{
    public class ProgramTemplates
    {
        private readonly Random random = new Random();


        private readonly List<string> beginnerTemplate1 = new List<string> { "Move 10",
                                                                             "Turn right",
                                                                             "Move 10",
                                                                             "Turn right",
                                                                             "Move 10",
                                                                             "Turn right",
                                                                             "Move 10",
                                                                             "Turn right" };

        private readonly List<string> beginnerTemplate2 = new List<string> { "Turn right",
                                                                             "Move 3",
                                                                             "Turn left",
                                                                             "Move 4",
                                                                             "Turn left" };

        private readonly List<string> beginnerTemplate3 = new List<string> { "Turn right",
                                                                             "Move 6",
                                                                             "Turn left",
                                                                             "Move 2",
                                                                             "Turn right",
                                                                             "Move 2" };


        private readonly List<string> advancedTemplate1 = new List<string> { "Repeat 4 times",
                                                                             "    Move 10",
                                                                             "    Turn right" };

        private readonly List<string> advancedTemplate2 = new List<string> { "RepeatUntil WallAhead",
                                                                             "    Move 10",
                                                                             "    Turn right" };

        private readonly List<string> advancedTemplate3 = new List<string> { "Move 2",
                                                                             "Repeat 2 times",
                                                                             "    Turn right",
                                                                             "    Move 2",
                                                                             "Move 1" };



        private readonly List<string> expertTemplate1 = new List<string> { "Move 5",
                                                                           "Turn left",
                                                                           "Turn left",
                                                                           "Move 3",
                                                                           "Turn right",
                                                                           "Repeat 3 times",
                                                                           "    Move 1",
                                                                           "    Turn right",
                                                                           "    Repeat 5 times",
                                                                           "        Move 2",
                                                                           "Turn left" };

        private readonly List<string> expertTemplate2 = new List<string> { "Repeat 3 times",
                                                                           "    RepeatUntil WallAhead",
                                                                           "        Move 1",
                                                                           "    Turn right",
                                                                           "Repeat 2 times",
                                                                           "    RepeatUntil GridEdge",
                                                                           "        Move 1",
                                                                           "    Turn right" };

        private readonly List<string> expertTemplate3 = new List<string> { "Repeat 2 times",
                                                                           "    Turn right",
                                                                           "    Repeat 3 Times",
                                                                           "        Move 1",
                                                                           "Turn left",
                                                                           "Move 2" };




        public List<string> GetBeginnerTemplate()
        {
            int selection = random.Next(3);

            switch (selection)
            {
                case 0:
                    {
                        return beginnerTemplate1;
                    }
                case 1:
                    {
                        return beginnerTemplate2;
                    }
                default:
                    {
                        return beginnerTemplate3;
                    }
            }
        }

        public List<string> GetAdvancedTemplate()
        {
            int selection = random.Next(3);

            switch (selection)
            {
                case 0:
                    {
                        return advancedTemplate1;
                    }
                case 1:
                    {
                        return advancedTemplate2;
                    }
                default:
                    {
                        return advancedTemplate3;
                    }
            }
        }

        public List<string> GetExpertTemplate()
        {
            int selection = random.Next(3);

            switch (selection)
            {
                case 0:
                    {
                        return expertTemplate1;
                    }
                case 1:
                    {
                        return expertTemplate2;
                    }
                default:
                    {
                        return expertTemplate3;
                    }
            }
        }
    }
}