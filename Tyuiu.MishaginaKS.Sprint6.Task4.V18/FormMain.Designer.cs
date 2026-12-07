namespace Tyuiu.MishaginaKS.Sprint6.Task4.V18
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBoxStart_MKS = new TextBox();
            textBoxStop_MKS = new TextBox();
            buttonDone_MKS = new Button();
            buttonSave_MKS = new Button();
            buttonHelp_MKS = new Button();
            groupBox3 = new GroupBox();
            textBoxResult_MKS = new TextBox();
            chartFunction_MKS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MKS).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(-1, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(236, 83);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxStop_MKS);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(textBoxStart_MKS);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(241, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 83);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            // 
            // label1
            // 
            label1.Location = new Point(0, 19);
            label1.Name = "label1";
            label1.Size = new Size(232, 80);
            label1.TabIndex = 2;
            label1.Text = "Произвести табулирование f(x) на заданном диапазоне с шагом 1. Произвести проверку делениия на 0. При делении на 0 вернуть значение 0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 19);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 3;
            label2.Text = "Старт шага";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(122, 19);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 4;
            label3.Text = "Конец шага";
            // 
            // textBoxStart_MKS
            // 
            textBoxStart_MKS.Location = new Point(0, 37);
            textBoxStart_MKS.Name = "textBoxStart_MKS";
            textBoxStart_MKS.Size = new Size(73, 23);
            textBoxStart_MKS.TabIndex = 2;
            textBoxStart_MKS.Text = "-5";
            // 
            // textBoxStop_MKS
            // 
            textBoxStop_MKS.Location = new Point(122, 37);
            textBoxStop_MKS.Name = "textBoxStop_MKS";
            textBoxStop_MKS.Size = new Size(72, 23);
            textBoxStop_MKS.TabIndex = 3;
            textBoxStop_MKS.Text = "5";
            // 
            // buttonDone_MKS
            // 
            buttonDone_MKS.BackColor = Color.Chartreuse;
            buttonDone_MKS.Location = new Point(12, 131);
            buttonDone_MKS.Name = "buttonDone_MKS";
            buttonDone_MKS.Size = new Size(102, 60);
            buttonDone_MKS.TabIndex = 2;
            buttonDone_MKS.Text = "Выполнить";
            buttonDone_MKS.UseVisualStyleBackColor = false;
            buttonDone_MKS.Click += this.buttonDone_MKS_Click;
            // 
            // buttonSave_MKS
            // 
            buttonSave_MKS.BackColor = Color.DarkRed;
            buttonSave_MKS.ForeColor = Color.Yellow;
            buttonSave_MKS.Location = new Point(120, 131);
            buttonSave_MKS.Name = "buttonSave_MKS";
            buttonSave_MKS.Size = new Size(115, 60);
            buttonSave_MKS.TabIndex = 3;
            buttonSave_MKS.Text = "Сохранить";
            buttonSave_MKS.UseVisualStyleBackColor = false;
            buttonSave_MKS.Click += this.buttonSave_MKS_Click;
            // 
            // buttonHelp_MKS
            // 
            buttonHelp_MKS.BackColor = Color.Navy;
            buttonHelp_MKS.ForeColor = SystemColors.Control;
            buttonHelp_MKS.Location = new Point(12, 209);
            buttonHelp_MKS.Name = "buttonHelp_MKS";
            buttonHelp_MKS.Size = new Size(83, 60);
            buttonHelp_MKS.TabIndex = 4;
            buttonHelp_MKS.Text = "Справка";
            buttonHelp_MKS.UseVisualStyleBackColor = false;
            buttonHelp_MKS.Click += this.buttonHelp_MKS_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBoxResult_MKS);
            groupBox3.Location = new Point(12, 291);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(200, 147);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод";
            // 
            // textBoxResult_MKS
            // 
            textBoxResult_MKS.Location = new Point(0, 22);
            textBoxResult_MKS.Multiline = true;
            textBoxResult_MKS.Name = "textBoxResult_MKS";
            textBoxResult_MKS.ReadOnly = true;
            textBoxResult_MKS.ScrollBars = ScrollBars.Vertical;
            textBoxResult_MKS.Size = new Size(100, 23);
            textBoxResult_MKS.TabIndex = 0;
            // 
            // chartFunction_MKS
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction_MKS.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction_MKS.Legends.Add(legend1);
            chartFunction_MKS.Location = new Point(484, 12);
            chartFunction_MKS.Name = "chartFunction_MKS";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_MKS.Series.Add(series1);
            chartFunction_MKS.Size = new Size(458, 426);
            chartFunction_MKS.TabIndex = 6;
            chartFunction_MKS.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(954, 450);
            Controls.Add(chartFunction_MKS);
            Controls.Add(groupBox3);
            Controls.Add(buttonHelp_MKS);
            Controls.Add(buttonSave_MKS);
            Controls.Add(buttonDone_MKS);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormMain";
            Text = "1. Спринт 6 | Таск 4 | Вариант 18 | Мишагина К. С.";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MKS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBoxStop_MKS;
        private TextBox textBoxStart_MKS;
        private Button buttonDone_MKS;
        private Button buttonSave_MKS;
        private Button buttonHelp_MKS;
        private GroupBox groupBox3;
        private TextBox textBoxResult_MKS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_MKS;
    }
}
