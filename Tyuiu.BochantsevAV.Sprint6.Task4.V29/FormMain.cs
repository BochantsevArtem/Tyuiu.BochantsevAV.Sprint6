using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.BochantsevAV.Sprint6.Task4.V29.Lib;
namespace Tyuiu.BochantsevAV.Sprint6.Task4.V29
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        private void buttonDone_BAV_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_BAV.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_BAV.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                this.chartFunction_BAV.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartFunction_BAV.ChartAreas[0].AxisY.Title = "Ось Y";

                textBoxResult_BAV.Text = "";
                chartFunction_BAV.Series[0].Points.Clear();

                for (int i = 0; i <= len - 1; i++)
                {
                    this.chartFunction_BAV.Series[0].Points.AddXY(startStep, valueArray[i]);
                    textBoxResult_BAV.AppendText(valueArray[i] + Environment.NewLine);
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_BAV_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V29.txt");
                File.WriteAllText(path, textBoxResult_BAV.Text);

                DialogResult dialogResult = MessageBox.Show("Файл " + path + " сохранен успешно!\nОткрыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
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

        private void buttonHelp_BAV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент группы ИИПб-26-1 Бочанцев А. В.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
