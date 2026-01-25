namespace seyahatOtomasyon
{
    partial class Form8
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            textBox3 = new TextBox();
            label2 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            label1 = new Label();
            button2 = new Button();
            textBox1 = new TextBox();
            label4 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.SeaShell;
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(412, 190);
            panel1.Name = "panel1";
            panel1.Size = new Size(494, 481);
            panel1.TabIndex = 14;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.Thistle;
            textBox3.Font = new Font("Cambria", 15F);
            textBox3.Location = new Point(47, 315);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(386, 43);
            textBox3.TabIndex = 18;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Cambria", 14F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(47, 279);
            label2.Name = "label2";
            label2.Size = new Size(174, 33);
            label2.TabIndex = 17;
            label2.Text = "Şifre Tekrarı:";
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.Thistle;
            textBox2.Font = new Font("Cambria", 15F);
            textBox2.Location = new Point(47, 222);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(386, 43);
            textBox2.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Cambria", 14F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.Location = new Point(47, 186);
            label3.Name = "label3";
            label3.Size = new Size(136, 33);
            label3.TabIndex = 15;
            label3.Text = "Yeni Şifre:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cambria", 14F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(47, 43);
            label1.Name = "label1";
            label1.Size = new Size(216, 33);
            label1.TabIndex = 13;
            label1.Text = "Şifre Kurtarma!";
            // 
            // button2
            // 
            button2.BackColor = Color.LightSteelBlue;
            button2.Font = new Font("Cambria", 11.25F);
            button2.Location = new Point(130, 387);
            button2.Name = "button2";
            button2.Size = new Size(211, 51);
            button2.TabIndex = 12;
            button2.Text = "🔒 Şifreyi Güncelle";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Thistle;
            textBox1.Font = new Font("Cambria", 15F);
            textBox1.Location = new Point(47, 133);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(386, 43);
            textBox1.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Cambria", 14F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.Location = new Point(47, 97);
            label4.Name = "label4";
            label4.Size = new Size(113, 33);
            label4.TabIndex = 7;
            label4.Text = "E-posta:";
            // 
            // Form9
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_12_18_at_10_16_17__1_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1298, 825);
            Controls.Add(panel1);
            Name = "Form9";
            Text = "Şifre Kurtarma";
            Load += Form9_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button button2;
        private TextBox textBox1;
        private Label label4;
        private TextBox textBox2;
        private Label label3;
        private TextBox textBox3;
        private Label label2;
    }
}