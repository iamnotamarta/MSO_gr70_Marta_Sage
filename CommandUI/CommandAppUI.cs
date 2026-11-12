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

        private void run_Click(object sender, EventArgs e)
        {

        }
        private void metrics_Click(object sender, EventArgs e)
        {

        }

        private void outBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void programSelectorComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (programSelectorComboBox.SelectedIndex)
            {
                case 0:
                    // code block
                    break;
                case 1:
                    // code block
                    break;
                case 2:
                    // code block
                    break;
                case 3:
                    // code block
                    string commandStringList;
                    pickfile(out commandStringList);
                    commandsBox.Text = commandStringList;
                    break;
                default:
                    // code block
                    break;
            }
        }


        //https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.openfiledialog?view=windowsdesktop-10.0
        void pickfile(out string content)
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

            //MessageBox.Show(fileContent, "File Content at path: " + filePath, MessageBoxButtons.OK);
            content = fileContent;
        }


    }
}
