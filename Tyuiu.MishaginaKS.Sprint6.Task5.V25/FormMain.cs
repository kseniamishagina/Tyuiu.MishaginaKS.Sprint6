using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Tyuiu.MishaginaKS.Sprint6.Task5.V25.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task5.V25;

public partial class FormMain : Form
{
    public FormMain()
    {
        InitializeComponent();
    }

    DataService ds = new DataService();

    // Берём системную временную папку
    string path = Path.Combine(Path.GetTempPath(), "InPutFileTask5V25.txt");

    private void CreateTempFile()
    {
        string content = "-17\n0\n12\n-14,32\n5\n7,84\n12,89\n-1,57\n3,64\n-13,26\n-8,91\n-17,77\n35\n-9\n13,83\n12,76\n8,86\n0\n-1,49\n-7";
        File.WriteAllText(path, content);
    }

    private void buttonDone_MKS_Click(object sender, EventArgs e)
    {
        // Всегда создаём свежий файл с числами перед расчётом
        CreateTempFile();

        dataGridViewNums_MKS.ColumnCount = 2;
        dataGridViewNums_MKS.Columns[0].Width = 30;
        dataGridViewNums_MKS.Columns[1].Width = 60;

        this.chartDiag_MKS.ChartAreas[0].AxisX.Title = "Ось X";
        this.chartDiag_MKS.ChartAreas[0].AxisY.Title = "Ось Y";

        chartDiag_MKS.Series[0].Points.Clear();
        dataGridViewNums_MKS.Rows.Clear();

        double[] numsMass = ds.LoadFromDataFile(path);

        for (int i = 0; i < numsMass.Length; i++)
        {
            dataGridViewNums_MKS.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
            chartDiag_MKS.Series[0].Points.AddXY(i, numsMass[i]);
        }
    }

    private void buttonOpenFile_MKS_Click(object sender, EventArgs e)
    {
        CreateTempFile();

        Process txt = new Process();
        txt.StartInfo.FileName = "notepad.exe";
        txt.StartInfo.Arguments = path;
        txt.Start();
    }

    private void buttonHelp_MKS_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 5 выполнила студентка группы АСОиУб-26-1 Мишагина К. С.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

