using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.MishaginaKS.Sprint6.Task2.V11.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task2.V11;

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

            // Настройка заголовков графика
            this.chartFunction_MKS.Titles.Clear();
            this.chartFunction_MKS.Titles.Add("График функции F(x)");
            this.chartFunction_MKS.ChartAreas[0].AxisX.Title = "Ось X";
            this.chartFunction_MKS.ChartAreas[0].AxisY.Title = "Ось Y";

            // Очистка таблицы и графика перед новым расчётом
            this.dataGridViewFunction_MKS.Rows.Clear();
            this.chartFunction_MKS.Series[0].Points.Clear();

            for (int i = 0; i <= len - 1; i++)
            {
                this.dataGridViewFunction_MKS.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));
                this.chartFunction_MKS.Series[0].Points.AddXY(startStep, valueArray[i]);
                startStep++;
            }
        }
        catch
        {
            MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // При наведении мыши кнопка становится красной
    private void buttonDone_MKS_MouseEnter(object sender, EventArgs e)
    {
        buttonDone_MKS.BackColor = Color.Red;
    }

    // Когда убираем мышь — снова зелёной
    private void buttonDone_MKS_MouseLeave(object sender, EventArgs e)
    {
        buttonDone_MKS.BackColor = Color.LimeGreen;
    }

    private void buttonHelp_MKS_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 2 выполнила студентка группы АСОиУб-26-1 Мишагина К. С.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

