namespace Tyuiu.BochantsevAV.Sprint6.Task3.V1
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
            this.groupBoxInput_BAV = new System.Windows.Forms.GroupBox();
            this.dataGridViewMatrix_BAV = new System.Windows.Forms.DataGridView();
            this.groupBoxOutput_BAV = new System.Windows.Forms.GroupBox();
            this.dataGridViewResult_BAV = new System.Windows.Forms.DataGridView();
            this.buttonDone_BAV = new System.Windows.Forms.Button();
            this.buttonHelp_BAV = new System.Windows.Forms.Button();
            this.groupBoxTask_BAV.SuspendLayout();
            this.groupBoxInput_BAV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrix_BAV)).BeginInit();
            this.groupBoxOutput_BAV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_BAV)).BeginInit();
            this.SuspendLayout();
            
            this.groupBoxTask_BAV.Controls.Add(this.textBoxTask_BAV);
            this.groupBoxTask_BAV.Location = new System.Drawing.Point(12, 12);
            this.groupBoxTask_BAV.Name = "groupBoxTask_BAV";
            this.groupBoxTask_BAV.Size = new System.Drawing.Size(530, 80);
            this.groupBoxTask_BAV.TabIndex = 0;
            this.groupBoxTask_BAV.TabStop = false;
            this.groupBoxTask_BAV.Text = "Условие задачи";
            
            this.textBoxTask_BAV.BackColor = System.Drawing.SystemColors.Control;
            this.textBoxTask_BAV.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxTask_BAV.Location = new System.Drawing.Point(10, 22);
            this.textBoxTask_BAV.Multiline = true;
            this.textBoxTask_BAV.Name = "textBoxTask_BAV";
            this.textBoxTask_BAV.ReadOnly = true;
            this.textBoxTask_BAV.Size = new System.Drawing.Size(510, 48);
            this.textBoxTask_BAV.TabIndex = 0;
            this.textBoxTask_BAV.Text = "Дан массив 5 на 5 элементов. Выполнить сортировку по возрастанию в первом столбце.\r\nРезультат вывести в DataGridView.";
            
            this.groupBoxInput_BAV.Controls.Add(this.dataGridViewMatrix_BAV);
            this.groupBoxInput_BAV.Location = new System.Drawing.Point(12, 100);
            this.groupBoxInput_BAV.Name = "groupBoxInput_BAV";
            this.groupBoxInput_BAV.Size = new System.Drawing.Size(255, 200);
            this.groupBoxInput_BAV.TabIndex = 1;
            this.groupBoxInput_BAV.TabStop = false;
            this.groupBoxInput_BAV.Text = "Исходный массив";
            
            this.dataGridViewMatrix_BAV.AllowUserToAddRows = false;
            this.dataGridViewMatrix_BAV.AllowUserToDeleteRows = false;
            this.dataGridViewMatrix_BAV.ColumnHeadersVisible = false;
            this.dataGridViewMatrix_BAV.Location = new System.Drawing.Point(15, 25);
            this.dataGridViewMatrix_BAV.Name = "dataGridViewMatrix_BAV";
            this.dataGridViewMatrix_BAV.ReadOnly = true;
            this.dataGridViewMatrix_BAV.RowHeadersVisible = false;
            this.dataGridViewMatrix_BAV.Size = new System.Drawing.Size(225, 160);
            this.dataGridViewMatrix_BAV.TabIndex = 0;
            
            this.groupBoxOutput_BAV.Controls.Add(this.dataGridViewResult_BAV);
            this.groupBoxOutput_BAV.Location = new System.Drawing.Point(287, 100);
            this.groupBoxOutput_BAV.Name = "groupBoxOutput_BAV";
            this.groupBoxOutput_BAV.Size = new System.Drawing.Size(255, 200);
            this.groupBoxOutput_BAV.TabIndex = 2;
            this.groupBoxOutput_BAV.TabStop = false;
            this.groupBoxOutput_BAV.Text = "Результат сортировки";
           
            this.dataGridViewResult_BAV.AllowUserToAddRows = false;
            this.dataGridViewResult_BAV.AllowUserToDeleteRows = false;
            this.dataGridViewResult_BAV.ColumnHeadersVisible = false;
            this.dataGridViewResult_BAV.Location = new System.Drawing.Point(15, 25);
            this.dataGridViewResult_BAV.Name = "dataGridViewResult_BAV";
            this.dataGridViewResult_BAV.ReadOnly = true;
            this.dataGridViewResult_BAV.RowHeadersVisible = false;
            this.dataGridViewResult_BAV.Size = new System.Drawing.Size(225, 160);
            this.dataGridViewResult_BAV.TabIndex = 0;
            
            this.buttonDone_BAV.BackColor = System.Drawing.Color.LightGreen;
            this.buttonDone_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDone_BAV.Location = new System.Drawing.Point(12, 310);
            this.buttonDone_BAV.Name = "buttonDone_BAV";
            this.buttonDone_BAV.Size = new System.Drawing.Size(255, 36);
            this.buttonDone_BAV.TabIndex = 3;
            this.buttonDone_BAV.Text = "Выполнить";
            this.buttonDone_BAV.UseVisualStyleBackColor = false;
            this.buttonDone_BAV.Click += new System.EventHandler(this.buttonDone_BAV_Click);
            
            this.buttonHelp_BAV.BackColor = System.Drawing.Color.LightBlue;
            this.buttonHelp_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHelp_BAV.Location = new System.Drawing.Point(287, 310);
            this.buttonHelp_BAV.Name = "buttonHelp_BAV";
            this.buttonHelp_BAV.Size = new System.Drawing.Size(255, 36);
            this.buttonHelp_BAV.TabIndex = 4;
            this.buttonHelp_BAV.Text = "Справка";
            this.buttonHelp_BAV.UseVisualStyleBackColor = false;
            this.buttonHelp_BAV.Click += new System.EventHandler(this.buttonHelp_BAV_Click);
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(554, 358);
            this.Controls.Add(this.buttonHelp_BAV);
            this.Controls.Add(this.buttonDone_BAV);
            this.Controls.Add(this.groupBoxOutput_BAV);
            this.Controls.Add(this.groupBoxInput_BAV);
            this.Controls.Add(this.groupBoxTask_BAV);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 3 | Вариант 1 | Бочанцев А. В.";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.groupBoxTask_BAV.ResumeLayout(false);
            this.groupBoxTask_BAV.PerformLayout();
            this.groupBoxInput_BAV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrix_BAV)).EndInit();
            this.groupBoxOutput_BAV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_BAV)).EndInit();
            this.ResumeLayout(false);
        }



        private System.Windows.Forms.GroupBox groupBoxTask_BAV;
        private System.Windows.Forms.TextBox textBoxTask_BAV;
        private System.Windows.Forms.GroupBox groupBoxInput_BAV;
        private System.Windows.Forms.DataGridView dataGridViewMatrix_BAV;
        private System.Windows.Forms.GroupBox groupBoxOutput_BAV;
        private System.Windows.Forms.DataGridView dataGridViewResult_BAV;
        private System.Windows.Forms.Button buttonDone_BAV;
        private System.Windows.Forms.Button buttonHelp_BAV;
    }
}
