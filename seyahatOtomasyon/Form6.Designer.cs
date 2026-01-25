namespace seyahatOtomasyon
{
    partial class Form6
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            button7 = new Button();
            label1 = new Label();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label2 = new Label();
            textBox1 = new TextBox();
            button5 = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dataGridView1 = new DataGridView();
            button6 = new Button();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Thistle;
            panel1.Controls.Add(button7);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(292, 828);
            panel1.TabIndex = 2;
            // 
            // button7
            // 
            button7.BackColor = Color.LavenderBlush;
            button7.Font = new Font("Verdana", 11F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button7.Location = new Point(0, 658);
            button7.Name = "button7";
            button7.Size = new Size(292, 61);
            button7.TabIndex = 6;
            button7.Text = "🚪Çıkış Yap";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(60, 59);
            label1.Name = "label1";
            label1.Size = new Size(149, 28);
            label1.TabIndex = 4;
            label1.Text = "Hoşgeldiniz!";
            // 
            // button4
            // 
            button4.BackColor = Color.LavenderBlush;
            button4.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button4.Location = new Point(0, 347);
            button4.Name = "button4";
            button4.Size = new Size(292, 61);
            button4.TabIndex = 3;
            button4.Text = "📆 Seyahatim";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.LavenderBlush;
            button3.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button3.Location = new Point(0, 213);
            button3.Name = "button3";
            button3.Size = new Size(292, 61);
            button3.TabIndex = 2;
            button3.Text = "\U0001f9f3 Otel Bul";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(198, 145, 198);
            button2.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button2.Location = new Point(0, 280);
            button2.Name = "button2";
            button2.Size = new Size(292, 61);
            button2.TabIndex = 1;
            button2.Text = "🗺️ Şehir Rehberi";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.LavenderBlush;
            button1.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button1.Location = new Point(0, 148);
            button1.Name = "button1";
            button1.Size = new Size(292, 61);
            button1.TabIndex = 0;
            button1.Text = "✈︎ Uçuş Ara";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Cambria", 16F);
            label2.Location = new Point(364, 59);
            label2.Name = "label2";
            label2.Size = new Size(238, 37);
            label2.TabIndex = 3;
            label2.Text = "Şehirleri Keşfet!";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.HighlightText;
            textBox1.ForeColor = Color.Black;
            textBox1.Location = new Point(373, 142);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Şehir ara (örn. izmir)";
            textBox1.Size = new Size(256, 43);
            textBox1.TabIndex = 4;
            // 
            // button5
            // 
            button5.BackColor = Color.Thistle;
            button5.Location = new Point(652, 142);
            button5.Name = "button5";
            button5.Size = new Size(106, 43);
            button5.TabIndex = 5;
            button5.Text = "Ara";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl1.Location = new Point(364, 247);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(663, 414);
            tabControl1.TabIndex = 6;
            tabControl1.DrawItem += tabControl1_DrawItem;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(655, 376);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Gezilecek Yerler";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.DeepSkyBlue;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Thistle;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.InactiveBorder;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(659, 376);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(224, 224, 224);
            button6.Font = new Font("Cambria", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button6.Location = new Point(1088, 606);
            button6.Name = "button6";
            button6.Size = new Size(126, 55);
            button6.TabIndex = 10;
            button6.Text = "Seyahatime Ekle";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1298, 825);
            Controls.Add(button6);
            Controls.Add(tabControl1);
            Controls.Add(button5);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "Form6";
            Text = "Form6";
            Load += Form6_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Label label2;
        private TextBox textBox1;
        private Button button5;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private DataGridView dataGridView1;
        private Button button6;
        private Button button7;
    }
}