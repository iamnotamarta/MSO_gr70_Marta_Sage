using CodingBlocksApp;

using CodingBlocksApp.Commands;
using CodingBlocksApp.Input;

namespace CommandUI
{
    public partial class CommandAppUI : Form
    {
        TxtInput txtInput = new TxtInput();
        CommandHandler commandHandler = new CommandHandler();
        Character character = new Character(new Point(0, 0), Facing.east);
        IProgramTemplates templates;
        
        public CommandAppUI()
        {
            InitializeComponent();
        }

        // if there are any commands to execute or not
        private bool CheckCommandBox()
        {
            if (commandsBox.Text == "")
            {
                MessageBox.Show("Command box is empty", "No commands", MessageBoxButtons.OK);
                return false;
            }
            return true;
        }

        /// <summary>
        /// On run we do a couple things,
        /// Execute the commands, if there are any
        /// Show the textual output on the ui
        /// Update the character on the ui
        /// Draw lines representing the path the character walked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void run_Click(object sender, EventArgs e)
        {
            if (!CheckCommandBox())
                return;

            foreach (Panel line in ExistingLines)
            {
                Grid.Controls.Remove(line);
            }
            ExistingLines = new HashSet<Panel>();
            character = new Character(new Point(0, 0), Facing.east, character.Grid);
            commandHandler.SetStrategy(new CommandExecutor());
            List<string> commandStrings = txtInput.stringToList(commandsBox.Text);
            string output = commandHandler.StartCommands(commandStrings, character);
            ShowOutput(output);
            DrawCharacter(character.Position, character.Orientation);

            int pair = 0;
            while(pair < character.Visited.Count / 2)
            {
                Point a = character.Visited[2 * pair];
                Point b = character.Visited[(2 * pair) + 1];

                DrawLine(a, b, out Panel NewLine);
                ExistingLines.Add(NewLine);

                pair++;
            }
            if (character.Position == character.Grid.Finish)
                MessageBox.Show($"YOU REACHED THE FINISH", "You're my little pogchamp");
        }

        /// <summary>
        /// Creates a grid in the UI from a list of strings
        /// </summary>
        /// <param name="stringGrid"></param> A list of strings that represent the grid. Every element in the list represents a row, every element in a string the collumn
        private void CreateGrid(List<string> stringGrid)
        {
            if (stringGrid.Count() == 0)
                return;

            Panel PrevGrid = Grid;
            this.Controls.Remove(Grid); //removes previous grid
            Grid = new Panel();

            int rows = stringGrid.Count;
            int columns = stringGrid[0].Length;

            character.Grid = new Grid(columns, rows);

            int BoxWidth = 40;

            for (int i = 0; i < rows; i++)
            {
                int j = 0;
                //foreach (char c in stringGrid[i])
                while(j < columns)
                {
                    Panel Box = new Panel();
                    char c = ' ';
                    try
                    { 
                         c = stringGrid[i][j]; 
                    }
                    catch (IndexOutOfRangeException)
                    {
                        Box.BackColor = Color.Red; 
                    }
                    if (Char.ToUpper(c) == 'O')
                    {
                        if ((i + j) % 2 == 0)
                            Box.BackColor = Color.Gray;
                        else
                            Box.BackColor = Color.LightGray;
                        character.Grid.SetSafeWalkingSpot(j, i);
                    }
                    else if (Char.ToUpper(c) == 'X')
                    {
                        Box.BackColor = Color.Green;
                        character.Grid.SetSafeWalkingSpot(j, i);
                        character.Grid.SetFinish(new Point(j, i));
                    }
                    else if (Char.ToUpper(c) == '+')
                    {
                        Box.BackColor = Color.Red;
                    }
                    else
                    {
                        try
                        {
                            throw new InvalidSyntaxException($"Character {c} is not a valid character. Please ensure your file only contains:\n'+' for bad\n'X' for finish\n'O' for safe");
                        }
                        catch(InvalidSyntaxException) 
                        {
                            Grid = PrevGrid;
                            this.Controls.Add(Grid);
                            return;
                        }
                    }
                    Box.Size = new Size(BoxWidth, BoxWidth);
                    Box.Location = new Point(j * BoxWidth, i * BoxWidth);
                    Grid.Controls.Add(Box);
                    j++;
                }
            }

            Grid.Location = new Point(350, 15);
            Grid.Size = new Size(columns * BoxWidth, rows * BoxWidth);
            this.Controls.Add(Grid);
        }

        /// <summary>
        /// Creates a line, of the Panel type, for the UI between two points.
        /// Example call: DrawLine(new Point(0, 0), new Point(0, 1), out Panel NewLine); ExistingLines.Add(NewLine);
        /// TODO: Make the function return type Panel instead of void
        /// </summary>
        /// <param name="begin"></param> The start point of the line
        /// <param name="end"></param> The end point of the  line
        /// <param name="line"></param> The line with the Panel type
        private void DrawLine(Point begin, Point end, out Panel line)
        {
            int BoxWidth = 40;
            int LineWidth = 4;

            //center of the begin cell
            int beginX = begin.X * BoxWidth + BoxWidth / 2;
            int beginY = begin.Y * BoxWidth + BoxWidth / 2;

            //center of the end cell
            int endX = end.X * BoxWidth + BoxWidth / 2;
            int endY = end.Y * BoxWidth + BoxWidth / 2;

            /*Panel*/ line = new Panel();
            line.BackColor = Color.Black;

            if (beginX == endX) //vertical
            {
                line.Size = new Size(LineWidth, Math.Abs(endY - beginY));
                line.Location = new Point(beginX - LineWidth / 2, Math.Min(beginY, endY));
            }
            else if (beginY == endY) //horizontal
            {
                line.Size = new Size(Math.Abs(endX - beginX), LineWidth);
                line.Location = new Point(Math.Min(beginX, endX), beginY - LineWidth / 2);
            }

            Grid.Controls.Add(line);
            line.BringToFront();
        }

        /// <summary>
        /// Draws a character on the UI
        /// </summary>
        /// <param name="gridPosition"></param> The position where the character should be drawn
        /// <param name="dir"></param> The direction said character should be facing
        void DrawCharacter(Point gridPosition, Facing dir)
        {
            this.Controls.Remove(Character);
            Character = new Panel();

            int BoxWidth = 40;
            int CharSize = 20;

            Character.BackColor = Color.Yellow;
            Character.Size = new Size(CharSize, CharSize);

            int x = Grid.Location.X + gridPosition.X * BoxWidth + BoxWidth / 2;
            int y = Grid.Location.Y + gridPosition.Y * BoxWidth + BoxWidth / 2;

            Character.Location = new Point(x - CharSize / 2, y - CharSize / 2);

            this.Controls.Add(Character);
            Character.BringToFront();


            this.Controls.Remove(NextStep);
            NextStep = new Panel();
            NextStep.BackColor = Color.Orange;
            int StepSize = CharSize / 2;
            NextStep.Size = new Size(StepSize, StepSize);

            NextStep.Location = new Point(x - StepSize / 2, y - StepSize / 2);

            switch (dir)
            {
                case Facing.north:
                    NextStep.Location = new Point(NextStep.Location.X, NextStep.Location.Y - (BoxWidth / 5));
                    break;
                case Facing.south:
                    NextStep.Location = new Point(NextStep.Location.X, NextStep.Location.Y + (BoxWidth / 5));
                    break;
                case Facing.east:
                    NextStep.Location = new Point(NextStep.Location.X + (BoxWidth / 5), NextStep.Location.Y);
                    break;
                case Facing.west:
                    NextStep.Location = new Point(NextStep.Location.X - (BoxWidth / 5), NextStep.Location.Y);
                    break;
                default:
                    break;
            }

            this.Controls.Add(NextStep);
            NextStep.BringToFront();
        }


        private void metrics_Click(object sender, EventArgs e)
        {
            if (!CheckCommandBox())
                return;

            commandHandler.SetStrategy(new Metrics());
            List<string> commandStrings = txtInput.stringToList(commandsBox.Text);
            string output = commandHandler.StartCommands(commandStrings, character);
            ShowOutput(output);
        }

        private void outBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void programSelectorComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {   //not that good according to open/closed
            List<string> commandStringList = [];

            bool loadTemplate = false;

            switch (programSelectorComboBox.SelectedIndex)
            {
                case 0:
                    // code block
                    commandsBox.Text = "";
                    commandsBox.ReadOnly = false;
                    templates = new BeginnerTemplates();
                    loadTemplate = true;
                    break;
                case 1:
                    commandsBox.Text = "";
                    commandsBox.ReadOnly = false;
                    templates = new AdvancedTemplates();
                    loadTemplate = true;
                    break;
                case 2:
                    commandsBox.Text = "";
                    commandsBox.ReadOnly = false;
                    templates = new ExpertTemplates();
                    loadTemplate = true;
                    break;
                case 3:
                    // code block
                    commandsBox.Text = "";
                    commandsBox.ReadOnly = false;
                    PickFile(out commandStringList);
                    break;
                default:
                    commandsBox.ReadOnly = false;
                    // code block
                    break;
            }

            if (loadTemplate)
            {
                commandStringList = templates.GetRandomTemplate();
            }

            foreach (string commandString in commandStringList)
            {
                commandsBox.AppendText(commandString);
                commandsBox.AppendText(Environment.NewLine);
            }
        }


        /// <summary>
        /// Opens a file explorer diaglogue prompting the user to pick a .txt file.
        /// Returns the contents of this .txt file as a list of strings, each string in the list is a line from the .txt file
        /// Implementation partially from: https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.openfiledialog?view=windowsdesktop-10.0
        /// </summary>
        /// <param name="content"></param>
        private void PickFile(out List<string> content)
        {
            var fileContent = new List<string>();
            var filePath = string.Empty;

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "txt files (*.txt)|*.txt";
                openFileDialog.FilterIndex = 2;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    //Get the path of specified file
                    filePath = openFileDialog.FileName;

                    //Read contents of the file
                    fileContent = txtInput.ReadInput(filePath);
                }
            }

            content = fileContent;
        }

        private void exerciseSelectorComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<string> stringGrid = new List<string>();
            switch (exerciseSelectorComboBox.SelectedIndex)
            {
                case 0: //small
                    stringGrid = txtInput.ReadInput("../../../../CodingBlocksApp/Txt files/Grids/Small.txt");
                    break;
                case 1: //average
                    stringGrid = txtInput.ReadInput("../../../../CodingBlocksApp/Txt files/Grids/Average.txt");
                    break;
                case 2: //big
                    stringGrid = txtInput.ReadInput("../../../../CodingBlocksApp/Txt files/Grids/Big.txt");
                    break;
                case 3: //empty
                    stringGrid = txtInput.ReadInput("../../../../CodingBlocksApp/Txt files/Grids/Empty.txt");
                    break;
                case 4: //select file
                    PickFile(out stringGrid);
                    break;
                default:
                    stringGrid = txtInput.ReadInput("../../../../CodingBlocksApp/Txt files/Grids/Empty.txt");
                    break;
            }
            CreateGrid(stringGrid);
        }





        /// <summary>
        /// Writes 'output' into the output text box in the UI
        /// </summary>
        /// <param name="output"></param> Text to display
        private void ShowOutput(string output)
        {
            outBox.Text = output;
        }

        /// <summary>
        /// Open a file explorer dialogue prompting the user to select a location where to save the contents of the command box in the UI as .txt
        /// Implementation partially from: https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.savefiledialog?view=windowsdesktop-11.0
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void exportButton_Click(object sender, EventArgs e)
        {
            string filePath = string.Empty;

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "txt files (*.txt)|*.txt";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.RestoreDirectory = true;
                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.AddExtension = true;
                saveFileDialog.FileName = "MyProgram";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = saveFileDialog.FileName;

                    using (StreamWriter writer = new StreamWriter(filePath))
                    {
                        writer.Write(commandsBox.Text);
                    }
                }
            }
        }


    }
}
