using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{
    public class CommandParser
    {
        
        public List<Command> ConvertStrings(List<string> list)
        {
            List<Command> commands = new List<Command>();
            int index = 0;

            while (index < list.Count)
            {
                string[] words = list[index].Split(' ');


                switch (words[0])
                {
                    case "Move": { commands.Add(new MoveCommand(int.Parse(words[1]))); } break;
                    case "Turn":
                        {
                            if (words[1] == "left")
                            {
                                commands.Add(new TurnCommand(true));
                            }
                            else
                            {
                                commands.Add(new TurnCommand(false));
                            }
                        }
                        break;
                    case "Repeat":
                        {
                            RepeatCommand repeat = new RepeatCommand(int.Parse(words[1]), []);

                            InterpretRepeat(repeat, list, index, 4);

                            index += repeat.Length();

                            commands.Add(repeat);
                        }
                        break;
                    case "RepeatUntil":
                        {   
                            RepeatUntilCommand repeatUntil = new RepeatUntilCommand(ReadCondition(words[1]), []);

                            InterpretRepeat(repeatUntil, list, index, 4);

                            index += repeatUntil.Length();

                            commands.Add(repeatUntil);
                        }
                        break;
                    default: 
                        {
                            //instead of crashing the program like so: throw new NotSupportedException("Command \"" + words[0] + "\" could not be recognized!"); we will just show a message like this:
                            MessageBox.Show("Command \"" + words[0] + "\" could not be recognized!", "Command not recognised");
                        } 
                        break;
                }

                index++;
            }

            return commands;
        }

        public void InterpretRepeat(BaseRepeat command, List<string> list, int startingIndex, int depth)
        {
            int index = startingIndex + 1;

            while (index < list.Count && list[index].Length - depth >= list[index].Trim(' ').Length)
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

                            InterpretRepeat(repeat, list, index, depth + 4);

                            index += repeat.Length();

                            command.Add(repeat);
                        }
                        break;
                    case "RepeatUntil":
                        {
                            RepeatUntilCommand repeatUntil = new RepeatUntilCommand(ReadCondition(words[1]), []);

                            InterpretRepeat(repeatUntil, list, index, depth + 4);

                            index += repeatUntil.Length();

                            command.Add(repeatUntil);
                        }
                        break;
                    default:
                        {
                            //instead of crashing the program like so: throw new NotSupportedException("Command \"" + words[0] + "\" could not be recognized!"); we will just show a message like this:
                            MessageBox.Show("Command \"" + words[0] + "\" could not be recognized!", "Command not recognised");
                        }
                        break;
                }

                index++;
            }
        }

        private ConditionType ReadCondition (string s)
        {
            switch (s)
            {
                case "GridEdge": return ConditionType.GridEdge; break;
                case "WallAhead": return ConditionType.WallAhead; break;
                default:
                    {
                        MessageBox.Show("Condition \"" + s + "\" could not be recognized!", "Command not recognised");
                        return ConditionType.GridEdge;
                    } break;
            }
        }

    }
}
