namespace seyahatOtomasyon
{
    partial class Form2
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            checkBox1 = new CheckBox();
            button1 = new Button();
            panel1 = new Panel();
            button2 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Cambria", 14F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(71, 159);
            label1.Name = "label1";
            label1.Size = new Size(116, 33);
            label1.TabIndex = 0;
            label1.Text = "Soyisim:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Cambria", 14F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(71, 360);
            label2.Name = "label2";
            label2.Size = new Size(78, 33);
            label2.TabIndex = 1;
            label2.Text = "Şifre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Cambria", 14F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.Location = new Point(71, 259);
            label3.Name = "label3";
            label3.Size = new Size(113, 33);
            label3.TabIndex = 2;
            label3.Text = "E-posta:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Cambria", 14F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.Location = new Point(71, 59);
            label4.Name = "label4";
            label4.Size = new Size(74, 33);
            label4.TabIndex = 3;
            label4.Text = "İsim:";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Thistle;
            textBox1.Font = new Font("Cambria", 15F);
            textBox1.Location = new Point(71, 95);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(357, 43);
            textBox1.TabIndex = 4;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.Thistle;
            textBox2.Font = new Font("Cambria", 15F);
            textBox2.Location = new Point(71, 195);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(357, 43);
            textBox2.TabIndex = 5;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.Thistle;
            textBox3.Font = new Font("Cambria", 15F);
            textBox3.Location = new Point(71, 295);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(357, 43);
            textBox3.TabIndex = 6;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.Thistle;
            textBox4.Font = new Font("Cambria", 15F);
            textBox4.Location = new Point(71, 396);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(357, 43);
            textBox4.TabIndex = 7;
            textBox4.UseSystemPasswordChar = true;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.Transparent;
            checkBox1.Font = new Font("Cambria", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            checkBox1.Location = new Point(71, 445);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(153, 27);
            checkBox1.TabIndex = 8;
            checkBox1.Text = "Şifreyi Göster";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.LightSteelBlue;
            button1.Font = new Font("Cambria", 11.25F);
            button1.Location = new Point(158, 495);
            button1.Name = "button1";
            button1.Size = new Size(177, 68);
            button1.TabIndex = 10;
            button1.Text = "Kayıt Ol";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SeaShell;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(checkBox1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(textBox4);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(textBox2);
            panel1.Location = new Point(409, 68);
            panel1.Name = "panel1";
            panel1.Size = new Size(498, 629);
            panel1.TabIndex = 11;
            // 
            // button2
            // 
            button2.BackColor = Color.SeaShell;
            button2.Font = new Font("Cambria", 10F, FontStyle.Underline, GraphicsUnit.Point, 162);
            button2.Location = new Point(121, 569);
            button2.Name = "button2";
            button2.Size = new Size(257, 34);
            button2.TabIndex = 12;
            button2.Text = "Zaten bir hesabınız var mı?";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_12_18_at_10_16_17__1_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1298, 825);
            Controls.Add(panel1);
            Name = "Form2";
            Text = "Kayıt Ol";
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private CheckBox checkBox1;
        private Button button1;
        
        private Panel panel1;
        private Button button2;
    }
}