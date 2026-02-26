namespace zadacha3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            button1 = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(18, 19);
            button1.Name = "button1";
            button1.Size = new Size(175, 38);
            button1.TabIndex = 0;
            button1.Text = "Сгенерировать массив";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Location = new Point(18, 75);
            label1.Name = "label1";
            label1.Size = new Size(306, 169);
            label1.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(350, 262);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Подсчет четных и нечетных";
            ResumeLayout(false);
        }
    }
}
