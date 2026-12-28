using CodingBlocksApp.Commands.Command_Functionality;

namespace CodingBlocksApp
{
    public class CommandParser
    {
        
        public List<Command> ConvertStrings(List<string> list)
        {
            List<Command> commands = new List<Command>();
            int index = 0;

            try
            {
                while (index < list.Count)
                {
                    string[] words = list[index].Split(' ');


                    Command command = ReadCommandType(words, list, index, 0);

                    if (command is BaseRepeat repeat)
                    {
                        index += repeat.Length();
                    }

                    commands.Add(command);

                    index++;
                }
            }
            catch (Exception ex)
            {
                ParsingException(ex);
            }

            return commands;
        }

        public void InterpretRepeat(BaseRepeat command, List<string> list, int startingIndex, int depth)
        {
            int index = startingIndex + 1;

            try
            {

                while (index < list.Count && list[index].Length - depth >= list[index].Trim(' ').Length)
                {
                    string[] words = list[index].Trim(' ').Split(' ');

                    Command cmd = ReadCommandType(words, list, index, depth);

                    if (command is BaseRepeat repeat)
                    {
                        index += repeat.Length();
                    }

                    command.Add(cmd);

                    index++;
                }
            }
            catch (Exception ex)
            {
                ParsingException(ex);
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

        private Command ReadCommandType (string[] input, List<string> code, int index, int depth)
        {
            switch (input[0])
            {
                case "Move":
                    {
                        bool validNumber = int.TryParse(input[1], out int steps);
                        if (!validNumber)
                        {
                            throw new InvalidSyntaxException("\nUse 'Move n' with n representing an integer");
                        }
                        return new MoveCommand(steps);
                    }
                case "Turn":
                    {
                        bool turnLeft;
                        if (input[1] == "left")
                            turnLeft = true;
                        else if (input[1] == "right")
                            turnLeft = false;
                        else
                        {
                            throw new InvalidSyntaxException("\nUse 'Turn left' or 'Turn right'");
                        }

                        return new TurnCommand(turnLeft);
                    }
                case "Repeat":
                    {
                        bool validNumber = int.TryParse(input[1], out int amount);
                        if (!validNumber)
                        {
                            throw new InvalidSyntaxException("\nUse 'Repeat n times' with n representing an integer");
                        }
                        RepeatCommand repeat = new RepeatCommand(amount, []);

                        InterpretRepeat(repeat, code, index, depth + 4);

                        return repeat;
                    }
                case "RepeatUntil":
                    {
                        RepeatUntilCommand repeatUntil = new RepeatUntilCommand(ReadCondition(input[1]), []);

                        InterpretRepeat(repeatUntil, code, index, depth + 4);

                        return repeatUntil;
                    }
                default:
                    {
                        throw new InvalidSyntaxException($"Command {input[0]} could not be recognised!");
                    }
            }

        }

        private void ParsingException(Exception e)
        {
            if (e is IndexOutOfRangeException)
            {
                try
                {
                    string msg = $"Please add arguments to commands";
                    throw new InvalidSyntaxException(msg);
                }
                catch (InvalidSyntaxException) { }
            }
            else if (e is OverflowException)
            {
                try
                {
                    string msg = $"make sure numbers don't exceed the integer maximum, the maximum is {Int32.MaxValue}";
                    throw new InvalidSyntaxException(msg);
                }
                catch (InvalidSyntaxException) { }
            }
        }
    }
}
