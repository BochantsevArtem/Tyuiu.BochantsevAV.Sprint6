namespace Tyuiu.BochantsevAV.Sprint6.Task7.V1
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
            this.groupBoxTask_BAV = new System.Windows.Forms.GroupBox();
            this.textBoxTask_BAV = new System.Windows.Forms.TextBox();
            this.groupBoxIn_BAV = new System.Windows.Forms.GroupBox();
            this.dataGridViewIn_BAV = new System.Windows.Forms.DataGridView();
            this.groupBoxOut_BAV = new System.Windows.Forms.GroupBox();
            this.dataGridViewOut_BAV = new System.Windows.Forms.DataGridView();
            this.buttonOpenFile_BAV = new System.Windows.Forms.Button();
            this.buttonDone_BAV = new System.Windows.Forms.Button();
            this.buttonSaveFile_BAV = new System.Windows.Forms.Button();
            this.buttonHelp_BAV = new System.Windows.Forms.Button();
            this.openFileDialogTask_BAV = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialogMatrix_BAV = new System.Windows.Forms.SaveFileDialog();
            this.groupBoxTask_BAV.SuspendLayout();
            this.groupBoxIn_BAV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn_BAV)).BeginInit();
            this.groupBoxOut_BAV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut_BAV)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxTask_BAV
            // 
            this.groupBoxTask_BAV.Controls.Add(this.textBoxTask_BAV);
            this.groupBoxTask_BAV.Location = new System.Drawing.Point(12, 12);
            this.groupBoxTask_BAV.Name = "groupBoxTask_BAV";
            this.groupBoxTask_BAV.Size = new System.Drawing.Size(780, 75);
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
            this.textBoxTask_BAV.Size = new System.Drawing.Size(760, 48);
            this.textBoxTask_BAV.TabIndex = 0;
            this.textBoxTask_BAV.Text = "Дан файл InPutFileTask7V1.csv, в котором хранится матрица целочисленных значений. Загрузить файл через openFileDialog в dataGridViewIn.\r\nИзменить во втором столбце отрицательные значения на 1. Результат вывести в dataGridViewOut и сохранить в файл OutPutFileTask7.csv через saveFileDialog.";
            // 
            // groupBoxIn_BAV
            // 
            this.groupBoxIn_BAV.Controls.Add(this.dataGridViewIn_BAV);
            this.groupBoxIn_BAV.Location = new System.Drawing.Point(12, 95);
            this.groupBoxIn_BAV.Name = "groupBoxIn_BAV";
            this.groupBoxIn_BAV.Size = new System.Drawing.Size(382, 285);
            this.groupBoxIn_BAV.TabIndex = 1;
            this.groupBoxIn_BAV.TabStop = false;
            this.groupBoxIn_BAV.Text = "Ввод (исходная матрица)";
            // 
            // dataGridViewIn_BAV
            // 
            this.dataGridViewIn_BAV.AllowUserToAddRows = false;
            this.dataGridViewIn_BAV.AllowUserToDeleteRows = false;
            this.dataGridViewIn_BAV.ColumnHeadersVisible = false;
            this.dataGridViewIn_BAV.Location = new System.Drawing.Point(10, 22);
            this.dataGridViewIn_BAV.Name = "dataGridViewIn_BAV";
            this.dataGridViewIn_BAV.ReadOnly = true;
            this.dataGridViewIn_BAV.RowHeadersVisible = false;
            this.dataGridViewIn_BAV.Size = new System.Drawing.Size(362, 250);
            this.dataGridViewIn_BAV.TabIndex = 0;
            // 
            // groupBoxOut_BAV
            // 
            this.groupBoxOut_BAV.Controls.Add(this.dataGridViewOut_BAV);
            this.groupBoxOut_BAV.Location = new System.Drawing.Point(410, 95);
            this.groupBoxOut_BAV.Name = "groupBoxOut_BAV";
            this.groupBoxOut_BAV.Size = new System.Drawing.Size(382, 285);
            this.groupBoxOut_BAV.TabIndex = 2;
            this.groupBoxOut_BAV.TabStop = false;
            this.groupBoxOut_BAV.Text = "Вывод (результат)";
            // 
            // dataGridViewOut_BAV
            // 
            this.dataGridViewOut_BAV.AllowUserToAddRows = false;
            this.dataGridViewOut_BAV.AllowUserToDeleteRows = false;
            this.dataGridViewOut_BAV.ColumnHeadersVisible = false;
            this.dataGridViewOut_BAV.Location = new System.Drawing.Point(10, 22);
            this.dataGridViewOut_BAV.Name = "dataGridViewOut_BAV";
            this.dataGridViewOut_BAV.ReadOnly = true;
            this.dataGridViewOut_BAV.RowHeadersVisible = false;
            this.dataGridViewOut_BAV.Size = new System.Drawing.Size(362, 250);
            this.dataGridViewOut_BAV.TabIndex = 0;
            // 
            // buttonOpenFile_BAV
            // 
            this.buttonOpenFile_BAV.BackColor = System.Drawing.Color.LightYellow;
            this.buttonOpenFile_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonOpenFile_BAV.Location = new System.Drawing.Point(12, 392);
            this.buttonOpenFile_BAV.Name = "buttonOpenFile_BAV";
            this.buttonOpenFile_BAV.Size = new System.Drawing.Size(185, 38);
            this.buttonOpenFile_BAV.TabIndex = 3;
            this.buttonOpenFile_BAV.Text = "Открыть файл";
            this.buttonOpenFile_BAV.UseVisualStyleBackColor = false;
            this.buttonOpenFile_BAV.Click += new System.EventHandler(this.buttonOpenFile_BAV_Click);
            // 
            // buttonDone_BAV
            // 
            this.buttonDone_BAV.BackColor = System.Drawing.Color.LightGreen;
            this.buttonDone_BAV.Enabled = false;
            this.buttonDone_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDone_BAV.Location = new System.Drawing.Point(210, 392);
            this.buttonDone_BAV.Name = "buttonDone_BAV";
            this.buttonDone_BAV.Size = new System.Drawing.Size(185, 38);
            this.buttonDone_BAV.TabIndex = 4;
            this.buttonDone_BAV.Text = "Выполнить";
            this.buttonDone_BAV.UseVisualStyleBackColor = false;
            this.buttonDone_BAV.Click += new System.EventHandler(this.buttonDone_BAV_Click);
            // 
            // buttonSaveFile_BAV
            // 
            this.buttonSaveFile_BAV.BackColor = System.Drawing.Color.LightCoral;
            this.buttonSaveFile_BAV.Enabled = false;
            this.buttonSaveFile_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSaveFile_BAV.Location = new System.Drawing.Point(410, 392);
            this.buttonSaveFile_BAV.Name = "buttonSaveFile_BAV";
            this.buttonSaveFile_BAV.Size = new System.Drawing.Size(185, 38);
            this.buttonSaveFile_BAV.TabIndex = 5;
            this.buttonSaveFile_BAV.Text = "Сохранить в файл";
            this.buttonSaveFile_BAV.UseVisualStyleBackColor = false;
            this.buttonSaveFile_BAV.Click += new System.EventHandler(this.buttonSaveFile_BAV_Click);
            // 
            // buttonHelp_BAV
            // 
            this.buttonHelp_BAV.BackColor = System.Drawing.Color.LightBlue;
            this.buttonHelp_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHelp_BAV.Location = new System.Drawing.Point(607, 392);
            this.buttonHelp_BAV.Name = "buttonHelp_BAV";
            this.buttonHelp_BAV.Size = new System.Drawing.Size(185, 38);
            this.buttonHelp_BAV.TabIndex = 6;
            this.buttonHelp_BAV.Text = "Справка";
            this.buttonHelp_BAV.UseVisualStyleBackColor = false;
            this.buttonHelp_BAV.Click += new System.EventHandler(this.buttonHelp_BAV_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 442);
            this.Controls.Add(this.buttonHelp_BAV);
            this.Controls.Add(this.buttonSaveFile_BAV);
            this.Controls.Add(this.buttonDone_BAV);
            this.Controls.Add(this.buttonOpenFile_BAV);
            this.Controls.Add(this.groupBoxOut_BAV);
            this.Controls.Add(this.groupBoxIn_BAV);
            this.Controls.Add(this.groupBoxTask_BAV);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 7 | Вариант 1 | Бочанцев А. В.";
            this.groupBoxTask_BAV.ResumeLayout(false);
            this.groupBoxTask_BAV.PerformLayout();
            this.groupBoxIn_BAV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn_BAV)).EndInit();
            this.groupBoxOut_BAV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut_BAV)).EndInit();
            this.ResumeLayout(false);
        }



        private System.Windows.Forms.GroupBox groupBoxTask_BAV;
        private System.Windows.Forms.TextBox textBoxTask_BAV;
        private System.Windows.Forms.GroupBox groupBoxIn_BAV;
        private System.Windows.Forms.DataGridView dataGridViewIn_BAV;
        private System.Windows.Forms.GroupBox groupBoxOut_BAV;
        private System.Windows.Forms.DataGridView dataGridViewOut_BAV;
        private System.Windows.Forms.Button buttonOpenFile_BAV;
        private System.Windows.Forms.Button buttonDone_BAV;
        private System.Windows.Forms.Button buttonSaveFile_BAV;
        private System.Windows.Forms.Button buttonHelp_BAV;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask_BAV;
        private System.Windows.Forms.SaveFileDialog saveFileDialogMatrix_BAV;
    }
}
    
