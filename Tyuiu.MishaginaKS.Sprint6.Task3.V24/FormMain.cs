using System;
using System.Windows.Forms;
using Tyuiu.MishaginaKS.Sprint6.Task3.V24.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task3.V24;

public partial class FormMain : Form
{
    public FormMain()

    {
        InitializeComponent();
    }

    DataService ds = new DataService();

    int[,] matrix = new int[5, 5] {
        { -17,  -6,  10,   5,   3 },
        { -10, -14,  10,  -7,  -3 },
        { -19,   9,   8, -17,   9 },
        { -19,  -5,  -9, -18,  14 },
        {  17,  12,  11,  12,   2 }
    };

    private void FormMain_Load(object sender, EventArgs e)
    {
        int rows = matrix.GetUpperBound(0) + 1;
        int columns = matrix.Length / rows;

        dataGridViewMatrix_MKS.ColumnCount = columns;
        dataGridViewMatrix_MKS.RowCount = rows;

        for (int i = 0; i < columns; i++)
        {
            dataGridViewMatrix_MKS.Columns[i].Width = 35;
        }

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                dataGridViewMatrix_MKS.Rows[i].Cells[j].Value = Convert.ToString(matrix[i, j]);
            }
        }
    }

    private void buttonDone_MKS_Click(object sender, EventArgs e)
    {
        int[,] resultMatrix = ds.Calculate(matrix);

        int rows = resultMatrix.GetUpperBound(0) + 1;
        int columns = resultMatrix.Length / rows;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                dataGridViewMatrix_MKS.Rows[i].Cells[j].Value = Convert.ToString(resultMatrix[i, j]);
            }
        }
    }

    private void buttonHelp_MKS_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 3 выполнила студентка группы АСОиУб-26-1 Мишагина К. С.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

