namespace seyahatOtomasyon
{
    partial class Form3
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
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label1 = new Label();
            checkBox1 = new CheckBox();
            button1 = new Button();
            panel1 = new Panel();
            button3 = new Button();
            button2 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.Thistle;
            textBox2.Font = new Font("Cambria", 15F);
            textBox2.Location = new Point(74, 190);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(386, 43);
            textBox2.TabIndex = 9;
            textBox2.UseSystemPasswordChar = true;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Thistle;
            textBox1.Font = new Font("Cambria", 15F);
            textBox1.Location = new Point(74, 87);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(386, 43);
            textBox1.TabIndex = 8;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Cambria", 14F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.Location = new Point(74, 51);
            label4.Name = "label4";
            label4.Size = new Size(113, 33);
            label4.TabIndex = 7;
            label4.Text = "E-posta:";
            label4.Click += label4_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Cambria", 14F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(74, 154);
            label1.Name = "label1";
            label1.Size = new Size(78, 33);
            label1.TabIndex = 6;
            label1.Text = "Şifre:";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.SeaShell;
            checkBox1.Font = new Font("Cambria", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            checkBox1.Location = new Point(74, 252);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(153, 27);
            checkBox1.TabIndex = 10;
            checkBox1.Text = "Şifreyi Göster";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.SeaShell;
            button1.Font = new Font("Cambria", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button1.Location = new Point(270, 247);
            button1.Name = "button1";
            button1.Size = new Size(190, 34);
            button1.TabIndex = 11;
            button1.Text = "Şifremi unuttum!";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SeaShell;
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(checkBox1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(textBox2);
            panel1.Location = new Point(412, 207);
            panel1.Name = "panel1";
            panel1.Size = new Size(536, 402);
            panel1.TabIndex = 12;
            // 
            // button3
            // 
            button3.BackColor = Color.SeaShell;
            button3.Font = new Font("Cambria", 10F, FontStyle.Underline, GraphicsUnit.Point, 162);
            button3.Location = new Point(141, 353);
            button3.Name = "button3";
            button3.Size = new Size(223, 34);
            button3.TabIndex = 13;
            button3.Text = "Hesabın yok ise kaydol!";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.LightSteelBlue;
            button2.Font = new Font("Cambria", 11.25F);
            button2.Location = new Point(186, 296);
            button2.Name = "button2";
            button2.Size = new Size(134, 51);
            button2.TabIndex = 12;
            button2.Text = "Giriş Yap";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_12_18_at_10_16_17__1_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1298, 825);
            Controls.Add(panel1);
            Name = "Form3";
            Text = "Giriş Yap";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBox2;
        private TextBox textBox1;
        private Label label4;
        private Label label1;
        private CheckBox checkBox1;
        private Button button1;
        private Panel panel1;
        private Button button2;
        private Button button3;
    }
}