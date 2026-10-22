using CodingBlocksApp;
using CodingBlocksApp.Commands;
using CodingBlocksApp.Commands.Command_Functionality;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{

    public class CommandExecutor
    {
        private List<Command> commands = new List<Command>();

        private Metrics metrics = new Metrics();

        
        public void AddCommand(Command command)
        {
            commands.Add(command);
        }

        public void GetTemplate()
        {
            ProgramTemplates templates = new ProgramTemplates();
            commands = templates.GetRandomTemplate();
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

