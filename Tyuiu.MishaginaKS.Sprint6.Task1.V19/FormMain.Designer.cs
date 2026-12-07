namespace Tyuiu.MishaginaKS.Sprint6.Task1.V19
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
            groupBox1 = new GroupBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            groupBox2 = new GroupBox();
            textBoxStop_MKS = new TextBox();
            label3 = new Label();
            label2 = new Label();
            textBoxStart_MKS = new TextBox();
            buttonHelp_MKS = new Button();
            buttonDone_MKS = new Button();
            groupBoxOutput_MKS = new GroupBox();
            textBoxResult_MKS = new TextBox();
            label4 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            groupBoxOutput_MKS.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(436, 94);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 23);
            label1.Name = "label1";
            label1.Size = new Size(373, 15);
            label1.TabIndex = 0;
            label1.Text = "произвести табулирование f(x) на заданном диапозоне с шагом 1.";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(15, 53);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(277, 41);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxStop_MKS);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(textBoxStart_MKS);
            groupBox2.Location = new Point(20, 174);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(286, 67);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            // 
            // textBoxStop_MKS
            // 
            textBoxStop_MKS.Location = new Point(152, 44);
            textBoxStop_MKS.Name = "textBoxStop_MKS";
            textBoxStop_MKS.Size = new Size(100, 23);
            textBoxStop_MKS.TabIndex = 4;
            textBoxStop_MKS.Text = "5";
            textBoxStop_MKS.TextChanged += textBoxStop_MKS_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(152, 23);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 4;
            label3.Text = "Конец шага";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 23);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 0;
            label2.Text = "Старт шага";
            // 
            // textBoxStart_MKS
            // 
            textBoxStart_MKS.Location = new Point(0, 44);
            textBoxStart_MKS.Name = "textBoxStart_MKS";
            textBoxStart_MKS.Size = new Size(100, 23);
            textBoxStart_MKS.TabIndex = 3;
            textBoxStart_MKS.Text = "-5";
            // 
            // buttonHelp_MKS
            // 
            buttonHelp_MKS.BackColor = Color.CornflowerBlue;
            buttonHelp_MKS.ForeColor = Color.Crimson;
            buttonHelp_MKS.Location = new Point(12, 293);
            buttonHelp_MKS.Name = "buttonHelp_MKS";
            buttonHelp_MKS.Size = new Size(154, 82);
            buttonHelp_MKS.TabIndex = 3;
            buttonHelp_MKS.Text = "Справка";
            buttonHelp_MKS.UseVisualStyleBackColor = false;
            buttonHelp_MKS.Click += buttonHelp_MKS_Click;
            // 
            // buttonDone_MKS
            // 
            buttonDone_MKS.BackColor = Color.Lime;
            buttonDone_MKS.Location = new Point(184, 293);
            buttonDone_MKS.Name = "buttonDone_MKS";
            buttonDone_MKS.Size = new Size(142, 82);
            buttonDone_MKS.TabIndex = 4;
            buttonDone_MKS.Text = "Выполнить";
            buttonDone_MKS.UseVisualStyleBackColor = false;
            buttonDone_MKS.Click += buttonDone_MKS_Click;
            // 
            // groupBoxOutput_MKS
            // 
            groupBoxOutput_MKS.Controls.Add(textBoxResult_MKS);
            groupBoxOutput_MKS.Controls.Add(label4);
            groupBoxOutput_MKS.Location = new Point(497, 26);
            groupBoxOutput_MKS.Name = "groupBoxOutput_MKS";
            groupBoxOutput_MKS.Size = new Size(271, 340);
            groupBoxOutput_MKS.TabIndex = 5;
            groupBoxOutput_MKS.TabStop = false;
            groupBoxOutput_MKS.Text = "Вывод данных";
            // 
            // textBoxResult_MKS
            // 
            textBoxResult_MKS.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult_MKS.Location = new Point(6, 43);
            textBoxResult_MKS.Multiline = true;
            textBoxResult_MKS.Name = "textBoxResult_MKS";
            textBoxResult_MKS.ReadOnly = true;
            textBoxResult_MKS.Size = new Size(246, 291);
            textBoxResult_MKS.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 25);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 0;
            label4.Text = "Результат:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 405);
            Controls.Add(groupBoxOutput_MKS);
            Controls.Add(buttonDone_MKS);
            Controls.Add(pictureBox1);
            Controls.Add(buttonHelp_MKS);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 1 | Вариант 19 | Мишагина К. С.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBoxOutput_MKS.ResumeLayout(false);
            groupBoxOutput_MKS.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private PictureBox pictureBox1;
        private GroupBox groupBox2;
        private TextBox textBoxStop_MKS;
        private Label label3;
        private Label label2;
        private TextBox textBoxStart_MKS;
        private Button buttonHelp_MKS;
        private Button buttonDone_MKS;
        private GroupBox groupBoxOutput_MKS;
        private Label label4;
        private TextBox textBoxResult_MKS;
    }
}
