namespace Tyuiu.KvashninKA.Sprint6.Task7.V10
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxTask_KKA = new GroupBox();
            labelTaskText_KKA = new Label();
            groupBoxIn_KKA = new GroupBox();
            dataGridViewIn_KKA = new DataGridView();
            groupBoxOut_KKA = new GroupBox();
            dataGridViewOut_KKA = new DataGridView();
            buttonDone_KKA = new Button();
            buttonSaveFile_KKA = new Button();
            buttonHelp_KKA = new Button();
            buttonOpenFile_KKA = new Button();
            openFileDialogTask_KKA = new OpenFileDialog();
            toolTipInfo_KKA = new ToolTip(components);
            saveFileDialogMatrix_KKA = new SaveFileDialog();
            groupBoxTask_KKA.SuspendLayout();
            groupBoxIn_KKA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_KKA).BeginInit();
            groupBoxOut_KKA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_KKA).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_KKA
            // 
            groupBoxTask_KKA.Controls.Add(labelTaskText_KKA);
            groupBoxTask_KKA.Location = new Point(12, 80);
            groupBoxTask_KKA.Name = "groupBoxTask_KKA";
            groupBoxTask_KKA.Size = new Size(1559, 82);
            groupBoxTask_KKA.TabIndex = 6;
            groupBoxTask_KKA.TabStop = false;
            groupBoxTask_KKA.Text = "Условие";
            // 
            // labelTaskText_KKA
            // 
            labelTaskText_KKA.Location = new Point(6, 19);
            labelTaskText_KKA.Name = "labelTaskText_KKA";
            labelTaskText_KKA.Size = new Size(1553, 51);
            labelTaskText_KKA.TabIndex = 1;
            labelTaskText_KKA.Text = resources.GetString("labelTaskText_KKA.Text");
            // 
            // groupBoxIn_KKA
            // 
            groupBoxIn_KKA.Controls.Add(dataGridViewIn_KKA);
            groupBoxIn_KKA.Location = new Point(12, 168);
            groupBoxIn_KKA.Name = "groupBoxIn_KKA";
            groupBoxIn_KKA.Size = new Size(777, 532);
            groupBoxIn_KKA.TabIndex = 10;
            groupBoxIn_KKA.TabStop = false;
            groupBoxIn_KKA.Text = "Ввод";
            // 
            // dataGridViewIn_KKA
            // 
            dataGridViewIn_KKA.AllowUserToAddRows = false;
            dataGridViewIn_KKA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_KKA.Location = new Point(6, 22);
            dataGridViewIn_KKA.Name = "dataGridViewIn_KKA";
            dataGridViewIn_KKA.ReadOnly = true;
            dataGridViewIn_KKA.Size = new Size(765, 499);
            dataGridViewIn_KKA.TabIndex = 11;
            // 
            // groupBoxOut_KKA
            // 
            groupBoxOut_KKA.Controls.Add(dataGridViewOut_KKA);
            groupBoxOut_KKA.Location = new Point(795, 168);
            groupBoxOut_KKA.Name = "groupBoxOut_KKA";
            groupBoxOut_KKA.Size = new Size(776, 532);
            groupBoxOut_KKA.TabIndex = 11;
            groupBoxOut_KKA.TabStop = false;
            groupBoxOut_KKA.Text = "Вывод";
            // 
            // dataGridViewOut_KKA
            // 
            dataGridViewOut_KKA.AllowUserToAddRows = false;
            dataGridViewOut_KKA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_KKA.Location = new Point(0, 22);
            dataGridViewOut_KKA.Name = "dataGridViewOut_KKA";
            dataGridViewOut_KKA.ReadOnly = true;
            dataGridViewOut_KKA.Size = new Size(770, 499);
            dataGridViewOut_KKA.TabIndex = 11;
            // 
            // buttonDone_KKA
            // 
            buttonDone_KKA.Enabled = false;
            buttonDone_KKA.Location = new Point(128, 6);
            buttonDone_KKA.Name = "buttonDone_KKA";
            buttonDone_KKA.Size = new Size(104, 68);
            buttonDone_KKA.TabIndex = 14;
            buttonDone_KKA.Text = "Выполнить";
            buttonDone_KKA.UseVisualStyleBackColor = true;
            buttonDone_KKA.Click += buttonDone_KKA_Click;
            // 
            // buttonSaveFile_KKA
            // 
            buttonSaveFile_KKA.Enabled = false;
            buttonSaveFile_KKA.Location = new Point(238, 6);
            buttonSaveFile_KKA.Name = "buttonSaveFile_KKA";
            buttonSaveFile_KKA.Size = new Size(104, 68);
            buttonSaveFile_KKA.TabIndex = 15;
            buttonSaveFile_KKA.Text = "Сохранить";
            buttonSaveFile_KKA.UseVisualStyleBackColor = true;
            buttonSaveFile_KKA.Click += buttonSaveFile_KKA_Click;
            // 
            // buttonHelp_KKA
            // 
            buttonHelp_KKA.Location = new Point(1467, 6);
            buttonHelp_KKA.Name = "buttonHelp_KKA";
            buttonHelp_KKA.Size = new Size(104, 68);
            buttonHelp_KKA.TabIndex = 16;
            buttonHelp_KKA.Text = "Справка";
            buttonHelp_KKA.UseVisualStyleBackColor = true;
            buttonHelp_KKA.Click += buttonHelp_KKA_Click;
            // 
            // buttonOpenFile_KKA
            // 
            buttonOpenFile_KKA.Location = new Point(18, 6);
            buttonOpenFile_KKA.Name = "buttonOpenFile_KKA";
            buttonOpenFile_KKA.Size = new Size(104, 68);
            buttonOpenFile_KKA.TabIndex = 17;
            buttonOpenFile_KKA.Text = "Открыть";
            buttonOpenFile_KKA.UseVisualStyleBackColor = true;
            buttonOpenFile_KKA.Click += buttonOpenFile_KKA_Click;
            // 
            // openFileDialogTask_KKA
            // 
            openFileDialogTask_KKA.FileName = "openFileDialog1";
            // 
            // toolTipInfo_KKA
            // 
            toolTipInfo_KKA.IsBalloon = true;
            toolTipInfo_KKA.ToolTipIcon = ToolTipIcon.Info;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1583, 705);
            Controls.Add(buttonOpenFile_KKA);
            Controls.Add(buttonHelp_KKA);
            Controls.Add(buttonSaveFile_KKA);
            Controls.Add(buttonDone_KKA);
            Controls.Add(groupBoxOut_KKA);
            Controls.Add(groupBoxIn_KKA);
            Controls.Add(groupBoxTask_KKA);
            Name = "FormMain";
            Text = "Спринт 6 |Таск 7| Вариант 10 | Квашнин. К. А.";
            groupBoxTask_KKA.ResumeLayout(false);
            groupBoxIn_KKA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_KKA).EndInit();
            groupBoxOut_KKA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_KKA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KKA;
        private Label labelTaskText_KKA;
        private GroupBox groupBoxIn_KKA;
        private GroupBox groupBoxOut_KKA;
        private DataGridView dataGridViewIn_KKA;
        private DataGridView dataGridViewOut_KKA;
        private Button buttonDone_KKA;
        private Button buttonSaveFile_KKA;
        private Button buttonHelp_KKA;
        private Button buttonOpenFile_KKA;
        private OpenFileDialog openFileDialogTask_KKA;
        private ToolTip toolTipInfo_KKA;
        private SaveFileDialog saveFileDialogMatrix_KKA;
    }
}
