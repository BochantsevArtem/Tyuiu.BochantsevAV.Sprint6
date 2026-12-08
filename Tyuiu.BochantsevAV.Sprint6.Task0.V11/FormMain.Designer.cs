namespace Tyuiu.BochantsevAV.Sprint6.Task0.V11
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
            labelCondition_BAV = new Label();
            labelX_BAV = new Label();
            textBoxX_BAV = new TextBox();
            buttonCalculate_BAV = new Button();
            textBoxResult_BAV = new TextBox();
            labelResult_BAV = new Label();
            labelFormula_BAV = new Label();
            SuspendLayout();
            // 
            // labelCondition_BAV
            // 
            labelCondition_BAV.AutoSize = true;
            labelCondition_BAV.Location = new Point(27, 9);
            labelCondition_BAV.Name = "labelCondition_BAV";
            labelCondition_BAV.Size = new Size(130, 25);
            labelCondition_BAV.TabIndex = 0;
            labelCondition_BAV.Text = "Вычислить F(x)";
            // 
            // labelX_BAV
            // 
            labelX_BAV.AutoSize = true;
            labelX_BAV.Location = new Point(27, 128);
            labelX_BAV.Name = "labelX_BAV";
            labelX_BAV.Size = new Size(97, 25);
            labelX_BAV.TabIndex = 1;
            labelX_BAV.Text = "Введите X:";
            labelX_BAV.Click += labelX_BAV_Click;
            // 
            // textBoxX_BAV
            // 
            textBoxX_BAV.Location = new Point(720, 122);
            textBoxX_BAV.Name = "textBoxX_BAV";
            textBoxX_BAV.Size = new Size(118, 31);
            textBoxX_BAV.TabIndex = 2;
            textBoxX_BAV.Text = "2";
            // 
            // buttonCalculate_BAV
            // 
            buttonCalculate_BAV.Location = new Point(327, 412);
            buttonCalculate_BAV.Name = "buttonCalculate_BAV";
            buttonCalculate_BAV.Size = new Size(202, 113);
            buttonCalculate_BAV.TabIndex = 3;
            buttonCalculate_BAV.Text = "Вычислить";
            buttonCalculate_BAV.UseVisualStyleBackColor = true;
            buttonCalculate_BAV.Click += buttonCalculate_BAV_Click;
            // 
            // textBoxResult_BAV
            // 
            textBoxResult_BAV.Location = new Point(697, 328);
            textBoxResult_BAV.Name = "textBoxResult_BAV";
            textBoxResult_BAV.ReadOnly = true;
            textBoxResult_BAV.Size = new Size(141, 31);
            textBoxResult_BAV.TabIndex = 4;
            textBoxResult_BAV.TextChanged += textBoxResult_BAV_TextChanged;
            // 
            // labelResult_BAV
            // 
            labelResult_BAV.AutoSize = true;
            labelResult_BAV.Location = new Point(27, 334);
            labelResult_BAV.Name = "labelResult_BAV";
            labelResult_BAV.Size = new Size(93, 25);
            labelResult_BAV.TabIndex = 5;
            labelResult_BAV.Text = "Результат:";
            // 
            // labelFormula_BAV
            // 
            labelFormula_BAV.AutoSize = true;
            labelFormula_BAV.Font = new Font("Microsoft Sans Serif", 8.25F);
            labelFormula_BAV.Location = new Point(27, 61);
            labelFormula_BAV.Name = "labelFormula_BAV";
            labelFormula_BAV.Size = new Size(188, 20);
            labelFormula_BAV.TabIndex = 6;
            labelFormula_BAV.Text = "F(x) = 1,6x³ − 2,1x² + 7x";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(879, 537);
            Controls.Add(labelFormula_BAV);
            Controls.Add(labelResult_BAV);
            Controls.Add(textBoxResult_BAV);
            Controls.Add(buttonCalculate_BAV);
            Controls.Add(textBoxX_BAV);
            Controls.Add(labelX_BAV);
            Controls.Add(labelCondition_BAV);
            Name = "FormMain";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelCondition_BAV;
        private Label labelX_BAV;
        private TextBox textBoxX_BAV;
        private Button buttonCalculate_BAV;
        private TextBox textBoxResult_BAV;
        private Label labelResult_BAV;
        private Label labelFormula_BAV;
    }
}
