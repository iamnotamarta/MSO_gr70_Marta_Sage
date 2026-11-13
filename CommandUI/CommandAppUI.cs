using CodingBlocksApp;
using CodingBlocksApp.Output;
using System.DirectoryServices;
using CodingBlocksApp.Commands;
using CodingBlocksApp.Output;
using System.Linq.Expressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CommandUI
{
    public partial class CommandAppUI : Form
    {
        TxtInput txtInput = new TxtInput();
        CommandHandler commandHandler = new CommandHandler();
        Character character = new Character(new Point(0, 0), Facing.east);

        public CommandAppUI()
        {
            InitializeComponent();
        }

        private bool CheckCommandBox()
        {
            if (commandsBox.Text == "")
            {
                MessageBox.Show("No commands", "Error", MessageBoxButtons.OK);
                return false;
            }
            return true;
        }

        private void run_Click(object sender, EventArgs e)
        {
            //CreateGrid();
            if (!CheckCommandBox())
                return;

            commandHandler.SetStrategy(new CommandExecutor());
            TxtInput txtInput = new TxtInput();
            List<string> commandStrings = txtInput.stringToList(commandsBox.Text);
            string output = commandHandler.StartCommands(commandStrings, character);
            ShowOutput(output);
        }

        private void CreateGrid(List<string> stringGrid)
        {
            this.Controls.Remove(Grid); //removes previous grid
            Grid = new Panel();
            //List<string> stringGrid = new List<string>();
            //List<string> stringGrid = ["oo+++", "+oo++", "++o++", "++o++", "++oox"];
            int rows = stringGrid.Count;
            int columns = stringGrid[0].Length;

            int BoxWidth = 40;

            for (int i = 0; i < rows; i++)
            {
                int j = 0;
                foreach (char c in stringGrid[i])
                {
                    Panel Box = new Panel();
                    if (Char.ToUpper(c) == 'O')
                    {
                        Box.BackColor = Color.Gray;
                    }
                    else if (Char.ToUpper(c) == 'X')
                    {
                        Box.BackColor = Color.Green;
                    }
                    else //if (Char.ToUpper(c) == '+')
                    {
                        Box.BackColor = Color.Red;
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

        //example call: DrawLine(new Point(0, 0), new Point(0, 1));
        private void DrawLine(Point begin, Point end)
        {
            int BoxWidth = 40;
            int LineWidth = 4;

            //center of the begin cell
            int beginX = begin.X * BoxWidth + BoxWidth / 2;
            int beginY = begin.Y * BoxWidth + BoxWidth / 2;

            //center of the end cell
            int endX = end.X * BoxWidth + BoxWidth / 2;
            int endY = end.Y * BoxWidth + BoxWidth / 2;

            Panel line = new Panel();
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
                    NextStep.Location = new Point(NextStep.Location.X - (BoxWidth / 5), NextStep.Location.Y);
                    break;
                case Facing.west:
                    NextStep.Location = new Point(NextStep.Location.X + (BoxWidth / 5), NextStep.Location.Y);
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
            TxtInput txtInput = new TxtInput();
            List<string> commandStrings = txtInput.stringToList(commandsBox.Text);
            string output = commandHandler.StartCommands(commandStrings, character);
            ShowOutput(output);
        }

        private void outBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void programSelectorComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {   //not that good according to open/closed
            switch (programSelectorComboBox.SelectedIndex)
            {
                case 0:
                    commandsBox.ReadOnly = true;
                    // code block
                    break;
                case 1:
                    commandsBox.ReadOnly = true;
                    // code block
                    break;
                case 2:
                    commandsBox.ReadOnly = true;
                    // code block
                    break;
                case 3:
                    // code block
                    commandsBox.Text = "";
                    commandsBox.ReadOnly = false;
                    List<string> commandStringList;
                    PickFile(out commandStringList);
                    string display = "";
                    foreach (string commandString in commandStringList)
                    {
                        //display += commandString + "\n";
                        commandsBox.AppendText(commandString);
                        commandsBox.AppendText(Environment.NewLine);
                    }
                    //commandsBox.Text = display;
                    break;
                default:
                    commandsBox.ReadOnly = false;
                    // code block
                    break;
            }
        }


        //https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.openfiledialog?view=windowsdesktop-10.0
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

                    //Read the contents of the file into a stream
                    /*var fileStream = openFileDialog.OpenFile();

                    using (StreamReader reader = new StreamReader(fileStream))
                    {
                        fileContent = reader.ReadToEnd();
                    }*/
                    TxtInput txtInput = new TxtInput();
                    fileContent = txtInput.ReadInput(filePath);
                }
            }

            content = fileContent;
        }

        void SaveFile(List<string> stringList)
        {
            string filePath = string.Empty;

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.InitialDirectory = "c:\\";
                saveFileDialog.Filter = "txt files (*.txt)|*.txt";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.RestoreDirectory = true;
                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.AddExtension = true;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = saveFileDialog.FileName;

                    using (StreamWriter writer = new StreamWriter(filePath))
                    {
                        foreach (string row in stringList)
                        {
                            writer.WriteLine(row);
                        }
                    }

                    MessageBox.Show(
                        "File successfully exported!",
                        "Export successful",
                        MessageBoxButtons.OK
                    );
                }
            }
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
                case 3:
                    stringGrid = txtInput.ReadInput("../../../../CodingBlocksApp/Txt files/Grids/Empty.txt");
                    break;
                case 4:
                    //DONT FORGET TO IMPLEMENT
                    break;
                default:
                    stringGrid = txtInput.ReadInput("../../../../CodingBlocksApp/Txt files/Grids/Empty.txt");
                    break;
            }
            CreateGrid(stringGrid);
        }






        private void ShowOutput(string output)
        {
            outBox.Text = output;
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            string filePath = string.Empty;

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.InitialDirectory = "c:\\";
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
