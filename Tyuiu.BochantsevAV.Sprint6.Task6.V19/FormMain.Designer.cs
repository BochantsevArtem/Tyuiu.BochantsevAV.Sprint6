namespace Tyuiu.BochantsevAV.Sprint6.Task6.V19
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
            this.textBoxIn_BAV = new System.Windows.Forms.TextBox();
            this.groupBoxOut_BAV = new System.Windows.Forms.GroupBox();
            this.textBoxOut_BAV = new System.Windows.Forms.TextBox();
            this.buttonOpenFile_BAV = new System.Windows.Forms.Button();
            this.buttonDone_BAV = new System.Windows.Forms.Button();
            this.buttonHelp_BAV = new System.Windows.Forms.Button();
            this.openFileDialogTask_BAV = new System.Windows.Forms.OpenFileDialog();
            this.groupBoxTask_BAV.SuspendLayout();
            this.groupBoxIn_BAV.SuspendLayout();
            this.groupBoxOut_BAV.SuspendLayout();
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
            this.textBoxTask_BAV.Text = "Дан файл InPutFileTask6V19.txt. Загрузить файл в textBoxIn через openFileDialog.\r\nВывести слова, в которых встречается буква l, в результирующую строку и вывести её в textBoxOut.";
            // 
            // groupBoxIn_BAV
            // 
            this.groupBoxIn_BAV.Controls.Add(this.textBoxIn_BAV);
            this.groupBoxIn_BAV.Location = new System.Drawing.Point(12, 95);
            this.groupBoxIn_BAV.Name = "groupBoxIn_BAV";
            this.groupBoxIn_BAV.Size = new System.Drawing.Size(372, 260);
            this.groupBoxIn_BAV.TabIndex = 1;
            this.groupBoxIn_BAV.TabStop = false;
            this.groupBoxIn_BAV.Text = "Ввод (исходный файл)";
            // 
            // textBoxIn_BAV
            // 
            this.textBoxIn_BAV.Location = new System.Drawing.Point(10, 22);
            this.textBoxIn_BAV.Multiline = true;
            this.textBoxIn_BAV.Name = "textBoxIn_BAV";
            this.textBoxIn_BAV.ReadOnly = true;
            this.textBoxIn_BAV.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxIn_BAV.Size = new System.Drawing.Size(352, 226);
            this.textBoxIn_BAV.TabIndex = 0;
            // 
            // groupBoxOut_BAV
            // 
            this.groupBoxOut_BAV.Controls.Add(this.textBoxOut_BAV);
            this.groupBoxOut_BAV.Location = new System.Drawing.Point(400, 95);
            this.groupBoxOut_BAV.Name = "groupBoxOut_BAV";
            this.groupBoxOut_BAV.Size = new System.Drawing.Size(372, 260);
            this.groupBoxOut_BAV.TabIndex = 2;
            this.groupBoxOut_BAV.TabStop = false;
            this.groupBoxOut_BAV.Text = "Вывод:";
            // 
            // textBoxOut_BAV
            // 
            this.textBoxOut_BAV.Location = new System.Drawing.Point(10, 22);
            this.textBoxOut_BAV.Multiline = true;
            this.textBoxOut_BAV.Name = "textBoxOut_BAV";
            this.textBoxOut_BAV.ReadOnly = true;
            this.textBoxOut_BAV.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxOut_BAV.Size = new System.Drawing.Size(352, 226);
            this.textBoxOut_BAV.TabIndex = 0;
            // 
            // buttonOpenFile_BAV
            // 
            this.buttonOpenFile_BAV.BackColor = System.Drawing.Color.LightYellow;
            this.buttonOpenFile_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonOpenFile_BAV.Location = new System.Drawing.Point(12, 368);
            this.buttonOpenFile_BAV.Name = "buttonOpenFile_BAV";
            this.buttonOpenFile_BAV.Size = new System.Drawing.Size(240, 38);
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
            this.buttonDone_BAV.Location = new System.Drawing.Point(272, 368);
            this.buttonDone_BAV.Name = "buttonDone_BAV";
            this.buttonDone_BAV.Size = new System.Drawing.Size(240, 38);
            this.buttonDone_BAV.TabIndex = 4;
            this.buttonDone_BAV.Text = "Выполнить";
            this.buttonDone_BAV.UseVisualStyleBackColor = false;
            this.buttonDone_BAV.Click += new System.EventHandler(this.buttonDone_BAV_Click);
            // 
            // buttonHelp_BAV
            // 
            this.buttonHelp_BAV.BackColor = System.Drawing.Color.LightBlue;
            this.buttonHelp_BAV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHelp_BAV.Location = new System.Drawing.Point(532, 368);
            this.buttonHelp_BAV.Name = "buttonHelp_BAV";
            this.buttonHelp_BAV.Size = new System.Drawing.Size(240, 38);
            this.buttonHelp_BAV.TabIndex = 5;
            this.buttonHelp_BAV.Text = "Справка";
            this.buttonHelp_BAV.UseVisualStyleBackColor = false;
            this.buttonHelp_BAV.Click += new System.EventHandler(this.buttonHelp_BAV_Click);
            // 
            // openFileDialogTask_BAV
            // 
            this.openFileDialogTask_BAV.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            this.openFileDialogTask_BAV.Title = "Выберите файл InPutFileTask6V19.txt";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 418);
            this.Controls.Add(this.buttonHelp_BAV);
            this.Controls.Add(this.buttonDone_BAV);
            this.Controls.Add(this.buttonOpenFile_BAV);
            this.Controls.Add(this.groupBoxOut_BAV);
            this.Controls.Add(this.groupBoxIn_BAV);
            this.Controls.Add(this.groupBoxTask_BAV);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 6 | Вариант 19 | Бочанцев А. В.";
            this.groupBoxTask_BAV.ResumeLayout(false);
            this.groupBoxTask_BAV.PerformLayout();
            this.groupBoxIn_BAV.ResumeLayout(false);
            this.groupBoxIn_BAV.PerformLayout();
            this.groupBoxOut_BAV.ResumeLayout(false);
            this.groupBoxOut_BAV.PerformLayout();
            this.ResumeLayout(false);
        }



        private System.Windows.Forms.GroupBox groupBoxTask_BAV;
        private System.Windows.Forms.TextBox textBoxTask_BAV;
        private System.Windows.Forms.GroupBox groupBoxIn_BAV;
        private System.Windows.Forms.TextBox textBoxIn_BAV;
        private System.Windows.Forms.GroupBox groupBoxOut_BAV;
        private System.Windows.Forms.TextBox textBoxOut_BAV;
        private System.Windows.Forms.Button buttonOpenFile_BAV;
        private System.Windows.Forms.Button buttonDone_BAV;
        private System.Windows.Forms.Button buttonHelp_BAV;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask_BAV;
    }
}
