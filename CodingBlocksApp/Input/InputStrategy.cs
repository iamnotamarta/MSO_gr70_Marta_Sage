using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp.Output
{
    public abstract class InputStrategy
    {
        public abstract List<string> ReadInput(string path);
    }
}
