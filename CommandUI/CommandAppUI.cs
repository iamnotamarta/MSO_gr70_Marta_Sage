using CodingBlocksApp;
using CodingBlocksApp.Commands;
using CodingBlocksApp.Output;
using System.Linq.Expressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CommandUI
{
    public partial class CommandAppUI : Form
    {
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
            if (!CheckCommandBox())
                return;

            commandHandler.SetStrategy(new CommandExecutor());
            TxtInput txtInput = new TxtInput();
            List<string> commandStrings = txtInput.stringToList(commandsBox.Text);
            string output = commandHandler.StartCommands(commandStrings, character);
            ShowOutput(output);
        }

        void CreateGrid()
        {
            Panel Grid = new Panel();
            List<string> stringGrid = new List<string>();
            int rows = stringGrid.Count;

            int collums = 0;
            foreach (char c in stringGrid[0])
            {
                collums++;
            }
            this.Controls.Add(Grid);
            Grid.Size = new Size(collums, rows);

            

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
        void PickFile(out List<string> content)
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



        private void ShowOutput(string output)
        {
            outBox.Text = output;
        }


    }
}
