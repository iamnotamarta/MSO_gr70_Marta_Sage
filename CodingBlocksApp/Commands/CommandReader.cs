using CodingBlocksApp;
using CodingBlocksApp.Commands;
using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{

    public class CommandReader
    {
        private List<Command> commands = new List<Command>();

        private Metrics metrics = new Metrics();

        public CommandReader()
        {

        }

        public void AddCommand(Command command)
        {
            commands.Add(command);
        }

        public void GetTemplate()
        {
            ProgramTemplates templates = new ProgramTemplates();
            commands = templates.GetRandomTemplate();
        }

        public void ConvertStrings(List<string> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                string[] words = list[i].Split(' ');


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
                            RepeatCommand repeat = new RepeatCommand(int.Parse(words[1]));

                            InterpretRepeat(repeat, list, i, 4);

                            i += repeat.Length();

                            commands.Add(repeat);


                        }
                        break;
                    default: { } break;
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
                            RepeatCommand repeat = new RepeatCommand(int.Parse(words[1]));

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

        public void ExecuteCommands(World world)
        {
            foreach (Command command in commands)
            {
                command.Execute(world);
            }
        }

        public int[] GetMetrics()
        {
            return new int[] { metrics.GetNumCommands(commands), metrics.GetNumRepeats(commands), metrics.GetMaxNesting(commands) };
        }
    }
}

