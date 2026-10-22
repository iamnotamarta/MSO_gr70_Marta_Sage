using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp
{
    public interface Command
    {
        public void Execute(World world);
    }

}