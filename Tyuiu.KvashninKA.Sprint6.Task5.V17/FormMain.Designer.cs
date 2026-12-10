namespace Tyuiu.KvashninKA.Sprint6.Task5.V17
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxInput_KKA = new GroupBox();
            buttonHelp_KKA = new Button();
            buttonOpenFile_KKA = new Button();
            buttonDone_KKA = new Button();
            labelStopStep_KKA = new Label();
            labelStartStep_KKA = new Label();
            textBoxStartStep_KKA = new TextBox();
            textBoxStopStep_KKA = new TextBox();
            groupBoxTask_KKA = new GroupBox();
            labelTaskText_KKA = new Label();
            groupBoxOutput_KKA = new GroupBox();
            dataGridViewResult_KKA = new DataGridView();
            Column1_KKA = new DataGridViewTextBoxColumn();
            Column2_KKA = new DataGridViewTextBoxColumn();
            labelResult_KKA = new Label();
            chartFunction_KKA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxInput_KKA.SuspendLayout();
            groupBoxTask_KKA.SuspendLayout();
            groupBoxOutput_KKA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KKA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KKA).BeginInit();
            SuspendLayout();
            // 
            // groupBoxInput_KKA
            // 
            groupBoxInput_KKA.Controls.Add(buttonHelp_KKA);
            groupBoxInput_KKA.Controls.Add(buttonOpenFile_KKA);
            groupBoxInput_KKA.Controls.Add(buttonDone_KKA);
            groupBoxInput_KKA.Controls.Add(labelStopStep_KKA);
            groupBoxInput_KKA.Controls.Add(labelStartStep_KKA);
            groupBoxInput_KKA.Controls.Add(textBoxStartStep_KKA);
            groupBoxInput_KKA.Controls.Add(textBoxStopStep_KKA);
            groupBoxInput_KKA.Location = new Point(400, 12);
            groupBoxInput_KKA.Name = "groupBoxInput_KKA";
            groupBoxInput_KKA.Size = new Size(619, 74);
            groupBoxInput_KKA.TabIndex = 11;
            groupBoxInput_KKA.TabStop = false;
            groupBoxInput_KKA.Text = "Ввод данных";
            // 
            // buttonHelp_KKA
            // 
            buttonHelp_KKA.Location = new Point(525, 6);
            buttonHelp_KKA.Name = "buttonHelp_KKA";
            buttonHelp_KKA.Size = new Size(88, 71);
            buttonHelp_KKA.TabIndex = 13;
            buttonHelp_KKA.Text = "Справка";
            buttonHelp_KKA.UseVisualStyleBackColor = true;
            // 
            // buttonOpenFile_KKA
            // 
            buttonOpenFile_KKA.Location = new Point(376, 6);
            buttonOpenFile_KKA.Name = "buttonOpenFile_KKA";
            buttonOpenFile_KKA.Size = new Size(143, 68);
            buttonOpenFile_KKA.TabIndex = 15;
            buttonOpenFile_KKA.Text = "Открыть файл";
            buttonOpenFile_KKA.UseVisualStyleBackColor = true;
            // 
            // buttonDone_KKA
            // 
            buttonDone_KKA.Location = new Point(281, 7);
            buttonDone_KKA.Name = "buttonDone_KKA";
            buttonDone_KKA.Size = new Size(89, 68);
            buttonDone_KKA.TabIndex = 14;
            buttonDone_KKA.Text = "Выполнить";
            buttonDone_KKA.UseVisualStyleBackColor = true;
            buttonDone_KKA.Click += buttonDone_KKA_Click;
            this.buttonOpenFile_KKA.Click += new System.EventHandler(this.buttonOpenFile_KKA_Click);
            this.buttonHelp_KKA.Click += new System.EventHandler(this.buttonHelp_KKA_Click);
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
            // groupBoxTask_KKA
            // 
            groupBoxTask_KKA.Controls.Add(labelTaskText_KKA);
            groupBoxTask_KKA.Location = new Point(12, 12);
            groupBoxTask_KKA.Name = "groupBoxTask_KKA";
            groupBoxTask_KKA.Size = new Size(338, 131);
            groupBoxTask_KKA.TabIndex = 12;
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
            // groupBoxOutput_KKA
            // 
            groupBoxOutput_KKA.Controls.Add(dataGridViewResult_KKA);
            groupBoxOutput_KKA.Controls.Add(labelResult_KKA);
            groupBoxOutput_KKA.Location = new Point(12, 149);
            groupBoxOutput_KKA.Name = "groupBoxOutput_KKA";
            groupBoxOutput_KKA.Size = new Size(207, 335);
            groupBoxOutput_KKA.TabIndex = 13;
            groupBoxOutput_KKA.TabStop = false;
            groupBoxOutput_KKA.Text = "Вывод данных";
            // 
            // dataGridViewResult_KKA
            // 
            dataGridViewResult_KKA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_KKA.Columns.AddRange(new DataGridViewColumn[] { Column1_KKA, Column2_KKA });
            dataGridViewResult_KKA.Location = new Point(6, 37);
            dataGridViewResult_KKA.Name = "dataGridViewResult_KKA";
            dataGridViewResult_KKA.Size = new Size(195, 292);
            dataGridViewResult_KKA.TabIndex = 11;
            // 
            // Column1_KKA
            // 
            Column1_KKA.HeaderText = "Индекс";
            Column1_KKA.Name = "Column1_KKA";
            Column1_KKA.ReadOnly = true;
            Column1_KKA.Width = 65;
            // 
            // Column2_KKA
            // 
            Column2_KKA.HeaderText = "Значение";
            Column2_KKA.Name = "Column2_KKA";
            Column2_KKA.ReadOnly = true;
            Column2_KKA.Width = 65;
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
            // chartFunction_KKA
            // 
            chartFunction_KKA.BackgroundImageLayout = ImageLayout.None;
            chartArea1.Name = "ChartArea1";
            chartFunction_KKA.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction_KKA.Legends.Add(legend1);
            chartFunction_KKA.Location = new Point(225, 149);
            chartFunction_KKA.Name = "chartFunction_KKA";
            series1.ChartArea = "ChartArea1";
            series1.IsValueShownAsLabel = true;
            series1.Legend = "Legend1";
            series1.Name = "Отрицательные значения";
            chartFunction_KKA.Series.Add(series1);
            chartFunction_KKA.Size = new Size(794, 335);
            chartFunction_KKA.TabIndex = 14;
            chartFunction_KKA.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1031, 498);
            Controls.Add(chartFunction_KKA);
            Controls.Add(groupBoxOutput_KKA);
            Controls.Add(groupBoxTask_KKA);
            Controls.Add(groupBoxInput_KKA);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 17 | Квашнин К. А.";
            groupBoxInput_KKA.ResumeLayout(false);
            groupBoxInput_KKA.PerformLayout();
            groupBoxTask_KKA.ResumeLayout(false);
            groupBoxOutput_KKA.ResumeLayout(false);
            groupBoxOutput_KKA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KKA).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KKA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxInput_KKA;
        private Label labelStopStep_KKA;
        private Label labelStartStep_KKA;
        private TextBox textBoxStartStep_KKA;
        private TextBox textBoxStopStep_KKA;
        private Button buttonDone_KKA;
        private Button buttonOpenFile_KKA;
        private Button buttonHelp_KKA;
        private GroupBox groupBoxTask_KKA;
        private Label labelTaskText_KKA;
        private GroupBox groupBoxOutput_KKA;
        private Label labelResult_KKA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_KKA;
        private DataGridView dataGridViewResult_KKA;
        private DataGridViewTextBoxColumn Column1_KKA;
        private DataGridViewTextBoxColumn Column2_KKA;
    }
}
