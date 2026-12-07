namespace Tyuiu.MishaginaKS.Sprint6.Task0.V30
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
            textBoxVarX_MKS = new TextBox();
            buttonDone_MKS = new Button();
            buttonHelp_MKS = new Button();
            textBoxResult_MKS = new TextBox();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // textBoxVarX_MKS
            // 
            textBoxVarX_MKS.Location = new Point(12, 269);
            textBoxVarX_MKS.Name = "textBoxVarX_MKS";
            textBoxVarX_MKS.Size = new Size(200, 23);
            textBoxVarX_MKS.TabIndex = 0;
            textBoxVarX_MKS.Text = "3";
            // 
            // buttonDone_MKS
            // 
            buttonDone_MKS.Location = new Point(642, 297);
            buttonDone_MKS.Name = "buttonDone_MKS";
            buttonDone_MKS.Size = new Size(108, 23);
            buttonDone_MKS.TabIndex = 1;
            buttonDone_MKS.Text = "Выполнить";
            buttonDone_MKS.UseVisualStyleBackColor = true;
            buttonDone_MKS.Click += buttonDone_MKS_Click;
            // 
            // buttonHelp_MKS
            // 
            buttonHelp_MKS.Location = new Point(526, 268);
            buttonHelp_MKS.Name = "buttonHelp_MKS";
            buttonHelp_MKS.Size = new Size(75, 23);
            buttonHelp_MKS.TabIndex = 2;
            buttonHelp_MKS.Text = "?";
            buttonHelp_MKS.UseVisualStyleBackColor = true;
            buttonHelp_MKS.Click += buttonHelp_MKS_Click;
            // 
            // textBoxResult_MKS
            // 
            textBoxResult_MKS.Location = new Point(607, 268);
            textBoxResult_MKS.Name = "textBoxResult_MKS";
            textBoxResult_MKS.Size = new Size(181, 23);
            textBoxResult_MKS.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(607, 231);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 31);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Вывод данных";
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(12, 5);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(613, 26);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Условие";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // groupBox3
            // 
            groupBox3.Location = new Point(12, 27);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(613, 24);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вычислить выражение по формуле";
            // 
            // groupBox4
            // 
            groupBox4.Location = new Point(12, 231);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(200, 31);
            groupBox4.TabIndex = 7;
            groupBox4.TabStop = false;
            groupBox4.Text = "Ввод данных";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(631, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(151, 54);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 250);
            label1.Name = "label1";
            label1.Size = new Size(86, 15);
            label1.TabIndex = 0;
            label1.Text = "Переменная Х";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 14);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 0;
            label2.Text = "Результат";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 339);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(textBoxResult_MKS);
            Controls.Add(buttonHelp_MKS);
            Controls.Add(buttonDone_MKS);
            Controls.Add(textBoxVarX_MKS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 30 | Мишагина К. С.";
            Load += FormMain_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxVarX_MKS;
        private Button buttonDone_MKS;
        private Button buttonHelp_MKS;
        private TextBox textBoxResult_MKS;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label1;
    }
}
