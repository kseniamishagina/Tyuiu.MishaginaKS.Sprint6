namespace Tyuiu.MishaginaKS.Sprint6.Task3.V24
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
            dataGridViewMatrix_MKS = new DataGridView();
            buttonHelp_MKS = new Button();
            buttonDone_MKS = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_MKS).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(15, 15);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(458, 48);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 19);
            label1.Name = "label1";
            label1.Size = new Size(449, 15);
            label1.TabIndex = 0;
            label1.Text = "Дан массив 5 на 5 элементов. Заменить четные значения во второй строке на 0.";
            // 
            // dataGridViewMatrix_MKS
            // 
            dataGridViewMatrix_MKS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix_MKS.Location = new Point(15, 91);
            dataGridViewMatrix_MKS.Name = "dataGridViewMatrix_MKS";
            dataGridViewMatrix_MKS.Size = new Size(449, 295);
            dataGridViewMatrix_MKS.TabIndex = 1;
            // 
            // buttonHelp_MKS
            // 
            buttonHelp_MKS.Location = new Point(619, 346);
            buttonHelp_MKS.Name = "buttonHelp_MKS";
            buttonHelp_MKS.Size = new Size(112, 66);
            buttonHelp_MKS.TabIndex = 2;
            buttonHelp_MKS.Text = "?";
            buttonHelp_MKS.UseVisualStyleBackColor = true;
            buttonHelp_MKS.Click += buttonHelp_MKS_Click;
            // 
            // buttonDone_MKS
            // 
            buttonDone_MKS.Location = new Point(737, 346);
            buttonDone_MKS.Name = "buttonDone_MKS";
            buttonDone_MKS.Size = new Size(122, 66);
            buttonDone_MKS.TabIndex = 3;
            buttonDone_MKS.Text = "Выполнить";
            buttonDone_MKS.UseVisualStyleBackColor = true;
            buttonDone_MKS.Click += buttonDone_MKS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(871, 424);
            Controls.Add(buttonDone_MKS);
            Controls.Add(buttonHelp_MKS);
            Controls.Add(dataGridViewMatrix_MKS);
            Controls.Add(groupBox1);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 3 | Вариант 24 | Мишагина К. С.";
            Load += FormMain_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_MKS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private DataGridView dataGridViewMatrix_MKS;
        private Button buttonHelp_MKS;
        private Button buttonDone_MKS;
    }
}
