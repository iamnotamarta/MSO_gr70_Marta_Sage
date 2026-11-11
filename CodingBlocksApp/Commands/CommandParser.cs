using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{
    public class CommandParser
    {
        private CommandExecutor executor;

        public CommandParser(CommandExecutor commandExecutor)
        {
            executor = commandExecutor;
        }


        public void ConvertStrings(List<string> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                string[] words = list[i].Split(' ');


                switch (words[0])
                {
                    case "Move": { executor.AddCommand(new MoveCommand(int.Parse(words[1]))); } break;
                    case "Turn":
                        {
                            if (words[1] == "left")
                            {
                                executor.AddCommand(new TurnCommand(true));
                            }
                            else
                            {
                                executor.AddCommand(new TurnCommand(false));
                            }
                        }
                        break;
                    case "Repeat":
                        {
                            RepeatCommand repeat = new RepeatCommand(int.Parse(words[1]), []);

                            InterpretRepeat(repeat, list, i, 4);

                            i += repeat.Length();

                            executor.AddCommand(repeat);


                        }
                        break;
                    default: 
                        {
                            throw new NotSupportedException("Command \"" + words[0] + "\" could not be recognized!");
                        } break;
                }
            }
        }

        public void InterpretRepeat(RepeatCommand command, List<string> list, int index, int depth)
        {
            int i = index + 1;

            while (list[i].Length - depth >= list[i].Trim(' ').Length && i < list.Count)
            {

                string[] words = list[i].Trim(' ').Split(' ');


                switch (words[0])
                {
                    case "Move": { command.Add(new MoveCommand(int.Parse(words[1]))); } break;
                    case "Turn":
                        {
                            if (words[1] == "left")
                            {
                                command.Add(new TurnCommand(true));
                            }
                            else
                            {
                                command.Add(new TurnCommand(false));
                            }
                        }
                        break;
                    case "Repeat":
                        {
                            RepeatCommand repeat = new RepeatCommand(int.Parse(words[1]), []);

                            InterpretRepeat(repeat, list, i + 1, depth + 4);

                            i += repeat.Length();

                            command.Add(repeat);
                        }
                        break;
                    default:
                        { }
                        break;
                }

                i++;
            }
        }

    }
}
