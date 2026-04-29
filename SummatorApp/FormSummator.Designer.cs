namespace SummatorApp
{
    partial class FormSummator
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
            textBoxNum1 = new TextBox();
            textBoxNum2 = new TextBox();
            textBoxSum = new TextBox();
            labelPlus = new Label();
            labelEqual = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // textBoxNum1
            // 
            textBoxNum1.Location = new Point(174, 185);
            textBoxNum1.Name = "textBoxNum1";
            textBoxNum1.Size = new Size(100, 23);
            textBoxNum1.TabIndex = 0;
            // 
            // textBoxNum2
            // 
            textBoxNum2.Location = new Point(324, 185);
            textBoxNum2.Name = "textBoxNum2";
            textBoxNum2.Size = new Size(100, 23);
            textBoxNum2.TabIndex = 1;
            // 
            // textBoxSum
            // 
            textBoxSum.Location = new Point(474, 188);
            textBoxSum.Name = "textBoxSum";
            textBoxSum.Size = new Size(100, 23);
            textBoxSum.TabIndex = 2;
            // 
            // labelPlus
            // 
            labelPlus.AutoSize = true;
            labelPlus.Location = new Point(280, 188);
            labelPlus.Name = "labelPlus";
            labelPlus.Size = new Size(15, 15);
            labelPlus.TabIndex = 3;
            labelPlus.Text = "+";
            // 
            // labelEqual
            // 
            labelEqual.AutoSize = true;
            labelEqual.Location = new Point(430, 190);
            labelEqual.Name = "labelEqual";
            labelEqual.Size = new Size(15, 15);
            labelEqual.TabIndex = 4;
            labelEqual.Text = "=";
            // 
            // button1
            // 
            button1.Location = new Point(220, 235);
            button1.Name = "button1";
            button1.Size = new Size(309, 23);
            button1.TabIndex = 5;
            button1.Text = "Calculate";
            button1.UseVisualStyleBackColor = true;
            button1.Click += buttonCalculate_Click;
            // 
            // FormSummator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(labelEqual);
            Controls.Add(labelPlus);
            Controls.Add(textBoxSum);
            Controls.Add(textBoxNum2);
            Controls.Add(textBoxNum1);
            Name = "FormSummator";
            Text = "Summator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxNum1;
        private TextBox textBoxNum2;
        private TextBox textBoxSum;
        private Label labelPlus;
        private Label labelEqual;
        private Button button1;
    }
}
