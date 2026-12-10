namespace Tyuiu.KvashninKA.Sprint6.Task2.V11
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxTask_KKA = new GroupBox();
            labelTaskText_KKA = new Label();
            groupBoxInput_KKA = new GroupBox();
            labelStopStep_KKA = new Label();
            labelStartStep_KKA = new Label();
            textBoxStopStep_KKA = new TextBox();
            textBoxStartStep_KKA = new TextBox();
            buttonHelp_KKA = new Button();
            buttonDone_KKA = new Button();
            groupBoxOutput_KKA = new GroupBox();
            dataGridViewFunction_KKA = new DataGridView();
            ColumnX_KKA = new DataGridViewTextBoxColumn();
            ColumnF_KKA = new DataGridViewTextBoxColumn();
            labelResult_KKA = new Label();
            groupBoxTask_KKA.SuspendLayout();
            groupBoxInput_KKA.SuspendLayout();
            groupBoxOutput_KKA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KKA).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_KKA
            // 
            groupBoxTask_KKA.Controls.Add(labelTaskText_KKA);
            groupBoxTask_KKA.Location = new Point(12, 12);
            groupBoxTask_KKA.Name = "groupBoxTask_KKA";
            groupBoxTask_KKA.Size = new Size(544, 315);
            groupBoxTask_KKA.TabIndex = 4;
            groupBoxTask_KKA.TabStop = false;
            groupBoxTask_KKA.Text = "Условие";
            // 
            // labelTaskText_KKA
            // 
            labelTaskText_KKA.Location = new Point(6, 19);
            labelTaskText_KKA.Name = "labelTaskText_KKA";
            labelTaskText_KKA.Size = new Size(522, 293);
            labelTaskText_KKA.TabIndex = 1;
            labelTaskText_KKA.Text = resources.GetString("labelTaskText_KKA.Text");
            // 
            // groupBoxInput_KKA
            // 
            groupBoxInput_KKA.Controls.Add(labelStopStep_KKA);
            groupBoxInput_KKA.Controls.Add(labelStartStep_KKA);
            groupBoxInput_KKA.Controls.Add(textBoxStopStep_KKA);
            groupBoxInput_KKA.Controls.Add(textBoxStartStep_KKA);
            groupBoxInput_KKA.Location = new Point(12, 333);
            groupBoxInput_KKA.Name = "groupBoxInput_KKA";
            groupBoxInput_KKA.Size = new Size(262, 105);
            groupBoxInput_KKA.TabIndex = 9;
            groupBoxInput_KKA.TabStop = false;
            groupBoxInput_KKA.Text = "Ввод данных";
            // 
            // labelStopStep_KKA
            // 
            labelStopStep_KKA.AutoSize = true;
            labelStopStep_KKA.Location = new Point(152, 56);
            labelStopStep_KKA.Name = "labelStopStep_KKA";
            labelStopStep_KKA.Size = new Size(75, 15);
            labelStopStep_KKA.TabIndex = 3;
            labelStopStep_KKA.Text = "Конец шага:";
            // 
            // labelStartStep_KKA
            // 
            labelStartStep_KKA.AutoSize = true;
            labelStartStep_KKA.Location = new Point(13, 58);
            labelStartStep_KKA.Name = "labelStartStep_KKA";
            labelStartStep_KKA.Size = new Size(72, 15);
            labelStartStep_KKA.TabIndex = 2;
            labelStartStep_KKA.Text = "Старт шага:";
            // 
            // textBoxStopStep_KKA
            // 
            textBoxStopStep_KKA.Location = new Point(146, 76);
            textBoxStopStep_KKA.Name = "textBoxStopStep_KKA";
            textBoxStopStep_KKA.Size = new Size(110, 23);
            textBoxStopStep_KKA.TabIndex = 1;
            textBoxStopStep_KKA.Text = "5";
            // 
            // textBoxStartStep_KKA
            // 
            textBoxStartStep_KKA.Location = new Point(6, 76);
            textBoxStartStep_KKA.Name = "textBoxStartStep_KKA";
            textBoxStartStep_KKA.Size = new Size(110, 23);
            textBoxStartStep_KKA.TabIndex = 0;
            textBoxStartStep_KKA.Text = "-5";
            // 
            // buttonHelp_KKA
            // 
            buttonHelp_KKA.Location = new Point(280, 333);
            buttonHelp_KKA.Name = "buttonHelp_KKA";
            buttonHelp_KKA.Size = new Size(138, 105);
            buttonHelp_KKA.TabIndex = 10;
            buttonHelp_KKA.Text = "Справка";
            buttonHelp_KKA.UseVisualStyleBackColor = true;
            buttonHelp_KKA.Click += buttonHelp_KKA_Click;
            // 
            // buttonDone_KKA
            // 
            buttonDone_KKA.Location = new Point(424, 333);
            buttonDone_KKA.Name = "buttonDone_KKA";
            buttonDone_KKA.Size = new Size(132, 105);
            buttonDone_KKA.TabIndex = 11;
            buttonDone_KKA.Text = "Выполнить";
            buttonDone_KKA.UseVisualStyleBackColor = true;
            buttonDone_KKA.Click += buttonDone_KKA_Click;
            // 
            // groupBoxOutput_KKA
            // 
            groupBoxOutput_KKA.Controls.Add(dataGridViewFunction_KKA);
            groupBoxOutput_KKA.Controls.Add(labelResult_KKA);
            groupBoxOutput_KKA.Location = new Point(562, 12);
            groupBoxOutput_KKA.Name = "groupBoxOutput_KKA";
            groupBoxOutput_KKA.Size = new Size(746, 426);
            groupBoxOutput_KKA.TabIndex = 12;
            groupBoxOutput_KKA.TabStop = false;
            groupBoxOutput_KKA.Text = "Вывод данных";
            // 
            // dataGridViewFunction_KKA
            // 
            dataGridViewFunction_KKA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_KKA.Columns.AddRange(new DataGridViewColumn[] { ColumnX_KKA, ColumnF_KKA });
            dataGridViewFunction_KKA.Location = new Point(6, 37);
            dataGridViewFunction_KKA.Name = "dataGridViewFunction_KKA";
            dataGridViewFunction_KKA.Size = new Size(242, 383);
            dataGridViewFunction_KKA.TabIndex = 13;
            // 
            // ColumnX_KKA
            // 
            ColumnX_KKA.HeaderText = "X";
            ColumnX_KKA.Name = "ColumnX_KKA";
            ColumnX_KKA.ReadOnly = true;
            // 
            // ColumnF_KKA
            // 
            ColumnF_KKA.HeaderText = "F(X)";
            ColumnF_KKA.Name = "ColumnF_KKA";
            ColumnF_KKA.ReadOnly = true;
            // 
            // labelResult_KKA
            // 
            labelResult_KKA.AutoSize = true;
            labelResult_KKA.Location = new Point(6, 19);
            labelResult_KKA.Name = "labelResult_KKA";
            labelResult_KKA.Size = new Size(63, 15);
            labelResult_KKA.TabIndex = 0;
            labelResult_KKA.Text = "Результат:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1320, 450);
            Controls.Add(groupBoxOutput_KKA);
            Controls.Add(buttonDone_KKA);
            Controls.Add(buttonHelp_KKA);
            Controls.Add(groupBoxInput_KKA);
            Controls.Add(groupBoxTask_KKA);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 |Таск 2| Вариант 11 | Квашнин. К. А.";
            groupBoxTask_KKA.ResumeLayout(false);
            groupBoxInput_KKA.ResumeLayout(false);
            groupBoxInput_KKA.PerformLayout();
            groupBoxOutput_KKA.ResumeLayout(false);
            groupBoxOutput_KKA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KKA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KKA;
        private Label labelTaskText_KKA;
        private GroupBox groupBoxInput_KKA;
        private Label labelStopStep_KKA;
        private Label labelStartStep_KKA;
        private TextBox textBoxStopStep_KKA;
        private TextBox textBoxStartStep_KKA;
        private Button buttonHelp_KKA;
        private Button buttonDone_KKA;
        private GroupBox groupBoxOutput_KKA;
        private DataGridView dataGridViewFunction_KKA;
        private Label labelResult_KKA;
        private DataGridViewTextBoxColumn ColumnX_KKA;
        private DataGridViewTextBoxColumn ColumnF_KKA;
    }
}
