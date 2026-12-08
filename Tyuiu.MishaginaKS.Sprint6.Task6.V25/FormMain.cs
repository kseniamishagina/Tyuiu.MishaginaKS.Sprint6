using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.MishaginaKS.Sprint6.Task6.V25.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.Task6.V25;

public partial class FormMain : Form
{
    public FormMain()
    {
        InitializeComponent();
    }

    string openFilePath;
    DataService ds = new DataService();

    private void buttonOpenFile_MKS_Click(object sender, EventArgs e)
    {
        openFileDialogTask_MKS.ShowDialog();
        openFilePath = openFileDialogTask_MKS.FileName;

        if (!string.IsNullOrEmpty(openFilePath))
        {
            textBoxIn_MKS.Text = File.ReadAllText(openFilePath);
            buttonDone_MKS.Enabled = true;
        }
    }

    private void buttonDone_MKS_Click(object sender, EventArgs e)
    {
        textBoxOut_MKS.Text = ds.CollectTextFromFile(openFilePath);
    }

    private void buttonHelp_MKS_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 6 выполнила студентка группы АСОиУб-26-1 Мишагина К. С.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
