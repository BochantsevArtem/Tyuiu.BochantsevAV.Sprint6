using System;
using System.Globalization;
using System.Windows.Forms;
using Tyuiu.BochantsevAV.Sprint6.Task0.V11.Lib;
namespace Tyuiu.BochantsevAV.Sprint6.Task0.V11
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void labelX_BAV_Click(object sender, EventArgs e)
        {
        }

        private void textBoxResult_BAV_TextChanged(object sender, EventArgs e)
        {
        }
        private void buttonCalculate_BAV_Click(object sender, EventArgs e)
        {
            try
            {
                int x = Convert.ToInt32(textBoxX_BAV.Text);

                DataService ds = new DataService();

                double result = ds.Calculate(x);

                textBoxResult_BAV.Text = result.ToString(
                    "F3",
                    CultureInfo.GetCultureInfo("ru-RU"));

            }
            catch
            {
                MessageBox.Show(
                    "Введите целое число!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}