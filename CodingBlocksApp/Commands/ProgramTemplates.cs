namespace CodingBlocksApp
{
    public interface IProgramTemplates
    {
        public List<string> template1();
        public List<string> template2();
        public List<string> template3();

        public List<string> GetRandomTemplate()
        {
            Random random = new Random();

            int selection = random.Next(3);

            switch (selection)
            {
                case 0:
                    {
                        return template1();
                    }
                case 1:
                    {
                        return template2();
                    }
                default:
                    {
                        return template3();
                    }
            }
        }
    }

    public class BeginnerTemplates : IProgramTemplates
    {
        public List<string> template1()
        {
            return new List<string> { "Move 9",
                                      "Turn right",
                                      "Move 9",
                                      "Turn right",
                                      "Move 9",
                                      "Turn right",
                                      "Move 9",
                                      "Turn right" };

        }

        public List<string> template2()
        {
            return new List<string> { "Turn right",
                                      "Move 3",
                                      "Turn left",
                                      "Move 4",
                                      "Turn left" };
        }

        public List<string> template3()
        {
            return new List<string> { "Turn right",
                                      "Move 6",
                                      "Turn left",
                                      "Move 2",
                                      "Turn right",
                                      "Move 2" };
        }
    }

    public class AdvancedTemplates : IProgramTemplates
    {
        public List<string> template1()
        {
            return new List<string> { "Repeat 4 times",
                                      "    Move 9",
                                      "    Turn right" };
        }

        public List<string> template2()
        {
            return new List<string> { "RepeatUntil WallAhead",
                                      "    Move 2",
                                      "    Turn right" };
        }

        public List<string> template3()
        {
            return new List<string> { "Move 8",
                                      "Repeat 2 times",
                                      "    Turn right",
                                      "    Move 2",
                                      "Move 1" };
        }
    }

    public class ExpertTemplates : IProgramTemplates
    {
        public List<string> template1()
        {
            return new List<string> { "Move 7",
                                      "Turn left",
                                      "Turn left",
                                      "Move 3",
                                      "Turn left",
                                      "Repeat 3 times",
                                      "    Move 1",
                                      "    Turn right",
                                      "    Repeat 5 times",
                                      "        Move 2",
                                      "Turn left" };
        }

        public List<string> template2()
        {
            return new List<string> { "Move 6",
                                      "Repeat 3 times",
                                      "    RepeatUntil WallAhead",
                                      "        Move 1",
                                      "    Turn right",
                                      "Repeat 2 times",
                                      "    RepeatUntil GridEdge",
                                      "        Move 1",
                                      "    Turn right" };
        }

        public List<string> template3()
        {
            return new List<string> { "Move 6",
                                      "Repeat 2 times",
                                      "    Turn right",
                                      "    Repeat 3 Times",
                                      "        Move 1",
                                      "Turn right" };
        }
    }
}