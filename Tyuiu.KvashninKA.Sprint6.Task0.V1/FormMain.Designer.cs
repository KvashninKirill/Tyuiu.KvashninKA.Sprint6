namespace Tyuiu.KvashninKA.Sprint6.Task0.V1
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
            buttonDone_KKA = new Button();
            buttonHelp_KKA = new Button();
            groupBoxTask_KKA = new GroupBox();
            labelTaskText_KKA = new Label();
            pictureBoxFormula_KKA = new PictureBox();
            groupBoxInput_KKA = new GroupBox();
            textBoxVarX_KKA = new TextBox();
            labelVarX_KKA = new Label();
            groupBoxOutput_KKA = new GroupBox();
            textBoxResult_KKA = new TextBox();
            labelResult_KKA = new Label();
            groupBoxTask_KKA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KKA).BeginInit();
            groupBoxInput_KKA.SuspendLayout();
            groupBoxOutput_KKA.SuspendLayout();
            SuspendLayout();
            // 
            // buttonDone_KKA
            // 
            buttonDone_KKA.Location = new Point(676, 394);
            buttonDone_KKA.Name = "buttonDone_KKA";
            buttonDone_KKA.Size = new Size(112, 44);
            buttonDone_KKA.TabIndex = 0;
            buttonDone_KKA.Text = "Выполнить";
            buttonDone_KKA.UseVisualStyleBackColor = true;
            buttonDone_KKA.Click += buttonDone_KKA_Click;
            // 
            // buttonHelp_KKA
            // 
            buttonHelp_KKA.Location = new Point(614, 394);
            buttonHelp_KKA.Name = "buttonHelp_KKA";
            buttonHelp_KKA.Size = new Size(46, 44);
            buttonHelp_KKA.TabIndex = 1;
            buttonHelp_KKA.Text = "?";
            buttonHelp_KKA.UseVisualStyleBackColor = true;
            buttonHelp_KKA.Click += buttonHelp_KKA_Click;
            // 
            // groupBoxTask_KKA
            // 
            groupBoxTask_KKA.Controls.Add(labelTaskText_KKA);
            groupBoxTask_KKA.Controls.Add(pictureBoxFormula_KKA);
            groupBoxTask_KKA.Location = new Point(12, 12);
            groupBoxTask_KKA.Name = "groupBoxTask_KKA";
            groupBoxTask_KKA.Size = new Size(776, 209);
            groupBoxTask_KKA.TabIndex = 2;
            groupBoxTask_KKA.TabStop = false;
            groupBoxTask_KKA.Text = "Условие";
            // 
            // labelTaskText_KKA
            // 
            labelTaskText_KKA.AutoSize = true;
            labelTaskText_KKA.Location = new Point(13, 19);
            labelTaskText_KKA.Name = "labelTaskText_KKA";
            labelTaskText_KKA.Size = new Size(522, 15);
            labelTaskText_KKA.TabIndex = 1;
            labelTaskText_KKA.Text = "Дано выражение вычислить его значение при x = 3. Округлить до трёх знаков после запятой.";
            // 
            // pictureBoxFormula_KKA
            // 
            pictureBoxFormula_KKA.Image = (Image)resources.GetObject("pictureBoxFormula_KKA.Image");
            pictureBoxFormula_KKA.Location = new Point(664, 22);
            pictureBoxFormula_KKA.Name = "pictureBoxFormula_KKA";
            pictureBoxFormula_KKA.Size = new Size(100, 75);
            pictureBoxFormula_KKA.TabIndex = 0;
            pictureBoxFormula_KKA.TabStop = false;
            // 
            // groupBoxInput_KKA
            // 
            groupBoxInput_KKA.Controls.Add(textBoxVarX_KKA);
            groupBoxInput_KKA.Controls.Add(labelVarX_KKA);
            groupBoxInput_KKA.Location = new Point(12, 239);
            groupBoxInput_KKA.Name = "groupBoxInput_KKA";
            groupBoxInput_KKA.Size = new Size(580, 199);
            groupBoxInput_KKA.TabIndex = 0;
            groupBoxInput_KKA.TabStop = false;
            groupBoxInput_KKA.Text = "Ввод данных";
            // 
            // textBoxVarX_KKA
            // 
            textBoxVarX_KKA.Location = new Point(13, 101);
            textBoxVarX_KKA.Name = "textBoxVarX_KKA";
            textBoxVarX_KKA.Size = new Size(100, 23);
            textBoxVarX_KKA.TabIndex = 1;
            textBoxVarX_KKA.Text = "3";
            textBoxVarX_KKA.KeyPress += this.textBoxVarX_KKA_KeyPress;
            // 
            // labelVarX_KKA
            // 
            labelVarX_KKA.AutoSize = true;
            labelVarX_KKA.Location = new Point(13, 83);
            labelVarX_KKA.Name = "labelVarX_KKA";
            labelVarX_KKA.Size = new Size(89, 15);
            labelVarX_KKA.TabIndex = 0;
            labelVarX_KKA.Text = "Переменная X:";
            // 
            // groupBoxOutput_KKA
            // 
            groupBoxOutput_KKA.Controls.Add(textBoxResult_KKA);
            groupBoxOutput_KKA.Controls.Add(labelResult_KKA);
            groupBoxOutput_KKA.Location = new Point(598, 239);
            groupBoxOutput_KKA.Name = "groupBoxOutput_KKA";
            groupBoxOutput_KKA.Size = new Size(190, 149);
            groupBoxOutput_KKA.TabIndex = 3;
            groupBoxOutput_KKA.TabStop = false;
            groupBoxOutput_KKA.Text = "Вывод данных";
            // 
            // textBoxResult_KKA
            // 
            textBoxResult_KKA.Location = new Point(16, 101);
            textBoxResult_KKA.Name = "textBoxResult_KKA";
            textBoxResult_KKA.ReadOnly = true;
            textBoxResult_KKA.Size = new Size(100, 23);
            textBoxResult_KKA.TabIndex = 1;
            // 
            // labelResult_KKA
            // 
            labelResult_KKA.AutoSize = true;
            labelResult_KKA.Location = new Point(16, 83);
            labelResult_KKA.Name = "labelResult_KKA";
            labelResult_KKA.Size = new Size(63, 15);
            labelResult_KKA.TabIndex = 0;
            labelResult_KKA.Text = "Результат:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxOutput_KKA);
            Controls.Add(groupBoxInput_KKA);
            Controls.Add(groupBoxTask_KKA);
            Controls.Add(buttonHelp_KKA);
            Controls.Add(buttonDone_KKA);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 |Таск 0| Вариант 1 | Квашнин. К. А.";
            groupBoxTask_KKA.ResumeLayout(false);
            groupBoxTask_KKA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KKA).EndInit();
            groupBoxInput_KKA.ResumeLayout(false);
            groupBoxInput_KKA.PerformLayout();
            groupBoxOutput_KKA.ResumeLayout(false);
            groupBoxOutput_KKA.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonDone_KKA;
        private Button buttonHelp_KKA;
        private GroupBox groupBoxTask_KKA;
        private GroupBox groupBoxInput_KKA;
        private GroupBox groupBoxOutput_KKA;
        private Label labelTaskText_KKA;
        private PictureBox pictureBoxFormula_KKA;
        private TextBox textBoxVarX_KKA;
        private Label labelVarX_KKA;
        private TextBox textBoxResult_KKA;
        private Label labelResult_KKA;
    }
}
