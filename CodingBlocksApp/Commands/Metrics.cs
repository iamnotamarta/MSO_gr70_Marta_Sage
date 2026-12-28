using CodingBlocksApp.Commands.Command_Functionality;

namespace CodingBlocksApp.Commands
{
    public class Metrics : ICommandHandlerStrategy
    {
        
        public string UseCommands(List<Command> commands, Character character)
        {
            int lines = GetNumCommands(commands);
            int repeats = GetNumRepeats(commands);
            int nesting = GetMaxNesting(commands);

            string output = 
                $"Num of commands: {lines}" + Environment.NewLine +
                $"Num of repeats: {repeats}" + Environment.NewLine +
                $"Max nesting: {nesting}";

            return output;
        }

        /// <summary>
        /// Returns the total number of commands in a list of commands
        /// </summary>
        /// <param name="commands"></param>
        /// <returns></returns>        
        public int GetNumCommands(List<Command> commands)
        {
            int num = 0;

            foreach (Command command in commands)
            {
                if (command is BaseRepeat repeat)
                {
                    num += 1 + repeat.Length();
                }
                else
                {
                    num++;
                }
            }

            return num;
        }

        /// <summary>
        /// Gets the number of repeats in a list of commands
        /// </summary>
        /// <param name="commands"></param>
        /// <returns></returns>
        public int GetNumRepeats(List<Command> commands)
        {
            int num = 0;

            foreach (Command command in commands)
            {
                if (command is BaseRepeat repeat)
                {
                    num += 1 + repeat.RepeatsInList();
                }
            }

            return num;
        }

        /// <summary>
        /// Returns the highest amount of nesting
        /// </summary>
        /// <param name="commands"></param>
        /// <returns></returns>
        public int GetMaxNesting(List<Command> commands)
        {
            int num = 0;
            int max = 0;

            foreach (Command command in commands)
            {
                num = 0;

                if (command is BaseRepeat repeat)
                {
                    num += 1 + repeat.Nesting();

                    if (num > max)
                    {
                        max = num;
                    }
                }
            }

            return max;
        }
    }
}
