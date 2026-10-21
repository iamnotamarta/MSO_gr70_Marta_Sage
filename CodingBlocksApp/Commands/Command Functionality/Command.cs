using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{
    public abstract class Command
    {
        public Command()
        {

        }

        public abstract void Execute(World world);
    }

}