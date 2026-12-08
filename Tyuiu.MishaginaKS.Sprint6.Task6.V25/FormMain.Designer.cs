namespace Tyuiu.MishaginaKS.Sprint6.Task6.V25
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
            groupBox1 = new GroupBox();
            label1 = new Label();
            buttonOpenFile_MKS = new Button();
            buttonDone_MKS = new Button();
            buttonHelp_MKS = new Button();
            groupBox2 = new GroupBox();
            textBoxIn_MKS = new TextBox();
            groupBox3 = new GroupBox();
            textBoxOut_MKS = new TextBox();
            openFileDialogTask_MKS = new OpenFileDialog();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(243, 114);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(200, 81);
            label1.TabIndex = 0;
            label1.Text = "Вывести слова в которых встречается E в результирующею строку и вывести ее в textBoxOut.";
            // 
            // buttonOpenFile_MKS
            // 
            buttonOpenFile_MKS.Location = new Point(695, 6);
            buttonOpenFile_MKS.Name = "buttonOpenFile_MKS";
            buttonOpenFile_MKS.Size = new Size(98, 59);
            buttonOpenFile_MKS.TabIndex = 1;
            buttonOpenFile_MKS.Text = "Открыть файл";
            buttonOpenFile_MKS.UseVisualStyleBackColor = true;
            buttonOpenFile_MKS.Click += buttonOpenFile_MKS_Click;
            // 
            // buttonDone_MKS
            // 
            buttonDone_MKS.Enabled = false;
            buttonDone_MKS.Location = new Point(799, 6);
            buttonDone_MKS.Name = "buttonDone_MKS";
            buttonDone_MKS.Size = new Size(103, 59);
            buttonDone_MKS.TabIndex = 2;
            buttonDone_MKS.Text = "Выполнить";
            buttonDone_MKS.UseVisualStyleBackColor = true;
            buttonDone_MKS.Click += buttonDone_MKS_Click;
            // 
            // buttonHelp_MKS
            // 
            buttonHelp_MKS.Location = new Point(908, 12);
            buttonHelp_MKS.Name = "buttonHelp_MKS";
            buttonHelp_MKS.Size = new Size(83, 47);
            buttonHelp_MKS.TabIndex = 3;
            buttonHelp_MKS.Text = "?";
            buttonHelp_MKS.UseVisualStyleBackColor = true;
            buttonHelp_MKS.Click += buttonHelp_MKS_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxIn_MKS);
            groupBox2.Location = new Point(12, 161);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(243, 353);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод:";
            // 
            // textBoxIn_MKS
            // 
            textBoxIn_MKS.Location = new Point(6, 22);
            textBoxIn_MKS.Multiline = true;
            textBoxIn_MKS.Name = "textBoxIn_MKS";
            textBoxIn_MKS.ReadOnly = true;
            textBoxIn_MKS.ScrollBars = ScrollBars.Vertical;
            textBoxIn_MKS.Size = new Size(231, 313);
            textBoxIn_MKS.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBoxOut_MKS);
            groupBox3.Location = new Point(730, 161);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(243, 353);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод:";
            // 
            // textBoxOut_MKS
            // 
            textBoxOut_MKS.Location = new Point(6, 22);
            textBoxOut_MKS.Multiline = true;
            textBoxOut_MKS.Name = "textBoxOut_MKS";
            textBoxOut_MKS.ReadOnly = true;
            textBoxOut_MKS.ScrollBars = ScrollBars.Vertical;
            textBoxOut_MKS.Size = new Size(231, 313);
            textBoxOut_MKS.TabIndex = 0;
            // 
            // openFileDialogTask_MKS
            // 
            openFileDialogTask_MKS.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1003, 526);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(buttonHelp_MKS);
            Controls.Add(buttonDone_MKS);
            Controls.Add(buttonOpenFile_MKS);
            Controls.Add(groupBox1);
            Name = "FormMain";
            Text = "1. Спринт 6 | Таск 6 | Вариант 25 | Мишагина К. С.";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private Button buttonOpenFile_MKS;
        private Button buttonDone_MKS;
        private Button buttonHelp_MKS;
        private GroupBox groupBox2;
        private TextBox textBoxIn_MKS;
        private GroupBox groupBox3;
        private TextBox textBoxOut_MKS;
        private OpenFileDialog openFileDialogTask_MKS;
    }
}
