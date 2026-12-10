namespace Tyuiu.KvashninKA.Sprint6.Task3.V8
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
            groupBoxTask_KKA = new GroupBox();
            labelTaskText_KKA = new Label();
            buttonHelp_KKA = new Button();
            buttonDone_KKA = new Button();
            groupBoxOutput_KKA = new GroupBox();
            textBoxResult_KKA = new TextBox();
            labelResult_KKA = new Label();
            dataGridViewMatrix_KKA = new DataGridView();
            groupBoxTask_KKA.SuspendLayout();
            groupBoxOutput_KKA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_KKA).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_KKA
            // 
            groupBoxTask_KKA.Controls.Add(labelTaskText_KKA);
            groupBoxTask_KKA.Location = new Point(12, 12);
            groupBoxTask_KKA.Name = "groupBoxTask_KKA";
            groupBoxTask_KKA.Size = new Size(292, 426);
            groupBoxTask_KKA.TabIndex = 4;
            groupBoxTask_KKA.TabStop = false;
            groupBoxTask_KKA.Text = "Условие";
            // 
            // labelTaskText_KKA
            // 
            labelTaskText_KKA.Location = new Point(6, 19);
            labelTaskText_KKA.Name = "labelTaskText_KKA";
            labelTaskText_KKA.Size = new Size(280, 404);
            labelTaskText_KKA.TabIndex = 1;
            labelTaskText_KKA.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в четвертой строке на 0. Результат вывести в DataGridView.";
            // 
            // buttonHelp_KKA
            // 
            buttonHelp_KKA.Location = new Point(581, 407);
            buttonHelp_KKA.Name = "buttonHelp_KKA";
            buttonHelp_KKA.Size = new Size(96, 31);
            buttonHelp_KKA.TabIndex = 7;
            buttonHelp_KKA.Text = "Справка";
            buttonHelp_KKA.UseVisualStyleBackColor = true;
            buttonHelp_KKA.Click += this.buttonHelp_KKA_Click;
            // 
            // buttonDone_KKA
            // 
            buttonDone_KKA.Location = new Point(683, 408);
            buttonDone_KKA.Name = "buttonDone_KKA";
            buttonDone_KKA.Size = new Size(105, 28);
            buttonDone_KKA.TabIndex = 8;
            buttonDone_KKA.Text = "Выполнить";
            buttonDone_KKA.UseVisualStyleBackColor = true;
            // 
            // groupBoxOutput_KKA
            // 
            groupBoxOutput_KKA.Controls.Add(textBoxResult_KKA);
            groupBoxOutput_KKA.Controls.Add(labelResult_KKA);
            groupBoxOutput_KKA.Location = new Point(581, 12);
            groupBoxOutput_KKA.Name = "groupBoxOutput_KKA";
            groupBoxOutput_KKA.Size = new Size(207, 389);
            groupBoxOutput_KKA.TabIndex = 9;
            groupBoxOutput_KKA.TabStop = false;
            groupBoxOutput_KKA.Text = "Вывод данных";
            // 
            // textBoxResult_KKA
            // 
            textBoxResult_KKA.Location = new Point(16, 37);
            textBoxResult_KKA.Name = "textBoxResult_KKA";
            textBoxResult_KKA.ReadOnly = true;
            textBoxResult_KKA.Size = new Size(185, 23);
            textBoxResult_KKA.TabIndex = 1;
            // 
            // labelResult_KKA
            // 
            labelResult_KKA.AutoSize = true;
            labelResult_KKA.Location = new Point(16, 19);
            labelResult_KKA.Name = "labelResult_KKA";
            labelResult_KKA.Size = new Size(63, 15);
            labelResult_KKA.TabIndex = 0;
            labelResult_KKA.Text = "Результат:";
            // 
            // dataGridViewMatrix_KKA
            // 
            dataGridViewMatrix_KKA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix_KKA.Location = new Point(310, 12);
            dataGridViewMatrix_KKA.Name = "dataGridViewMatrix_KKA";
            dataGridViewMatrix_KKA.Size = new Size(265, 423);
            dataGridViewMatrix_KKA.TabIndex = 10;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewMatrix_KKA);
            Controls.Add(groupBoxOutput_KKA);
            Controls.Add(buttonDone_KKA);
            Controls.Add(buttonHelp_KKA);
            Controls.Add(groupBoxTask_KKA);
            Name = "FormMain";
            Text = "Спринт 6 |Таск 3| Вариант 8 | Квашнин. К. А.";
            groupBoxTask_KKA.ResumeLayout(false);
            groupBoxOutput_KKA.ResumeLayout(false);
            groupBoxOutput_KKA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_KKA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KKA;
        private Label labelTaskText_KKA;
        private Button buttonHelp_KKA;
        private Button buttonDone_KKA;
        private GroupBox groupBoxOutput_KKA;
        private TextBox textBoxResult_KKA;
        private Label labelResult_KKA;
        private DataGridView dataGridViewMatrix_KKA;
    }
}
