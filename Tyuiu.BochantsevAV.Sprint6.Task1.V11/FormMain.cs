using System;
using System.Globalization;
using System.Text;
using Tyuiu.BochantsevAV.Sprint6.Task1.V11.Lib;
namespace Tyuiu.BochantsevAV.Sprint6.Task1.V11
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonCalculate_BAV_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();

                double[] result = ds.GetMassFunction(-5, 5);

                StringBuilder output = new StringBuilder();

                output.AppendLine("Таблица значений функции:");
                output.AppendLine("X\tF(X)");

                for (int i = 0; i < result.Length; i++)
                {
                    int x = i - 5;

                    output.AppendLine(
                        x + "\t" + result[i].ToString("F2", CultureInfo.GetCultureInfo("ru-RU"))
                    );
                }

                textBoxResult_BAV.Text = output.ToString();
            }
            catch
            {
                MessageBox.Show(
                    "Ошибка при вычислении!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

    }
}