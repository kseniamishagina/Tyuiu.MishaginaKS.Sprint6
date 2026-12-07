using System;
using System.Windows.Forms;
using Tyuiu.MishaginaKS.Sprint6.Task0.V30.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task0.V30;

public partial class FormMain : Form
{
    public FormMain()
    {
        InitializeComponent();
    }

    private void buttonDone_MKS_Click(object sender, EventArgs e)
    {
        DataService ds = new DataService();
        try
        {
            int x = Convert.ToInt32(textBoxVarX_MKS.Text);
            textBoxResult_MKS.Text = Convert.ToString(ds.Calculate(x));
        }
        catch
        {
            MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonHelp_MKS_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 0 выполнила студентка группы АСОиУб-26-1 Мишагина К. С.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void groupBox2_Enter(object sender, EventArgs e)
    {

    }

    private void pictureBox1_Click(object sender, EventArgs e)
    {

    }

    private void FormMain_Load(object sender, EventArgs e)
    {

    }
}

