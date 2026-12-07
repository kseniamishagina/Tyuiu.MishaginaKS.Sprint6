using System;
using System.Windows.Forms;
using Tyuiu.MishaginaKS.Sprint6.Task1.V19.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task1.V19;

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

            string strLine;
            int len = ds.GetMassFunction(startStep, stopStep).Length;

            double[] valueArray = new double[len];
            valueArray = ds.GetMassFunction(startStep, stopStep);

            textBoxResult_MKS.Text = "";
            textBoxResult_MKS.AppendText("+----------+----------+" + Environment.NewLine);
            textBoxResult_MKS.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
            textBoxResult_MKS.AppendText("+----------+----------+" + Environment.NewLine);

            for (int i = 0; i <= len - 1; i++)
            {
                strLine = String.Format("|{0,6:d}    |  {1,6:f2}  |", startStep, valueArray[i]);
                textBoxResult_MKS.AppendText(strLine + Environment.NewLine);
                startStep++;
            }

            textBoxResult_MKS.AppendText("+----------+----------+" + Environment.NewLine);
        }
        catch
        {
            MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonHelp_MKS_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 1 выполнила студентка группы АСОиУб-26-1 Мишагина К. С.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void textBoxStop_MKS_TextChanged(object sender, EventArgs e)
    {

    }
}

