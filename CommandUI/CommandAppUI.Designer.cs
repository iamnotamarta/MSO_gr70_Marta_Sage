using CodingBlocksApp.Output;

namespace CommandUI
{
    partial class CommandAppUI
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            run = new Button();
            metrics = new Button();
            commandsBox = new TextBox();
            outBox = new TextBox();
            programSelectorComboBox = new ComboBox();
            exerciseSelectorComboBox = new ComboBox();
            exportButton = new Button();
            CreateGrid(txtInput.ReadInput("../../../../CodingBlocksApp/Txt files/Grids/Empty.txt"));
            //DrawCharacter(new Point(0, 0), CodingBlocksApp.Facing.south);
            SuspendLayout();
            // 
            // run
            // 
            run.Location = new Point(147, 299);
            run.Name = "run";
            run.Size = new Size(94, 29);
            run.TabIndex = 0;
            run.Text = "Run";
            run.UseVisualStyleBackColor = true;
            run.Click += run_Click;
            // 
            // metrics
            // 
            metrics.Location = new Point(247, 299);
            metrics.Name = "metrics";
            metrics.Size = new Size(94, 29);
            metrics.TabIndex = 1;
            metrics.Text = "Metrics";
            metrics.UseVisualStyleBackColor = true;
            metrics.Click += metrics_Click;
            // 
            // commandsBox
            // 
            commandsBox.Location = new Point(147, 12);
            commandsBox.Multiline = true;
            commandsBox.Name = "commandsBox";
            commandsBox.ScrollBars = ScrollBars.Vertical;
            commandsBox.Size = new Size(194, 281);
            commandsBox.TabIndex = 2;
            // 
            // outBox
            // 
            outBox.Location = new Point(147, 336);
            outBox.Multiline = true;
            outBox.Name = "outBox";
            outBox.ReadOnly = true;
            outBox.ScrollBars = ScrollBars.Vertical;
            outBox.Size = new Size(194, 102);
            outBox.TabIndex = 3;
            outBox.Text = "<Output>";
            outBox.TextChanged += outBox_TextChanged;
            // 
            // programSelectorComboBox
            // 
            programSelectorComboBox.FormattingEnabled = true;
            programSelectorComboBox.Items.AddRange(new object[] { "Basic", "Advanced", "Expert", "Load File" });
            programSelectorComboBox.Location = new Point(11, 12);
            programSelectorComboBox.Name = "programSelectorComboBox";
            programSelectorComboBox.Size = new Size(130, 28);
            programSelectorComboBox.TabIndex = 4;
            programSelectorComboBox.Text = "Select Program";
            programSelectorComboBox.SelectedIndexChanged += programSelectorComboBox_SelectedIndexChanged;
            // 
            // exerciseSelectorComboBox
            // 
            exerciseSelectorComboBox.FormattingEnabled = true;
            exerciseSelectorComboBox.Items.AddRange(new object[] { "Small", "Average", "Large", "Empty", "Select File" });
            exerciseSelectorComboBox.Location = new Point(11, 299);
            exerciseSelectorComboBox.Name = "exerciseSelectorComboBox";
            exerciseSelectorComboBox.Size = new Size(130, 28);
            exerciseSelectorComboBox.TabIndex = 5;
            exerciseSelectorComboBox.Text = "Select Exercise";
            exerciseSelectorComboBox.SelectedIndexChanged += exerciseSelectorComboBox_SelectedIndexChanged;
            // 
            // exportButton
            // 
            exportButton.Location = new Point(11, 46);
            exportButton.Name = "exportButton";
            exportButton.Size = new Size(130, 29);
            exportButton.TabIndex = 6;
            exportButton.Text = "Export Program";
            exportButton.UseVisualStyleBackColor = true;
            exportButton.Click += exportButton_Click;
            // 
            // CommandAppUI
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(exportButton);
            Controls.Add(exerciseSelectorComboBox);
            Controls.Add(programSelectorComboBox);
            Controls.Add(outBox);
            Controls.Add(commandsBox);
            Controls.Add(metrics);
            Controls.Add(run);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "CommandAppUI";
            Text = "Lowkey don't know what to put here so enjoy????";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button run;
        private Button metrics;
        private TextBox commandsBox;
        private TextBox outBox;
        private ComboBox programSelectorComboBox;
        private ComboBox exerciseSelectorComboBox;
        private Panel Grid;
        private Panel Character;
        private Panel NextStep;
        private Button exportButton;
    }
}
