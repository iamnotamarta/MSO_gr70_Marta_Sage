using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;

namespace CodingBlocksApp
{
    public class CommandOutput
    {
        private List<string> actions = new List<string>();
        private string endState;

        private string output;

        public void AddMove(int steps)
        {
            actions.Add("Move " + steps);
        }

        public void AddTurn(bool turnLeft)
        {
            string direction;

            if (turnLeft) { direction = "left"; }
            else { direction = "right"; }

            actions.Add("Turn " +  direction);
        }


        public void RegisterEndState(Point point, string direction)
        {
            endState = "End state (" + point.X + ", " + point.Y + ") facing " + direction;
        }

        public void WriteOutput()
        {
            int i = 0;
            while(i < actions.Count - 1)
            {
                output += actions[i] + ", ";
                i++;
            }

            output += actions[i] + ".";

            Console.WriteLine(output);
            Console.WriteLine(endState);
        }

    }
}
