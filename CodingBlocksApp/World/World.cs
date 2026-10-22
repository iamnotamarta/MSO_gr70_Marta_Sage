using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;
using System.Drawing;

namespace CodingBlocksApp
{
    public class World
    {
        private Character character;
        private Grid grid;

        private CommandOutput output = new CommandOutput();

        public World(Point startPoint, int gridWidth, int gridHeight)
        {
            character = new Character(startPoint, Facing.east);
            grid = new Grid(gridWidth, gridHeight);
        }

        public Point GetCharacterPosition()
        {
            return character.Position;
        }

        public Facing GetCharacterDirection()
        {
            return character.Orientation;
        }
        
        public void MoveCharacter(int steps)
        {
            character.Move(steps);

            output.AddMove(steps);
        }

        public void TurnCharacter(bool turnLeft)
        {
            character.Turn(turnLeft);

            output.AddTurn(turnLeft);
        }

        public void SaveEndstate()
        {
            string facing = character.Orientation.ToString();

            output.RegisterEndState(character.Position, facing);
            
            output.WriteOutput();
        }
    }
}
