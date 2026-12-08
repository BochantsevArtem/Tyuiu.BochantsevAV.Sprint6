namespace Tyuiu.BochantsevAV.Sprint6.Task2.V5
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
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxTask_BAV = new GroupBox();
            groupBoxInput_BAV = new GroupBox();
            groupBoxOutput_BAV = new GroupBox();
            dataGridViewFunction_BAV = new DataGridView();
            ColumnX = new DataGridViewTextBoxColumn();
            ColumnY = new DataGridViewTextBoxColumn();
            labelStartStep_BAV = new Label();
            labelStopStep_BAV = new Label();
            textBoxStartStep_BAV = new TextBox();
            textBoxStopStep_BAV = new TextBox();
            buttonDone_BAV = new Button();
            buttonHelp_BAV = new Button();
            textBoxCondition_BAV = new TextBox();
            groupBoxTask_BAV.SuspendLayout();
            groupBoxOutput_BAV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_BAV).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_BAV
            // 
            groupBoxTask_BAV.Controls.Add(textBoxCondition_BAV);
            groupBoxTask_BAV.Location = new Point(206, 28);
            groupBoxTask_BAV.Name = "groupBoxTask_BAV";
            groupBoxTask_BAV.Size = new Size(1148, 116);
            groupBoxTask_BAV.TabIndex = 0;
            groupBoxTask_BAV.TabStop = false;
            groupBoxTask_BAV.Text = "Условие задачи";
            groupBoxTask_BAV.Enter += groupBoxTask_BAV_Enter;
            // 
            // groupBoxInput_BAV
            // 
            groupBoxInput_BAV.Location = new Point(206, 205);
            groupBoxInput_BAV.Name = "groupBoxInput_BAV";
            groupBoxInput_BAV.Size = new Size(390, 200);
            groupBoxInput_BAV.TabIndex = 1;
            groupBoxInput_BAV.TabStop = false;
            groupBoxInput_BAV.Text = "Ввод данных";
            // 
            // groupBoxOutput_BAV
            // 
            groupBoxOutput_BAV.Controls.Add(dataGridViewFunction_BAV);
            groupBoxOutput_BAV.Location = new Point(1030, 231);
            groupBoxOutput_BAV.Name = "groupBoxOutput_BAV";
            groupBoxOutput_BAV.Size = new Size(310, 380);
            groupBoxOutput_BAV.TabIndex = 2;
            groupBoxOutput_BAV.TabStop = false;
            groupBoxOutput_BAV.Text = "Вывод данных";
            // 
            // dataGridViewFunction_BAV
            // 
            dataGridViewFunction_BAV.AllowUserToAddRows = false;
            dataGridViewFunction_BAV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_BAV.Columns.AddRange(new DataGridViewColumn[] { ColumnX, ColumnY });
            dataGridViewFunction_BAV.Location = new Point(0, 30);
            dataGridViewFunction_BAV.Name = "dataGridViewFunction_BAV";
            dataGridViewFunction_BAV.ReadOnly = true;
            dataGridViewFunction_BAV.RowHeadersVisible = false;
            dataGridViewFunction_BAV.RowHeadersWidth = 62;
            dataGridViewFunction_BAV.Size = new Size(304, 350);
            dataGridViewFunction_BAV.TabIndex = 9;
            // 
            // ColumnX
            // 
            ColumnX.HeaderText = "X";
            ColumnX.MinimumWidth = 8;
            ColumnX.Name = "ColumnX";
            ColumnX.ReadOnly = true;
            ColumnX.Width = 150;
            // 
            // ColumnY
            // 
            ColumnY.HeaderText = "F(X)";
            ColumnY.MinimumWidth = 8;
            ColumnY.Name = "ColumnY";
            ColumnY.ReadOnly = true;
            ColumnY.Width = 150;
            // 
            // labelStartStep_BAV
            // 
            labelStartStep_BAV.AutoSize = true;
            labelStartStep_BAV.Location = new Point(206, 283);
            labelStartStep_BAV.Name = "labelStartStep_BAV";
            labelStartStep_BAV.Size = new Size(146, 25);
            labelStartStep_BAV.TabIndex = 3;
            labelStartStep_BAV.Text = "Начало отрезка:\n";
            labelStartStep_BAV.Click += labelStartStep_BAV_Click;
            // 
            // labelStopStep_BAV
            // 
            labelStopStep_BAV.AutoSize = true;
            labelStopStep_BAV.Location = new Point(206, 361);
            labelStopStep_BAV.Name = "labelStopStep_BAV";
            labelStopStep_BAV.Size = new Size(141, 25);
            labelStopStep_BAV.TabIndex = 4;
            labelStopStep_BAV.Text = " Конец отрезка:\n";
            labelStopStep_BAV.Click += labelStopStep_BAV_Click;
            // 
            // textBoxStartStep_BAV
            // 
            textBoxStartStep_BAV.Location = new Point(437, 283);
            textBoxStartStep_BAV.Name = "textBoxStartStep_BAV";
            textBoxStartStep_BAV.Size = new Size(150, 31);
            textBoxStartStep_BAV.TabIndex = 5;
            textBoxStartStep_BAV.Text = "-5\n";
            // 
            // textBoxStopStep_BAV
            // 
            textBoxStopStep_BAV.Location = new Point(437, 361);
            textBoxStopStep_BAV.Name = "textBoxStopStep_BAV";
            textBoxStopStep_BAV.Size = new Size(150, 31);
            textBoxStopStep_BAV.TabIndex = 6;
            textBoxStopStep_BAV.Text = "5\n";
            // 
            // buttonDone_BAV
            // 
            buttonDone_BAV.BackColor = Color.Lime;
            buttonDone_BAV.Location = new Point(206, 482);
            buttonDone_BAV.Name = "buttonDone_BAV";
            buttonDone_BAV.Size = new Size(151, 101);
            buttonDone_BAV.TabIndex = 7;
            buttonDone_BAV.Text = "Выполнить";
            buttonDone_BAV.UseVisualStyleBackColor = false;
            buttonDone_BAV.Click += buttonDone_BAV_Click;
            // 
            // buttonHelp_BAV
            // 
            buttonHelp_BAV.BackColor = Color.LightBlue;
            buttonHelp_BAV.Location = new Point(437, 482);
            buttonHelp_BAV.Name = "buttonHelp_BAV";
            buttonHelp_BAV.Size = new Size(150, 101);
            buttonHelp_BAV.TabIndex = 8;
            buttonHelp_BAV.Text = "Справка";
            buttonHelp_BAV.UseVisualStyleBackColor = false;
            buttonHelp_BAV.Click += buttonHelp_BAV_Click;
            // 
            // textBoxCondition_BAV
            // 
            textBoxCondition_BAV.BorderStyle = BorderStyle.None;
            textBoxCondition_BAV.Location = new Point(6, 28);
            textBoxCondition_BAV.Multiline = true;
            textBoxCondition_BAV.Name = "textBoxCondition_BAV";
            textBoxCondition_BAV.ReadOnly = true;
            textBoxCondition_BAV.Size = new Size(844, 82);
            textBoxCondition_BAV.TabIndex = 0;
            textBoxCondition_BAV.Text = resources.GetString("textBoxCondition_BAV.Text");
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1784, 718);
            Controls.Add(buttonHelp_BAV);
            Controls.Add(buttonDone_BAV);
            Controls.Add(textBoxStopStep_BAV);
            Controls.Add(textBoxStartStep_BAV);
            Controls.Add(labelStopStep_BAV);
            Controls.Add(labelStartStep_BAV);
            Controls.Add(groupBoxOutput_BAV);
            Controls.Add(groupBoxInput_BAV);
            Controls.Add(groupBoxTask_BAV);
            Name = "FormMain";
            Text = "Form1";
            groupBoxTask_BAV.ResumeLayout(false);
            groupBoxTask_BAV.PerformLayout();
            groupBoxOutput_BAV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_BAV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxTask_BAV;
        private GroupBox groupBoxInput_BAV;
        private GroupBox groupBoxOutput_BAV;
        private Label labelStartStep_BAV;
        private Label labelStopStep_BAV;
        private TextBox textBoxStartStep_BAV;
        private TextBox textBoxStopStep_BAV;
        private Button buttonDone_BAV;
        private Button buttonHelp_BAV;
        private DataGridView dataGridViewFunction_BAV;
        private DataGridViewTextBoxColumn ColumnX;
        private DataGridViewTextBoxColumn ColumnY;
        private TextBox textBoxCondition_BAV;
    }
}
