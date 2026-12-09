using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.BochantsevAV.Sprint6.Task6.V19.Lib;
namespace Tyuiu.BochantsevAV.Sprint6.Task6.V19
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        string openFilePath = "";
        DataService ds = new DataService();

        private void buttonOpenFile_BAV_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_BAV.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_BAV.FileName;
                textBoxIn_BAV.Text = File.ReadAllText(openFilePath);
                groupBoxOut_BAV.Text = groupBoxOut_BAV.Text + " " + openFileDialogTask_BAV.FileName;
                buttonDone_BAV.Enabled = true;
            }
        }

        private void buttonDone_BAV_Click(object sender, EventArgs e)
        {
            textBoxOut_BAV.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void buttonHelp_BAV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы ИИПб-26-1 Бочанцев А. В.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
