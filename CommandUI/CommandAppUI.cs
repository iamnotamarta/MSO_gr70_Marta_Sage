using CodingBlocksApp.Output;
using System.DirectoryServices;
using System.Linq.Expressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CommandUI
{
    public partial class CommandAppUI : Form
    {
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
        }

        private Panel Grid;// = new Panel();
        void CreateGrid(List<string> stringGrid)
        {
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
        void DrawLine(Point begin, Point end)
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



        private void metrics_Click(object sender, EventArgs e)
        {
            if (!CheckCommandBox())
                return;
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
                    commandsBox.ReadOnly = false;
                    string commandStringList;
                    PickFile(out commandStringList);
                    commandsBox.Text = commandStringList;
                    break;
                default:
                    commandsBox.ReadOnly = false;
                    // code block
                    break;
            }
        }


        //https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.openfiledialog?view=windowsdesktop-10.0
        void PickFile(out string content)
        {
            var fileContent = string.Empty;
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
                    var fileStream = openFileDialog.OpenFile();

                    using (StreamReader reader = new StreamReader(fileStream))
                    {
                        fileContent = reader.ReadToEnd();
                    }
                }
            }

            content = fileContent;
        }

        private void exerciseSelectorComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            TxtInput txtInput = new TxtInput();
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
                default:
                    break;
            }
            this.Controls.Remove(Grid);
            CreateGrid(stringGrid);
        }





    }
}
