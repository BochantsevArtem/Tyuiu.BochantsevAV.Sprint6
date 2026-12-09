namespace Tyuiu.BochantsevAV.Sprint6.Task4.V29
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
            this.groupBoxInput_BAV = new System.Windows.Forms.GroupBox();
            this.buttonHelp_BAV = new System.Windows.Forms.Button();
            this.buttonSave_BAV = new System.Windows.Forms.Button();
            this.buttonDone_BAV = new System.Windows.Forms.Button();
            this.textBoxStopStep_BAV = new System.Windows.Forms.TextBox();
            this.labelStopStep_BAV = new System.Windows.Forms.Label();
            this.textBoxStartStep_BAV = new System.Windows.Forms.TextBox();
            this.labelStartStep_BAV = new System.Windows.Forms.Label();
            this.groupBoxOutput_BAV = new System.Windows.Forms.GroupBox();
            this.textBoxResult_BAV = new System.Windows.Forms.TextBox();
            this.groupBoxChart_BAV = new System.Windows.Forms.GroupBox();
            this.chartFunction_BAV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBoxTask_BAV.SuspendLayout();
            this.groupBoxInput_BAV.SuspendLayout();
            this.groupBoxOutput_BAV.SuspendLayout();
            this.groupBoxChart_BAV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartFunction_BAV)).BeginInit();
            this.SuspendLayout();

            this.groupBoxTask_BAV.Controls.Add(this.textBoxTask_BAV);
            this.groupBoxTask_BAV.Location = new System.Drawing.Point(12, 12);
            this.groupBoxTask_BAV.Name = "groupBoxTask_BAV";
            this.groupBoxTask_BAV.Size = new System.Drawing.Size(760, 85);
            this.groupBoxTask_BAV.TabIndex = 0;
            this.groupBoxTask_BAV.TabStop = false;
            this.groupBoxTask_BAV.Text = "Условие задачи";

            this.textBoxTask_BAV.BackColor = System.Drawing.SystemColors.Control;
            this.textBoxTask_BAV.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxTask_BAV.Location = new System.Drawing.Point(10, 20);
            this.textBoxTask_BAV.Multiline = true;
            this.textBoxTask_BAV.Name = "textBoxTask_BAV";
            this.textBoxTask_BAV.ReadOnly = true;
            this.textBoxTask_BAV.Size = new System.Drawing.Size(740, 58);
            this.textBoxTask_BAV.TabIndex = 0;
            this.textBoxTask_BAV.Text = "Написать программу, которая выводит таблицу значений функции F(x) = (2x - 3) / (cos(x) - 2x) + 5x - 6 на диапазоне [-5; 5] с шагом 1.\r\nПри делении на ноль вернуть 0. Значения округлить до двух знаков после запятой.\r\nРезультат вывести в textBox, построить график функции и сохранить в файл OutPutFileTask4V29.txt по нажатию кнопки.";

            this.groupBoxInput_BAV.Controls.Add(this.buttonHelp_BAV);
            this.groupBoxInput_BAV.Controls.Add(this.buttonSave_BAV);
            this.groupBoxInput_BAV.Controls.Add(this.buttonDone_BAV);
            this.groupBoxInput_BAV.Controls.Add(this.textBoxStopStep_BAV);
            this.groupBoxInput_BAV.Controls.Add(this.labelStopStep_BAV);
            this.groupBoxInput_BAV.Controls.Add(this.textBoxStartStep_BAV);
            this.groupBoxInput_BAV.Controls.Add(this.labelStartStep_BAV);
            this.groupBoxInput_BAV.Location = new System.Drawing.Point(12, 105);
            this.groupBoxInput_BAV.Name = "groupBoxInput_BAV";
            this.groupBoxInput_BAV.Size = new System.Drawing.Size(210, 290);
            this.groupBoxInput_BAV.TabIndex = 1;
            this.groupBoxInput_BAV.TabStop = false;
            this.groupBoxInput_BAV.Text = "Ввод данных";

            this.labelStartStep_BAV.AutoSize = true;
            this.labelStartStep_BAV.Location = new System.Drawing.Point(12, 30);
            this.labelStartStep_BAV.Name = "labelStartStep_BAV";
            this.labelStartStep_BAV.Size = new System.Drawing.Size(115, 16);
            this.labelStartStep_BAV.TabIndex = 0;
            this.labelStartStep_BAV.Text = "Начало отрезка:";

            this.textBoxStartStep_BAV.Location = new System.Drawing.Point(135, 27);
            this.textBoxStartStep_BAV.Name = "textBoxStartStep_BAV";
            this.textBoxStartStep_BAV.Size = new System.Drawing.Size(60, 22);
            this.textBoxStartStep_BAV.TabIndex = 1;
            this.textBoxStartStep_BAV.Text = "-5";

            this.labelStopStep_BAV.AutoSize = true;
            this.labelStopStep_BAV.Location = new System.Drawing.Point(12, 68);
            this.labelStopStep_BAV.Name = "labelStopStep_BAV";
            this.labelStopStep_BAV.Size = new System.Drawing.Size(110, 16);
            this.labelStopStep_BAV.TabIndex = 2;
            this.labelStopStep_BAV.Text = "Конец отрезка:";

            this.textBoxStopStep_BAV.Location = new System.Drawing.Point(135, 65);
            this.textBoxStopStep_BAV.Name = "textBoxStopStep_BAV";
            this.textBoxStopStep_BAV.Size = new System.Drawing.Size(60, 22);
            this.textBoxStopStep_BAV.TabIndex = 3;
            this.textBoxStopStep_BAV.Text = "5";

            this.buttonDone_BAV.BackColor = System.Drawing.Color.LightGreen;
            this.buttonDone_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDone_BAV.Location = new System.Drawing.Point(15, 130);
            this.buttonDone_BAV.Name = "buttonDone_BAV";
            this.buttonDone_BAV.Size = new System.Drawing.Size(180, 38);
            this.buttonDone_BAV.TabIndex = 4;
            this.buttonDone_BAV.Text = "Выполнить";
            this.buttonDone_BAV.UseVisualStyleBackColor = false;
            this.buttonDone_BAV.Click += new System.EventHandler(this.buttonDone_BAV_Click);

            this.buttonSave_BAV.BackColor = System.Drawing.Color.LightYellow;
            this.buttonSave_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSave_BAV.Location = new System.Drawing.Point(15, 180);
            this.buttonSave_BAV.Name = "buttonSave_BAV";
            this.buttonSave_BAV.Size = new System.Drawing.Size(180, 38);
            this.buttonSave_BAV.TabIndex = 5;
            this.buttonSave_BAV.Text = "Сохранить в файл";
            this.buttonSave_BAV.UseVisualStyleBackColor = false;
            this.buttonSave_BAV.Click += new System.EventHandler(this.buttonSave_BAV_Click);

            this.buttonHelp_BAV.BackColor = System.Drawing.Color.LightBlue;
            this.buttonHelp_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHelp_BAV.Location = new System.Drawing.Point(15, 230);
            this.buttonHelp_BAV.Name = "buttonHelp_BAV";
            this.buttonHelp_BAV.Size = new System.Drawing.Size(180, 38);
            this.buttonHelp_BAV.TabIndex = 6;
            this.buttonHelp_BAV.Text = "Справка";
            this.buttonHelp_BAV.UseVisualStyleBackColor = false;
            this.buttonHelp_BAV.Click += new System.EventHandler(this.buttonHelp_BAV_Click);

            this.groupBoxOutput_BAV.Controls.Add(this.textBoxResult_BAV);
            this.groupBoxOutput_BAV.Location = new System.Drawing.Point(230, 105);
            this.groupBoxOutput_BAV.Name = "groupBoxOutput_BAV";
            this.groupBoxOutput_BAV.Size = new System.Drawing.Size(150, 290);
            this.groupBoxOutput_BAV.TabIndex = 2;
            this.groupBoxOutput_BAV.TabStop = false;
            this.groupBoxOutput_BAV.Text = "Вывод значений";

            this.textBoxResult_BAV.Location = new System.Drawing.Point(10, 22);
            this.textBoxResult_BAV.Multiline = true;
            this.textBoxResult_BAV.Name = "textBoxResult_BAV";
            this.textBoxResult_BAV.ReadOnly = true;
            this.textBoxResult_BAV.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult_BAV.Size = new System.Drawing.Size(130, 256);
            this.textBoxResult_BAV.TabIndex = 0;

            this.groupBoxChart_BAV.Controls.Add(this.chartFunction_BAV);
            this.groupBoxChart_BAV.Location = new System.Drawing.Point(388, 105);
            this.groupBoxChart_BAV.Name = "groupBoxChart_BAV";
            this.groupBoxChart_BAV.Size = new System.Drawing.Size(384, 290);
            this.groupBoxChart_BAV.TabIndex = 3;
            this.groupBoxChart_BAV.TabStop = false;
            this.groupBoxChart_BAV.Text = "График функции";
            // 
            // chartFunction_BAV
            // 
            chartArea1.Name = "ChartArea1";
            this.chartFunction_BAV.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            this.chartFunction_BAV.Legends.Add(legend1);
            this.chartFunction_BAV.Location = new System.Drawing.Point(10, 22);
            this.chartFunction_BAV.Name = "chartFunction_BAV";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartFunction_BAV.Series.Add(series1);
            this.chartFunction_BAV.Size = new System.Drawing.Size(364, 256);
            this.chartFunction_BAV.TabIndex = 0;
            this.chartFunction_BAV.Text = "chart1";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 408);
            this.Controls.Add(this.groupBoxChart_BAV);
            this.Controls.Add(this.groupBoxOutput_BAV);
            this.Controls.Add(this.groupBoxInput_BAV);
            this.Controls.Add(this.groupBoxTask_BAV);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 4 | Вариант 29 | Бочанцев А. В.";
            this.groupBoxTask_BAV.ResumeLayout(false);
            this.groupBoxTask_BAV.PerformLayout();
            this.groupBoxInput_BAV.ResumeLayout(false);
            this.groupBoxInput_BAV.PerformLayout();
            this.groupBoxOutput_BAV.ResumeLayout(false);
            this.groupBoxOutput_BAV.PerformLayout();
            this.groupBoxChart_BAV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartFunction_BAV)).EndInit();
            this.ResumeLayout(false);
        }

            private System.Windows.Forms.GroupBox groupBoxTask_BAV;
        private System.Windows.Forms.TextBox textBoxTask_BAV;
        private System.Windows.Forms.GroupBox groupBoxInput_BAV;
        private System.Windows.Forms.Label labelStartStep_BAV;
        private System.Windows.Forms.TextBox textBoxStartStep_BAV;
        private System.Windows.Forms.Label labelStopStep_BAV;
        private System.Windows.Forms.TextBox textBoxStopStep_BAV;
        private System.Windows.Forms.Button buttonDone_BAV;
        private System.Windows.Forms.Button buttonSave_BAV;
        private System.Windows.Forms.Button buttonHelp_BAV;
        private System.Windows.Forms.GroupBox groupBoxOutput_BAV;
        private System.Windows.Forms.TextBox textBoxResult_BAV;
        private System.Windows.Forms.GroupBox groupBoxChart_BAV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_BAV;
    }
    
}