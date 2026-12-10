namespace Tyuiu.KvashninKA.Sprint6.Task7.V10
{
    partial class FormAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            labelAbout_KKA = new Label();
            buttonOK_KKA = new Button();
            SuspendLayout();
            // 
            // labelAbout_KKA
            // 
            labelAbout_KKA.Location = new Point(381, 9);
            labelAbout_KKA.Name = "labelAbout_KKA";
            labelAbout_KKA.Size = new Size(513, 183);
            labelAbout_KKA.TabIndex = 3;
            labelAbout_KKA.Text = resources.GetString("labelAbout_KKA.Text");
            // 
            // buttonOK_KKA
            // 
            buttonOK_KKA.Location = new Point(794, 206);
            buttonOK_KKA.Name = "buttonOK_KKA";
            buttonOK_KKA.Size = new Size(100, 35);
            buttonOK_KKA.TabIndex = 4;
            buttonOK_KKA.Text = "OK";
            buttonOK_KKA.UseVisualStyleBackColor = true;
            buttonOK_KKA.Click += buttonOK_KKA_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(906, 253);
            Controls.Add(buttonOK_KKA);
            Controls.Add(labelAbout_KKA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О программе";
            ResumeLayout(false);
        }

        #endregion

        private Label labelAbout_KKA;
        private Button buttonOK_KKA;
    }
}