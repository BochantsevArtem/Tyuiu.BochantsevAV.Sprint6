namespace Tyuiu.BochantsevAV.Sprint6.Task1.V11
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
            textBoxResult_BAV = new TextBox();
            buttonCalculate_BAV = new Button();
            SuspendLayout();
            // 
            // textBoxResult_BAV
            // 
            textBoxResult_BAV.Location = new Point(464, -2);
            textBoxResult_BAV.Multiline = true;
            textBoxResult_BAV.Name = "textBoxResult_BAV";
            textBoxResult_BAV.ScrollBars = ScrollBars.Vertical;
            textBoxResult_BAV.Size = new Size(337, 452);
            textBoxResult_BAV.TabIndex = 0;
            // 
            // buttonCalculate_BAV
            // 
            buttonCalculate_BAV.Location = new Point(96, 134);
            buttonCalculate_BAV.Name = "buttonCalculate_BAV";
            buttonCalculate_BAV.Size = new Size(247, 153);
            buttonCalculate_BAV.TabIndex = 1;
            buttonCalculate_BAV.Text = "Вычислить";
            buttonCalculate_BAV.UseVisualStyleBackColor = true;
            buttonCalculate_BAV.Click += buttonCalculate_BAV_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonCalculate_BAV);
            Controls.Add(textBoxResult_BAV);
            Name = "FormMain";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxResult_BAV;
        private Button buttonCalculate_BAV;
    }
}
