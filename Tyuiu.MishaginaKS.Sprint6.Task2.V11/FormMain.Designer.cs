namespace Tyuiu.MishaginaKS.Sprint6.Task2.V11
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBox1 = new GroupBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            label2 = new Label();
            label3 = new Label();
            textBoxStart_MKS = new TextBox();
            textBoxStop_MKS = new TextBox();
            buttonHelp_MKS = new Button();
            buttonDone_MKS = new Button();
            label4 = new Label();
            dataGridViewFunction_MKS = new DataGridView();
            ColumnX = new DataGridViewTextBoxColumn();
            ColumnY = new DataGridViewTextBoxColumn();
            chartFunction_MKS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_MKS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MKS).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(11, 8);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(434, 115);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 19);
            label1.Name = "label1";
            label1.Size = new Size(424, 15);
            label1.TabIndex = 0;
            label1.Text = "произвести табулирование функции f(x) на заданном диапазоне с шагом 1.";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1, 51);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(337, 38);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxStop_MKS);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(textBoxStart_MKS);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(11, 345);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(258, 93);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label4);
            groupBox3.Location = new Point(506, 23);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(212, 415);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 19);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 0;
            label2.Text = "Старт шага";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(162, 19);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 3;
            label3.Text = "Конец шага";
            // 
            // textBoxStart_MKS
            // 
            textBoxStart_MKS.Location = new Point(1, 37);
            textBoxStart_MKS.Name = "textBoxStart_MKS";
            textBoxStart_MKS.Size = new Size(100, 23);
            textBoxStart_MKS.TabIndex = 3;
            textBoxStart_MKS.Text = "-5";
            // 
            // textBoxStop_MKS
            // 
            textBoxStop_MKS.Location = new Point(152, 37);
            textBoxStop_MKS.Name = "textBoxStop_MKS";
            textBoxStop_MKS.Size = new Size(100, 23);
            textBoxStop_MKS.TabIndex = 4;
            textBoxStop_MKS.Text = "5";
            // 
            // buttonHelp_MKS
            // 
            buttonHelp_MKS.BackColor = Color.Navy;
            buttonHelp_MKS.ForeColor = SystemColors.ControlLightLight;
            buttonHelp_MKS.Location = new Point(284, 364);
            buttonHelp_MKS.Name = "buttonHelp_MKS";
            buttonHelp_MKS.Size = new Size(87, 74);
            buttonHelp_MKS.TabIndex = 3;
            buttonHelp_MKS.Text = "Справка";
            buttonHelp_MKS.UseVisualStyleBackColor = false;
            buttonHelp_MKS.Click += buttonHelp_MKS_Click;
            // 
            // buttonDone_MKS
            // 
            buttonDone_MKS.BackColor = Color.Lime;
            buttonDone_MKS.Location = new Point(377, 364);
            buttonDone_MKS.Name = "buttonDone_MKS";
            buttonDone_MKS.Size = new Size(123, 74);
            buttonDone_MKS.TabIndex = 4;
            buttonDone_MKS.Text = "Выполнить";
            buttonDone_MKS.UseVisualStyleBackColor = false;
            buttonDone_MKS.Click += buttonDone_MKS_Click;
            buttonDone_MKS.MouseEnter += buttonDone_MKS_MouseEnter;
            buttonDone_MKS.MouseLeave += buttonDone_MKS_MouseLeave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 19);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 5;
            label4.Text = "Результат:";
            // 
            // dataGridViewFunction_MKS
            // 
            dataGridViewFunction_MKS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_MKS.Columns.AddRange(new DataGridViewColumn[] { ColumnX, ColumnY });
            dataGridViewFunction_MKS.Location = new Point(724, 27);
            dataGridViewFunction_MKS.Name = "dataGridViewFunction_MKS";
            dataGridViewFunction_MKS.Size = new Size(242, 411);
            dataGridViewFunction_MKS.TabIndex = 5;
            // 
            // ColumnX
            // 
            ColumnX.HeaderText = "X";
            ColumnX.Name = "ColumnX";
            // 
            // ColumnY
            // 
            ColumnY.HeaderText = "F(X)";
            ColumnY.Name = "ColumnY";
            // 
            // chartFunction_MKS
            // 
            chartArea5.Name = "ChartArea1";
            chartFunction_MKS.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            chartFunction_MKS.Legends.Add(legend5);
            chartFunction_MKS.Location = new Point(984, 28);
            chartFunction_MKS.Name = "chartFunction_MKS";
            series5.ChartArea = "ChartArea1";
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            chartFunction_MKS.Series.Add(series5);
            chartFunction_MKS.Size = new Size(263, 410);
            chartFunction_MKS.TabIndex = 6;
            chartFunction_MKS.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1259, 451);
            Controls.Add(chartFunction_MKS);
            Controls.Add(dataGridViewFunction_MKS);
            Controls.Add(buttonDone_MKS);
            Controls.Add(buttonHelp_MKS);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 2 | Вариант 11 | Мишагина К. С.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_MKS).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MKS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private PictureBox pictureBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label label2;
        private Label label3;
        private TextBox textBoxStop_MKS;
        private TextBox textBoxStart_MKS;
        private Button buttonHelp_MKS;
        private Button buttonDone_MKS;
        private Label label4;
        private DataGridView dataGridViewFunction_MKS;
        private DataGridViewTextBoxColumn ColumnX;
        private DataGridViewTextBoxColumn ColumnY;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_MKS;
    }
}
