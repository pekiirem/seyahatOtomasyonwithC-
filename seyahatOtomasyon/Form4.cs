using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static seyahatOtomasyon.Form5;

namespace seyahatOtomasyon
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://www.flypgs.com/sehirler/nevsehir-ucak-bileti") { UseShellExecute = true });
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://www.flypgs.com/sehirler/istanbul-ucak-bileti") { UseShellExecute = true });
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            SehirleriGetir();
      
        }

        public void SehirleriGetir()
        {
            // Bağlantı dizesini Sunucu Gezgini'ndeki özelliklerden kopyalayabilirsiniz
            string connectionString = "Data Source=desktop-fin4j5d\\sqlexpress;Initial Catalog=SeyahatOtomasyonu;Integrated Security=True";

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "SELECT SehirAdi FROM Sehirler"; // Tablo ve sütun adınızı kontrol edin
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    SqlDataReader oku = komut.ExecuteReader();

                    while (oku.Read())
                    {
                        // ComboBox isimlerini kendi tasarımınızdaki (Name) özelliklerine göre güncelleyin
                        comboBox1.Items.Add(oku["SehirAdi"].ToString());
                        comboBox2.Items.Add(oku["SehirAdi"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Lütfen kalkış ve varış şehirlerini seçiniz.");
                return;
            }

            string kalkis = comboBox1.Text;
            string varis = comboBox2.Text;

            // Aynı şehir kontrolü
            if (kalkis == varis)
            {
                MessageBox.Show("Kalkış ve varış aynı olamaz.");
                return;
            }

            // Google arama linki (dinamik)
            string url = $"https://www.google.com/search?q={kalkis}+{varis}+uçak+bileti";

            // Tarayıcıda aç
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Form5 otelFormu = new Form5();
            otelFormu.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form6 sehirRehberiFormu = new Form6();
            sehirRehberiFormu.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form7 seyahatimFormu = new Form7();
            seyahatimFormu.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://www.flypgs.com/sehirler/istanbul-bodrum-ucak-bileti") { UseShellExecute = true });
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SeyahatData.Kalkis = comboBox1.Text;
            SeyahatData.Varis = comboBox2.Text;
            SeyahatData.YolcuSayisi = int.Parse(comboBox3.Text);


            MessageBox.Show("Uçuş bilgileri seyahatinize eklendi ✈️");
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Kullanıcıya emin olup olmadığını soralım (Profesyonel bir dokunuş)
            DialogResult secenek = MessageBox.Show("Oturumu kapatıp çıkış yapmak istediğinize emin misiniz?", "Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (secenek == DialogResult.Yes)
            {
                // Form1'i bul veya yeni bir tane oluştur
                Form1 girisFormu = new Form1();
                girisFormu.Show();

                // Mevcut formu kapat
                this.Close();
            }
        }
    }
}
