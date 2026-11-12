using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{
    public class CommandParser
    {
        private readonly CommandExecutor executor;

        public CommandParser(CommandExecutor commandExecutor)
        {
            executor = commandExecutor;
        }


        public void ConvertStrings(List<string> list)
        {
            int index = 0;

            while (index < list.Count)
            {
                string[] words = list[index].Split(' ');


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

                            InterpretRepeat(repeat, list, index, 4);

                            index += repeat.Length();

                            executor.AddCommand(repeat);


                        }
                        break;
                    default: 
                        {
                            throw new NotSupportedException("Command \"" + words[0] + "\" could not be recognized!");
                        } break;
                }

                index++;
            }
        }

        public void InterpretRepeat(RepeatCommand command, List<string> list, int startingIndex, int depth)
        {
            int index = startingIndex + 1;

            while (list[index].Length - depth >= list[index].Trim(' ').Length && index < list.Count)
            {

                string[] words = list[index].Trim(' ').Split(' ');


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

                            InterpretRepeat(repeat, list, index + 1, depth + 4);

                            index += repeat.Length();

                            command.Add(repeat);
                        }
                        break;
                    default:
                        { throw new NotSupportedException("Command \"" + words[0] + "\" could not be recognized!"); }
                        break;
                }

                index++;
            }
        }

    }
}
