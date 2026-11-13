using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp.Input
{
    public abstract class InputStrategy
    {
        public abstract List<string> ReadInput(string path);
    }
}
