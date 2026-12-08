namespace Tyuiu.MishaginaKS.Sprint6.Task7.V5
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
            buttonOpenFile_MKS = new Button();
            buttonDone_MKS = new Button();
            buttonSaveFile_MKS = new Button();
            buttonHelp_MKS = new Button();
            groupBox1 = new GroupBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dataGridViewIn_MKS = new DataGridView();
            groupBox3 = new GroupBox();
            dataGridViewOut_MKS = new DataGridView();
            openFileDialogTask_MKS = new OpenFileDialog();
            saveFileDialogMatrix_MKS = new SaveFileDialog();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_MKS).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_MKS).BeginInit();
            SuspendLayout();
            // 
            // buttonOpenFile_MKS
            // 
            buttonOpenFile_MKS.Location = new Point(12, 12);
            buttonOpenFile_MKS.Name = "buttonOpenFile_MKS";
            buttonOpenFile_MKS.Size = new Size(106, 58);
            buttonOpenFile_MKS.TabIndex = 0;
            buttonOpenFile_MKS.Text = "Открыть";
            buttonOpenFile_MKS.UseVisualStyleBackColor = true;
            buttonOpenFile_MKS.Click += buttonOpenFile_MKS_Click;
            // 
            // buttonDone_MKS
            // 
            buttonDone_MKS.Enabled = false;
            buttonDone_MKS.Location = new Point(124, 12);
            buttonDone_MKS.Name = "buttonDone_MKS";
            buttonDone_MKS.Size = new Size(114, 58);
            buttonDone_MKS.TabIndex = 1;
            buttonDone_MKS.Text = "Выполнить";
            buttonDone_MKS.UseVisualStyleBackColor = true;
            buttonDone_MKS.Click += buttonDone_MKS_Click;
            // 
            // buttonSaveFile_MKS
            // 
            buttonSaveFile_MKS.Enabled = false;
            buttonSaveFile_MKS.Location = new Point(244, 12);
            buttonSaveFile_MKS.Name = "buttonSaveFile_MKS";
            buttonSaveFile_MKS.Size = new Size(125, 58);
            buttonSaveFile_MKS.TabIndex = 2;
            buttonSaveFile_MKS.Text = "Сохранить";
            buttonSaveFile_MKS.UseVisualStyleBackColor = true;
            buttonSaveFile_MKS.Click += buttonSaveFile_MKS_Click;
            // 
            // buttonHelp_MKS
            // 
            buttonHelp_MKS.Location = new Point(375, 12);
            buttonHelp_MKS.Name = "buttonHelp_MKS";
            buttonHelp_MKS.Size = new Size(68, 58);
            buttonHelp_MKS.TabIndex = 3;
            buttonHelp_MKS.Text = "?";
            buttonHelp_MKS.UseVisualStyleBackColor = true;
            buttonHelp_MKS.Click += buttonHelp_MKS_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 76);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(201, 106);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Size = new Size(182, 72);
            label1.TabIndex = 0;
            label1.Text = "Изменить в последнем столбце значения меньше 2 на 2. Результат вывести в объект dataGridViewOut.";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridViewIn_MKS);
            groupBox2.Location = new Point(6, 207);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 231);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод:";
            // 
            // dataGridViewIn_MKS
            // 
            dataGridViewIn_MKS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_MKS.ColumnHeadersVisible = false;
            dataGridViewIn_MKS.Location = new Point(0, 31);
            dataGridViewIn_MKS.Name = "dataGridViewIn_MKS";
            dataGridViewIn_MKS.RowHeadersVisible = false;
            dataGridViewIn_MKS.Size = new Size(194, 194);
            dataGridViewIn_MKS.TabIndex = 7;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridViewOut_MKS);
            groupBox3.Location = new Point(212, 216);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(200, 222);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод;";
            // 
            // dataGridViewOut_MKS
            // 
            dataGridViewOut_MKS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_MKS.ColumnHeadersVisible = false;
            dataGridViewOut_MKS.Location = new Point(6, 26);
            dataGridViewOut_MKS.Name = "dataGridViewOut_MKS";
            dataGridViewOut_MKS.RowHeadersVisible = false;
            dataGridViewOut_MKS.Size = new Size(188, 190);
            dataGridViewOut_MKS.TabIndex = 0;
            // 
            // openFileDialogTask_MKS
            // 
            openFileDialogTask_MKS.FileName = "openFileDialog1";
            openFileDialogTask_MKS.Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            // 
            // saveFileDialogMatrix_MKS
            // 
            saveFileDialogMatrix_MKS.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix_MKS.Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(buttonHelp_MKS);
            Controls.Add(buttonSaveFile_MKS);
            Controls.Add(buttonDone_MKS);
            Controls.Add(buttonOpenFile_MKS);
            Name = "FormMain";
            Text = "1. Спринт 6 | Таск 7 | Вариант 5 | Мишагина К. С.";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_MKS).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_MKS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonOpenFile_MKS;
        private Button buttonDone_MKS;
        private Button buttonSaveFile_MKS;
        private Button buttonHelp_MKS;
        private GroupBox groupBox1;
        private Label label1;
        private GroupBox groupBox2;
        private DataGridView dataGridViewIn_MKS;
        private GroupBox groupBox3;
        private DataGridView dataGridViewOut_MKS;
        private OpenFileDialog openFileDialogTask_MKS;
        private SaveFileDialog saveFileDialogMatrix_MKS;
    }
}
