namespace Tyuiu.MishaginaKS.Sprint6.Task5.V25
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBox1 = new GroupBox();
            label1 = new Label();
            buttonDone_MKS = new Button();
            buttonOpenFile_MKS = new Button();
            buttonHelp_MKS = new Button();
            groupBox2 = new GroupBox();
            dataGridViewNums_MKS = new DataGridView();
            chartDiag_MKS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_MKS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartDiag_MKS).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 13);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 100);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.Location = new Point(0, 19);
            label1.Name = "label1";
            label1.Size = new Size(185, 78);
            label1.TabIndex = 0;
            label1.Text = "Дан список из чисел. Вывести все числа, не равные 0. Построить диаграмму по этим значениям.";
            // 
            // buttonDone_MKS
            // 
            buttonDone_MKS.BackColor = Color.Lime;
            buttonDone_MKS.Location = new Point(704, 8);
            buttonDone_MKS.Name = "buttonDone_MKS";
            buttonDone_MKS.Size = new Size(84, 62);
            buttonDone_MKS.TabIndex = 1;
            buttonDone_MKS.Text = "Выполнить";
            buttonDone_MKS.UseVisualStyleBackColor = false;
            buttonDone_MKS.Click += buttonDone_MKS_Click;
            // 
            // buttonOpenFile_MKS
            // 
            buttonOpenFile_MKS.Location = new Point(542, 12);
            buttonOpenFile_MKS.Name = "buttonOpenFile_MKS";
            buttonOpenFile_MKS.Size = new Size(75, 49);
            buttonOpenFile_MKS.TabIndex = 2;
            buttonOpenFile_MKS.Text = "Открыть файл";
            buttonOpenFile_MKS.UseVisualStyleBackColor = true;
            buttonOpenFile_MKS.Click += buttonOpenFile_MKS_Click;
            // 
            // buttonHelp_MKS
            // 
            buttonHelp_MKS.BackColor = Color.Navy;
            buttonHelp_MKS.ForeColor = SystemColors.ControlLightLight;
            buttonHelp_MKS.Location = new Point(623, 10);
            buttonHelp_MKS.Name = "buttonHelp_MKS";
            buttonHelp_MKS.Size = new Size(75, 58);
            buttonHelp_MKS.TabIndex = 3;
            buttonHelp_MKS.Text = "Справка";
            buttonHelp_MKS.UseVisualStyleBackColor = false;
            buttonHelp_MKS.Click += buttonHelp_MKS_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridViewNums_MKS);
            groupBox2.Location = new Point(12, 159);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(350, 390);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";
            // 
            // dataGridViewNums_MKS
            // 
            dataGridViewNums_MKS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums_MKS.Location = new Point(6, 22);
            dataGridViewNums_MKS.Name = "dataGridViewNums_MKS";
            dataGridViewNums_MKS.Size = new Size(328, 359);
            dataGridViewNums_MKS.TabIndex = 0;
            // 
            // chartDiag_MKS
            // 
            chartArea2.Name = "ChartArea1";
            chartDiag_MKS.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartDiag_MKS.Legends.Add(legend2);
            chartDiag_MKS.Location = new Point(410, 159);
            chartDiag_MKS.Name = "chartDiag_MKS";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartDiag_MKS.Series.Add(series2);
            chartDiag_MKS.Size = new Size(425, 381);
            chartDiag_MKS.TabIndex = 5;
            chartDiag_MKS.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(857, 552);
            Controls.Add(chartDiag_MKS);
            Controls.Add(groupBox2);
            Controls.Add(buttonHelp_MKS);
            Controls.Add(buttonOpenFile_MKS);
            Controls.Add(buttonDone_MKS);
            Controls.Add(groupBox1);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 25 | Мишагина К. С.";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_MKS).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartDiag_MKS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private Button buttonDone_MKS;
        private Button buttonOpenFile_MKS;
        private Button buttonHelp_MKS;
        private GroupBox groupBox2;
        private DataGridView dataGridViewNums_MKS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiag_MKS;
    }
}
