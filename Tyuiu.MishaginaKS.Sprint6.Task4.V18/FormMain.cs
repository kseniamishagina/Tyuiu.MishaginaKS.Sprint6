using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Tyuiu.MishaginaKS.Sprint6.Task4.V18.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task4.V18;

public partial class FormMain : Form

{
    public FormMain()
    {
        InitializeComponent();
    }

    DataService ds = new DataService();

    private void buttonDone_MKS_Click(object sender, EventArgs e)
    {
        try
        {
            int startStep = Convert.ToInt32(textBoxStart_MKS.Text);
            int stopStep = Convert.ToInt32(textBoxStop_MKS.Text);

            int len = ds.GetMassFunction(startStep, stopStep).Length;
            double[] valueArray = new double[len];
            valueArray = ds.GetMassFunction(startStep, stopStep);

            this.chartFunction_MKS.ChartAreas[0].AxisX.Title = "Ось X";
            this.chartFunction_MKS.ChartAreas[0].AxisY.Title = "Ось Y";

            textBoxResult_MKS.Text = "";
            chartFunction_MKS.Series[0].Points.Clear();

            for (int i = 0; i <= len - 1; i++)
            {
                this.chartFunction_MKS.Series[0].Points.AddXY(startStep, valueArray[i]);
                textBoxResult_MKS.AppendText(valueArray[i] + Environment.NewLine);
                startStep++;
            }
        }
        catch
        {
            MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonSave_MKS_Click(object sender, EventArgs e)
    {
        try
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V18.txt");
            File.WriteAllText(path, textBoxResult_MKS.Text);

            DialogResult dialogResult = MessageBox.Show("Файл " + path + " сохранён успешно!\nОткрыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (dialogResult == DialogResult.Yes)
            {
                Process txt = new Process();
                txt.StartInfo.FileName = "notepad.exe";
                txt.StartInfo.Arguments = path;
                txt.Start();
            }
        }
        catch
        {
            MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonHelp_MKS_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 4 выполнила студентка группы АСОиУб-26-1 Мишагина К. С.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

