using System;
using System.Windows.Forms;
using Tyuiu.BochantsevAV.Sprint6.Task5.V18.Lib;

namespace Tyuiu.BochantsevAV.Sprint6.Task5.V18
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        string path = @"C:\Users\bocha\Downloads\InPutDataFileTask5V18.txt";

        private void buttonDone_BAV_Click(object sender, EventArgs e)
        {
            dataGridViewNums_BAV.ColumnCount = 2;
            dataGridViewNums_BAV.Columns[0].Width = 40;
            dataGridViewNums_BAV.Columns[1].Width = 70;

            this.chartDiag_BAV.ChartAreas[0].AxisX.Title = "Ось X";
            this.chartDiag_BAV.ChartAreas[0].AxisY.Title = "Ось Y";

            chartDiag_BAV.Series[0].Points.Clear();
            dataGridViewNums_BAV.Rows.Clear();

            double[] numsMass = ds.LoadFromDataFile(path);

            for (int i = 0; i < numsMass.Length; i++)
            {
                dataGridViewNums_BAV.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                chartDiag_BAV.Series[0].Points.AddXY(i, numsMass[i]);
            }
        }

        private void buttonOpenFile_BAV_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }

        private void buttonHelp_BAV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы ИИПб-26-1 Бочанцев А. В.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
