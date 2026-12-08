using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.MishaginaKS.Sprint6.Task7.V5.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task7.V5
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        static int rows;
        static int columns;
        static string openFilePath;

        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] lineValues = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(lineValues[c]);
                }
            }
            return arrayValues;
        }

        private void buttonOpenFile_MKS_Click(object sender, EventArgs e)
        {
            openFileDialogTask_MKS.ShowDialog();
            openFilePath = openFileDialogTask_MKS.FileName;

            if (string.IsNullOrEmpty(openFilePath)) return;

            int[,] arrayValues = LoadFromFileData(openFilePath);

            dataGridViewIn_MKS.ColumnCount = columns;
            dataGridViewIn_MKS.RowCount = rows;
            dataGridViewOut_MKS.ColumnCount = columns;
            dataGridViewOut_MKS.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewIn_MKS.Columns[i].Width = 30;
                dataGridViewOut_MKS.Columns[i].Width = 30;
            }

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewIn_MKS.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonDone_MKS.Enabled = true;
        }

        private void buttonDone_MKS_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewOut_MKS.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonSaveFile_MKS.Enabled = true;
        }

        private void buttonSaveFile_MKS_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix_MKS.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix_MKS.InitialDirectory = Directory.GetCurrentDirectory();
            saveFileDialogMatrix_MKS.ShowDialog();

            string path = saveFileDialogMatrix_MKS.FileName;
            if (string.IsNullOrEmpty(path)) return;

            FileInfo fileInfo = new FileInfo(path);
            if (fileInfo.Exists)
            {
                File.Delete(path);
            }

            string str = "";
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (j != columns - 1)
                    {
                        str += dataGridViewOut_MKS.Rows[i].Cells[j].Value + ";";
                    }
                    else
                    {
                        str += dataGridViewOut_MKS.Rows[i].Cells[j].Value;
                    }
                }
                File.AppendAllText(path, str + Environment.NewLine);
                str = "";
            }
        }

        private void buttonHelp_MKS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнила студентка группы АСОиУб-26-1 Мишагина К. С.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
