namespace _43050221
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox3 = new TextBox();
            button1 = new Button();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("新細明體", 15F, FontStyle.Regular, GraphicsUnit.Point, 136);
            label1.Location = new Point(27, 23);
            label1.Name = "label1";
            label1.Size = new Size(109, 20);
            label1.TabIndex = 0;
            label1.Text = "商品單價：\n";
            label1.Click += label1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(142, 20);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(142, 63);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("新細明體", 15F, FontStyle.Regular, GraphicsUnit.Point, 136);
            label2.Location = new Point(27, 62);
            label2.Name = "label2";
            label2.Size = new Size(109, 20);
            label2.TabIndex = 4;
            label2.Text = "商品數量：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("新細明體", 15F, FontStyle.Regular, GraphicsUnit.Point, 136);
            label3.Location = new Point(27, 103);
            label3.Name = "label3";
            label3.Size = new Size(109, 20);
            label3.TabIndex = 5;
            label3.Text = "客人付款：";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("新細明體", 15F, FontStyle.Regular, GraphicsUnit.Point, 136);
            label4.Location = new Point(27, 231);
            label4.Name = "label4";
            label4.Size = new Size(149, 20);
            label4.TabIndex = 6;
            label4.Text = "結帳與找零明細";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(142, 104);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 7;
            // 
            // button1
            // 
            button1.Font = new Font("新細明體", 15F, FontStyle.Regular, GraphicsUnit.Point, 136);
            button1.Location = new Point(27, 179);
            button1.Name = "button1";
            button1.Size = new Size(109, 36);
            button1.TabIndex = 8;
            button1.Text = "計算找零";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("新細明體", 15F, FontStyle.Regular, GraphicsUnit.Point, 136);
            label5.Location = new Point(27, 146);
            label5.Name = "label5";
            label5.Size = new Size(109, 20);
            label5.TabIndex = 9;
            label5.Text = "商品總價：\n";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("新細明體", 15F, FontStyle.Regular, GraphicsUnit.Point, 136);
            label6.Location = new Point(142, 146);
            label6.Name = "label6";
            label6.Size = new Size(0, 20);
            label6.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(315, 420);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(button1);
            Controls.Add(textBox3);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox3;
        private Button button1;
        private Label label5;
        private Label label6;
    }
}
