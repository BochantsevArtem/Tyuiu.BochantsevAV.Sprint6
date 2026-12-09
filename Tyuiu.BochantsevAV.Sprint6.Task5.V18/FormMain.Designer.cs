namespace Tyuiu.BochantsevAV.Sprint6.Task5.V18
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
       

        #endregion

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.groupBoxTask_BAV = new System.Windows.Forms.GroupBox();
            this.textBoxTask_BAV = new System.Windows.Forms.TextBox();
            this.groupBoxOutput_BAV = new System.Windows.Forms.GroupBox();
            this.dataGridViewNums_BAV = new System.Windows.Forms.DataGridView();
            this.groupBoxChart_BAV = new System.Windows.Forms.GroupBox();
            this.chartDiag_BAV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.buttonDone_BAV = new System.Windows.Forms.Button();
            this.buttonOpenFile_BAV = new System.Windows.Forms.Button();
            this.buttonHelp_BAV = new System.Windows.Forms.Button();
            this.groupBoxTask_BAV.SuspendLayout();
            this.groupBoxOutput_BAV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNums_BAV)).BeginInit();
            this.groupBoxChart_BAV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDiag_BAV)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxTask_BAV
            // 
            this.groupBoxTask_BAV.Controls.Add(this.textBoxTask_BAV);
            this.groupBoxTask_BAV.Location = new System.Drawing.Point(12, 12);
            this.groupBoxTask_BAV.Name = "groupBoxTask_BAV";
            this.groupBoxTask_BAV.Size = new System.Drawing.Size(760, 75);
            this.groupBoxTask_BAV.TabIndex = 0;
            this.groupBoxTask_BAV.TabStop = false;
            this.groupBoxTask_BAV.Text = "Условие задачи";
            // 
            // textBoxTask_BAV
            // 
            this.textBoxTask_BAV.BackColor = System.Drawing.SystemColors.Control;
            this.textBoxTask_BAV.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxTask_BAV.Location = new System.Drawing.Point(10, 20);
            this.textBoxTask_BAV.Multiline = true;
            this.textBoxTask_BAV.Name = "textBoxTask_BAV";
            this.textBoxTask_BAV.ReadOnly = true;
            this.textBoxTask_BAV.Size = new System.Drawing.Size(740, 48);
            this.textBoxTask_BAV.TabIndex = 0;
            this.textBoxTask_BAV.Text = "Прочитать данные из файла InPutFileTask5V18.txt. Вывести в dataGridView все вещественные числа, округлив их до трёх знаков после запятой.\r\nПостроить диаграмму по этим значениям.";
            // 
            // groupBoxOutput_BAV
            // 
            this.groupBoxOutput_BAV.Controls.Add(this.dataGridViewNums_BAV);
            this.groupBoxOutput_BAV.Location = new System.Drawing.Point(12, 95);
            this.groupBoxOutput_BAV.Name = "groupBoxOutput_BAV";
            this.groupBoxOutput_BAV.Size = new System.Drawing.Size(210, 275);
            this.groupBoxOutput_BAV.TabIndex = 1;
            this.groupBoxOutput_BAV.TabStop = false;
            this.groupBoxOutput_BAV.Text = "Вывод данных";
            // 
            // dataGridViewNums_BAV
            // 
            this.dataGridViewNums_BAV.AllowUserToAddRows = false;
            this.dataGridViewNums_BAV.AllowUserToDeleteRows = false;
            this.dataGridViewNums_BAV.ColumnHeadersVisible = false;
            this.dataGridViewNums_BAV.Location = new System.Drawing.Point(10, 22);
            this.dataGridViewNums_BAV.Name = "dataGridViewNums_BAV";
            this.dataGridViewNums_BAV.ReadOnly = true;
            this.dataGridViewNums_BAV.RowHeadersVisible = false;
            this.dataGridViewNums_BAV.Size = new System.Drawing.Size(190, 240);
            this.dataGridViewNums_BAV.TabIndex = 0;
            // 
            // groupBoxChart_BAV
            // 
            this.groupBoxChart_BAV.Controls.Add(this.chartDiag_BAV);
            this.groupBoxChart_BAV.Location = new System.Drawing.Point(230, 95);
            this.groupBoxChart_BAV.Name = "groupBoxChart_BAV";
            this.groupBoxChart_BAV.Size = new System.Drawing.Size(542, 275);
            this.groupBoxChart_BAV.TabIndex = 2;
            this.groupBoxChart_BAV.TabStop = false;
            this.groupBoxChart_BAV.Text = "Диаграмма";
            // 
            // chartDiag_BAV
            // 
            chartArea1.Name = "ChartArea1";
            this.chartDiag_BAV.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            this.chartDiag_BAV.Legends.Add(legend1);
            this.chartDiag_BAV.Location = new System.Drawing.Point(10, 22);
            this.chartDiag_BAV.Name = "chartDiag_BAV";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartDiag_BAV.Series.Add(series1);
            this.chartDiag_BAV.Size = new System.Drawing.Size(522, 240);
            this.chartDiag_BAV.TabIndex = 0;
            this.chartDiag_BAV.Text = "chart1";
            // 
            // buttonDone_BAV
            // 
            this.buttonDone_BAV.BackColor = System.Drawing.Color.LightGreen;
            this.buttonDone_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDone_BAV.Location = new System.Drawing.Point(12, 380);
            this.buttonDone_BAV.Name = "buttonDone_BAV";
            this.buttonDone_BAV.Size = new System.Drawing.Size(210, 38);
            this.buttonDone_BAV.TabIndex = 3;
            this.buttonDone_BAV.Text = "Выполнить";
            this.buttonDone_BAV.UseVisualStyleBackColor = false;
            this.buttonDone_BAV.Click += new System.EventHandler(this.buttonDone_BAV_Click);
            // 
            // buttonOpenFile_BAV
            // 
            this.buttonOpenFile_BAV.BackColor = System.Drawing.Color.LightYellow;
            this.buttonOpenFile_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonOpenFile_BAV.Location = new System.Drawing.Point(230, 380);
            this.buttonOpenFile_BAV.Name = "buttonOpenFile_BAV";
            this.buttonOpenFile_BAV.Size = new System.Drawing.Size(265, 38);
            this.buttonOpenFile_BAV.TabIndex = 4;
            this.buttonOpenFile_BAV.Text = "Открыть файл";
            this.buttonOpenFile_BAV.UseVisualStyleBackColor = false;
            this.buttonOpenFile_BAV.Click += new System.EventHandler(this.buttonOpenFile_BAV_Click);
            // 
            // buttonHelp_BAV
            // 
            this.buttonHelp_BAV.BackColor = System.Drawing.Color.LightBlue;
            this.buttonHelp_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHelp_BAV.Location = new System.Drawing.Point(507, 380);
            this.buttonHelp_BAV.Name = "buttonHelp_BAV";
            this.buttonHelp_BAV.Size = new System.Drawing.Size(265, 38);
            this.buttonHelp_BAV.TabIndex = 5;
            this.buttonHelp_BAV.Text = "Справка";
            this.buttonHelp_BAV.UseVisualStyleBackColor = false;
            this.buttonHelp_BAV.Click += new System.EventHandler(this.buttonHelp_BAV_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 430);
            this.Controls.Add(this.buttonHelp_BAV);
            this.Controls.Add(this.buttonOpenFile_BAV);
            this.Controls.Add(this.buttonDone_BAV);
            this.Controls.Add(this.groupBoxChart_BAV);
            this.Controls.Add(this.groupBoxOutput_BAV);
            this.Controls.Add(this.groupBoxTask_BAV);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 5 | Вариант 18 | Бочанцев А. В.";
            this.groupBoxTask_BAV.ResumeLayout(false);
            this.groupBoxTask_BAV.PerformLayout();
            this.groupBoxOutput_BAV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNums_BAV)).EndInit();
            this.groupBoxChart_BAV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDiag_BAV)).EndInit();
            this.ResumeLayout(false);
        }



        private System.Windows.Forms.GroupBox groupBoxTask_BAV;
        private System.Windows.Forms.TextBox textBoxTask_BAV;
        private System.Windows.Forms.GroupBox groupBoxOutput_BAV;
        private System.Windows.Forms.DataGridView dataGridViewNums_BAV;
        private System.Windows.Forms.GroupBox groupBoxChart_BAV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiag_BAV;
        private System.Windows.Forms.Button buttonDone_BAV;
        private System.Windows.Forms.Button buttonOpenFile_BAV;
        private System.Windows.Forms.Button buttonHelp_BAV;
    }
}
