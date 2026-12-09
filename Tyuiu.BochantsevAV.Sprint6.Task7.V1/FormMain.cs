using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.BochantsevAV.Sprint6.Task7.V1.Lib;
namespace Tyuiu.BochantsevAV.Sprint6.Task7.V1
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialogTask_BAV.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            saveFileDialogMatrix_BAV.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
        }
        static int rows;
        static int colums;
        static string openFilePath = "";

        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            colums = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, colums];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');
                for (int c = 0; c < colums; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(line_r[c]);
                }
            }
            return arrayValues;
        }

        private void buttonOpenFile_BAV_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_BAV.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_BAV.FileName;

                int[,] arrayValues = LoadFromFileData(openFilePath);

                dataGridViewIn_BAV.ColumnCount = colums;
                dataGridViewIn_BAV.RowCount = rows;
                dataGridViewOut_BAV.ColumnCount = colums;
                dataGridViewOut_BAV.RowCount = rows;

                for (int i = 0; i < colums; i++)
                {
                    dataGridViewIn_BAV.Columns[i].Width = 35;
                    dataGridViewOut_BAV.Columns[i].Width = 35;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < colums; c++)
                    {
                        dataGridViewIn_BAV.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonDone_BAV.Enabled = true;
            }
        }

        private void buttonDone_BAV_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < colums; c++)
                {
                    dataGridViewOut_BAV.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonSaveFile_BAV.Enabled = true;
        }

        private void buttonSaveFile_BAV_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix_BAV.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix_BAV.InitialDirectory = Directory.GetCurrentDirectory();

            if (saveFileDialogMatrix_BAV.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialogMatrix_BAV.FileName;

                FileInfo fileInfo = new FileInfo(path);
                if (fileInfo.Exists)
                {
                    File.Delete(path);
                }

                string str = "";
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < colums; j++)
                    {
                        if (j != colums - 1)
                        {
                            str += dataGridViewOut_BAV.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str += dataGridViewOut_BAV.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }
            }
        }

        private void buttonHelp_BAV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы ИИПб-26-1 Бочанцев А. В.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
