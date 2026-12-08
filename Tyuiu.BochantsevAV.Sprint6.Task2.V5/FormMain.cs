using System;
using System.Windows.Forms;
using Tyuiu.BochantsevAV.Sprint6.Task2.V5.Lib;
namespace Tyuiu.BochantsevAV.Sprint6.Task2.V5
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


                this.dataGridViewFunction_BAV.Rows.Clear();


                for (int i = 0; i <= len - 1; i++)
                {
                    this.dataGridViewFunction_BAV.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));

                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_BAV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ИИПб-26-1 Бочанцев А. В.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void buttonDone_BAV_MouseEnter(object sender, EventArgs e)
        {
            buttonDone_BAV.BackColor = System.Drawing.Color.Red;
        }

        private void buttonDone_BAV_MouseLeave(object sender, EventArgs e)
        {
            buttonDone_BAV.BackColor = System.Drawing.Color.Green;
        }

        private void buttonDone_BAV_MouseDown(object sender, MouseEventArgs e)
        {
            buttonDone_BAV.BackColor = System.Drawing.Color.Blue;
        }

        private void labelStartStep_BAV_Click(object sender, EventArgs e)
        {

        }

        private void labelStopStep_BAV_Click(object sender, EventArgs e)
        {

        }

        private void groupBoxTask_BAV_Enter(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}