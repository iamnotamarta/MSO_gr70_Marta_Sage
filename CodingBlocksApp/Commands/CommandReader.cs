using System;
using System.Collections.Generic;
using System.Text;

public class CommandReader
{
    private List<Command> commands = new List<Command>();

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

    public void ExecuteCommands(List<Command> commandList)
    {

    }
}

