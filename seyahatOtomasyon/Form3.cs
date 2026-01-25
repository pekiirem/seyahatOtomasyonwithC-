using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace seyahatOtomasyon
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(@"Data Source=desktop-fin4j5d\sqlexpress;Initial Catalog=SeyahatOtomasyonu;Integrated Security=True");
            baglanti.Open();
            // Kullanıcı adı ve şifre kontrolü
            string sorgu = "SELECT * FROM Kullanicilar WHERE Eposta=@p1 AND Sifre=@p2";
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@p1", textBox1.Text);
            komut.Parameters.AddWithValue("@p2", textBox2.Text);

            SqlDataReader oku = komut.ExecuteReader();

            if (oku.Read()) // Eğer veritabanında bu bilgilerle eşleşen bir satır bulunduysa
            {
                // Kullanıcının ismini alıp "Hoşgeldiniz" kısmına yazdıralım
                string ad = oku["Isim"].ToString();
                string soyad = oku["Soyisim"].ToString();

                MessageBox.Show("Hoş geldin, " + ad + " " + soyad);

            }
            else
            {
                MessageBox.Show("E-posta veya şifre hatalı!");
            }
            baglanti.Close();
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
        string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show(
                    "Lütfen kullanıcı adı ve şifreyi doldurunuz!",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
                Form4 frm4 = new Form4();
                frm4.Show();
                this.Close();
            }
        

        private void button1_Click(object sender, EventArgs e)
        {
            Form8 frm = new Form8();
            frm.Show();
            this.Hide(); 
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Close();
        }
    }
}
