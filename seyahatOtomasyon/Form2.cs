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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(@"Data Source=desktop-fin4j5d\sqlexpress;Initial Catalog=SeyahatOtomasyonu;Integrated Security=True");
            try
            {

                baglanti.Open();
                // SQL'e veri ekleme komutu
                string sorgu = "INSERT INTO Kullanicilar (Isim, Soyisim, Eposta, Sifre) VALUES (@p1, @p2, @p3, @p4)";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                // TextBox isimlerini kendi formundakilerle kontrol et
                komut.Parameters.AddWithValue("@p1", textBox1.Text);
                komut.Parameters.AddWithValue("@p2", textBox2.Text);
                komut.Parameters.AddWithValue("@p3", textBox3.Text);
                komut.Parameters.AddWithValue("@p4", textBox4.Text);

                komut.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: Bu e-posta adresi zaten kayıtlı olabilir. " + ex.Message);
            }
            finally { baglanti.Close(); }
            if (!string.IsNullOrWhiteSpace(textBox1.Text) &&
       !string.IsNullOrWhiteSpace(textBox2.Text) &&
       !string.IsNullOrWhiteSpace(textBox3.Text) &&
       !string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Kaydınız başarıyla tamamlandı",
                                "Bilgi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                Form3 frm = new Form3();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Eksik bilgi girdiniz!",
                                "Uyarı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox4.UseSystemPasswordChar = false;
            }
            else
            {
                textBox4.UseSystemPasswordChar = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}

