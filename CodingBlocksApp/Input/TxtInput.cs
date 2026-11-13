using System;
using System.Collections.Generic;
using System.Text;

namespace CodingBlocksApp.Output
{
    public class TxtInput : InputStrategy
    {
        public override List<string> ReadInput(string path)
        {
            List<string> text = new List<string>();

            StreamReader reader = new StreamReader(path);

            string line;

            while ((line = reader.ReadLine()) != null)
            {
                text.Add(line);
            }

            reader.Close();

            return text;
        }
    }
}
