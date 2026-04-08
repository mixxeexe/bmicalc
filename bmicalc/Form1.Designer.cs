namespace bmicalc
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            wynikbmibl = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            bmiProgress = new ProgressBar();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 0;
            label1.Text = "Wzrost [m]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(195, 26);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 1;
            label2.Text = "Waga [Kg]";
            // 
            // wynikbmibl
            // 
            wynikbmibl.AutoSize = true;
            wynikbmibl.Location = new Point(12, 164);
            wynikbmibl.Name = "wynikbmibl";
            wynikbmibl.Size = new Size(38, 15);
            wynikbmibl.TabIndex = 2;
            wynikbmibl.Text = "label3";
            wynikbmibl.Visible = false;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 56);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(157, 56);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 4;
            // 
            // button1
            // 
            button1.Location = new Point(41, 106);
            button1.Name = "button1";
            button1.Size = new Size(179, 32);
            button1.TabIndex = 5;
            button1.Text = "Oblicz BMI";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // bmiProgress
            // 
            bmiProgress.Location = new Point(12, 202);
            bmiProgress.Name = "bmiProgress";
            bmiProgress.Size = new Size(245, 23);
            bmiProgress.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(269, 248);
            Controls.Add(bmiProgress);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(wynikbmibl);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label wynikbmibl;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
        private ProgressBar bmiProgress;
    }
}
