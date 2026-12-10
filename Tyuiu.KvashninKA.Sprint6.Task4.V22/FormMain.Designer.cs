namespace Tyuiu.KvashninKA.Sprint6.Task4.V22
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
            textBoxStartStep_KKA = new TextBox();
            textBoxStopStep_KKA = new TextBox();
            groupBoxOutput_KKA = new GroupBox();
            textBoxResult_KKA = new TextBox();
            labelResult_KKA = new Label();
            buttonHelp_KKA = new Button();
            buttonDone_KKA = new Button();
            buttonSave_KKA = new Button();
            groupBoxTask_KKA.SuspendLayout();
            groupBoxInput_KKA.SuspendLayout();
            groupBoxOutput_KKA.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_KKA
            // 
            groupBoxTask_KKA.Controls.Add(labelTaskText_KKA);
            groupBoxTask_KKA.Location = new Point(12, 12);
            groupBoxTask_KKA.Name = "groupBoxTask_KKA";
            groupBoxTask_KKA.Size = new Size(338, 131);
            groupBoxTask_KKA.TabIndex = 5;
            groupBoxTask_KKA.TabStop = false;
            groupBoxTask_KKA.Text = "Условие";
            // 
            // labelTaskText_KKA
            // 
            labelTaskText_KKA.Location = new Point(6, 19);
            labelTaskText_KKA.Name = "labelTaskText_KKA";
            labelTaskText_KKA.Size = new Size(326, 109);
            labelTaskText_KKA.TabIndex = 1;
            labelTaskText_KKA.Text = resources.GetString("labelTaskText_KKA.Text");
            // 
            // groupBoxInput_KKA
            // 
            groupBoxInput_KKA.Controls.Add(labelStopStep_KKA);
            groupBoxInput_KKA.Controls.Add(labelStartStep_KKA);
            groupBoxInput_KKA.Controls.Add(textBoxStartStep_KKA);
            groupBoxInput_KKA.Controls.Add(textBoxStopStep_KKA);
            groupBoxInput_KKA.Location = new Point(373, 12);
            groupBoxInput_KKA.Name = "groupBoxInput_KKA";
            groupBoxInput_KKA.Size = new Size(281, 74);
            groupBoxInput_KKA.TabIndex = 10;
            groupBoxInput_KKA.TabStop = false;
            groupBoxInput_KKA.Text = "Ввод данных";
            // 
            // labelStopStep_KKA
            // 
            labelStopStep_KKA.AutoSize = true;
            labelStopStep_KKA.Location = new Point(146, 19);
            labelStopStep_KKA.Name = "labelStopStep_KKA";
            labelStopStep_KKA.Size = new Size(75, 15);
            labelStopStep_KKA.TabIndex = 3;
            labelStopStep_KKA.Text = "Конец шага:";
            // 
            // labelStartStep_KKA
            // 
            labelStartStep_KKA.AutoSize = true;
            labelStartStep_KKA.Location = new Point(6, 19);
            labelStartStep_KKA.Name = "labelStartStep_KKA";
            labelStartStep_KKA.Size = new Size(72, 15);
            labelStartStep_KKA.TabIndex = 2;
            labelStartStep_KKA.Text = "Старт шага:";
            // 
            // textBoxStartStep_KKA
            // 
            textBoxStartStep_KKA.Location = new Point(6, 45);
            textBoxStartStep_KKA.Name = "textBoxStartStep_KKA";
            textBoxStartStep_KKA.Size = new Size(110, 23);
            textBoxStartStep_KKA.TabIndex = 0;
            textBoxStartStep_KKA.Text = "-5";
            // 
            // textBoxStopStep_KKA
            // 
            textBoxStopStep_KKA.Location = new Point(146, 45);
            textBoxStopStep_KKA.Name = "textBoxStopStep_KKA";
            textBoxStopStep_KKA.Size = new Size(110, 23);
            textBoxStopStep_KKA.TabIndex = 1;
            textBoxStopStep_KKA.Text = "5";
            // 
            // groupBoxOutput_KKA
            // 
            groupBoxOutput_KKA.Controls.Add(textBoxResult_KKA);
            groupBoxOutput_KKA.Controls.Add(labelResult_KKA);
            groupBoxOutput_KKA.Location = new Point(12, 149);
            groupBoxOutput_KKA.Name = "groupBoxOutput_KKA";
            groupBoxOutput_KKA.Size = new Size(207, 335);
            groupBoxOutput_KKA.TabIndex = 11;
            groupBoxOutput_KKA.TabStop = false;
            groupBoxOutput_KKA.Text = "Вывод данных";
            // 
            // textBoxResult_KKA
            // 
            textBoxResult_KKA.Location = new Point(6, 37);
            textBoxResult_KKA.Multiline = true;
            textBoxResult_KKA.Name = "textBoxResult_KKA";
            textBoxResult_KKA.ReadOnly = true;
            textBoxResult_KKA.Size = new Size(195, 346);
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
            // buttonHelp_KKA
            // 
            buttonHelp_KKA.Location = new Point(904, 12);
            buttonHelp_KKA.Name = "buttonHelp_KKA";
            buttonHelp_KKA.Size = new Size(88, 71);
            buttonHelp_KKA.TabIndex = 12;
            buttonHelp_KKA.Text = "Справка";
            buttonHelp_KKA.UseVisualStyleBackColor = true;
            buttonHelp_KKA.Click += buttonHelp_KKA_Click;
            // 
            // buttonDone_KKA
            // 
            buttonDone_KKA.Location = new Point(660, 12);
            buttonDone_KKA.Name = "buttonDone_KKA";
            buttonDone_KKA.Size = new Size(89, 68);
            buttonDone_KKA.TabIndex = 13;
            buttonDone_KKA.Text = "Выполнить";
            buttonDone_KKA.UseVisualStyleBackColor = true;
            buttonDone_KKA.Click += buttonDone_KKA_Click;
            // 
            // buttonSave_KKA
            // 
            buttonSave_KKA.Location = new Point(755, 12);
            buttonSave_KKA.Name = "buttonSave_KKA";
            buttonSave_KKA.Size = new Size(143, 68);
            buttonSave_KKA.TabIndex = 14;
            buttonSave_KKA.Text = "Сохранить";
            buttonSave_KKA.UseVisualStyleBackColor = true;
            buttonSave_KKA.Click += buttonSave_KKA_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1004, 496);
            Controls.Add(buttonSave_KKA);
            Controls.Add(buttonDone_KKA);
            Controls.Add(buttonHelp_KKA);
            Controls.Add(groupBoxOutput_KKA);
            Controls.Add(groupBoxInput_KKA);
            Controls.Add(groupBoxTask_KKA);
            Name = "FormMain";
            Text = "Спринт 6 |Таск 4| Вариант 22 | Квашнин. К. А.";
            groupBoxTask_KKA.ResumeLayout(false);
            groupBoxInput_KKA.ResumeLayout(false);
            groupBoxInput_KKA.PerformLayout();
            groupBoxOutput_KKA.ResumeLayout(false);
            groupBoxOutput_KKA.PerformLayout();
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
        private GroupBox groupBoxOutput_KKA;
        private TextBox textBoxResult_KKA;
        private Label labelResult_KKA;
        private Button buttonHelp_KKA;
        private Button buttonDone_KKA;
        private Button buttonSave_KKA;
    }
}
