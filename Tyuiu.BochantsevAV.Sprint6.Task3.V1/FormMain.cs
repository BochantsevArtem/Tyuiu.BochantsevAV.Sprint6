using Tyuiu.BochantsevAV.Sprint6.Task3.V1.Lib;

namespace Tyuiu.BochantsevAV.Sprint6.Task3.V1
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5]
        {
            { 25, 20, 28,  2,  6 },
            { 19,  9, 18, -7, 24 },
            { 21, 16,  5, -7, -8 },
            { 30, -13, 1, -15, 2 },
            { 31,  9, -3, -9, -18 }
        };

        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            dataGridViewMatrix_BAV.ColumnCount = columns;
            dataGridViewMatrix_BAV.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrix_BAV.Columns[i].Width = 40;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix_BAV.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_BAV_Click(object sender, EventArgs e)
        {
            
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;
            int[,] mtrxCopy = (int[,])mtrx.Clone();

            int[,] resMtrx = ds.Calculate(mtrxCopy);

            dataGridViewResult_BAV.ColumnCount = columns;
            dataGridViewResult_BAV.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewResult_BAV.Columns[i].Width = 40;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewResult_BAV.Rows[i].Cells[j].Value = Convert.ToString(resMtrx[i, j]);
                }
            }
        }

        private void buttonHelp_BAV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИИПб-26-1 Бочанцев А. В.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}