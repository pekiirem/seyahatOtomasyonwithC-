using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace seyahatOtomasyon
{
    
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        public static class SeyahatData
        {
            // Uçuş
            public static string Kalkis;
            public static string Varis;
            public static int YolcuSayisi;

            // Otel
            public static string Sehir;
            public static DateTime GirisTarihi;
            public static DateTime CikisTarihi;
            public static int Yetiskin;
            public static int Cocuk;
            public static int OdaSayisi;
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            string url = "https://www.trivago.com.tr/tr/lm?themeId=718&search=200-15288&sem_keyword=trivago%20istanbul&sem_creativeid=769483769421&sem_matchtype=p&sem_network=g&sem_device=c&sem_placement=&sem_target=&sem_adposition=&sem_param1=&sem_param2=&sem_campaignid=724634858&sem_adgroupid=40508437609&sem_targetid=aud-1898770347031:kwd-310548982953&sem_location=9197975&cipc=br&cip=9019000005&gad_source=1&gad_campaignid=724634858&gbraid=0AAAAAD6-gN-bbTG-191jZO0Yt-IqAY7uq&gclid=CjwKCAiA3-3KBhBiEiwA2x7FdCv2ZnII6K0ACNHaOjr5uCN5vvg3mLmKFhnLmXtd3u0vMoo0lT_xEhoCw20QAvD_BwE";
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            SehirGetir();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=desktop-fin4j5d\sqlexpress;Initial Catalog=SeyahatOtomasyonu;Integrated Security=True");

        void SehirGetir()
        {
            try
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand("SELECT Sehiradi FROM Sehirler", baglanti);
                SqlDataReader oku = komut.ExecuteReader();

                while (oku.Read())
                {

                    comboBox1.Items.Add(oku["SehirAdi"].ToString());
                }
                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata: " + hata.Message);
            }
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            string sehir = comboBox1.Text;

            SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=SeyahatOtomasyonu;Trusted_Connection=True;");

            // Tablo adın 'Sehirler' olarak güncellenmiş, burası doğru.
            SqlCommand cmd = new SqlCommand("SELECT TrivagoLink FROM Sehirler WHERE SehirAdi=@sehir", con);
            cmd.Parameters.AddWithValue("@sehir", sehir);

            con.Open();
            // DİKKAT: Burası 'cmd' olmalı
            string link = cmd.ExecuteScalar()?.ToString();
            con.Close();

            if (string.IsNullOrEmpty(link))
            {
                MessageBox.Show("Bu şehir için link bulunamadı!");
                return;
            }

            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = link,
                UseShellExecute = true
            };
            System.Diagnostics.Process.Start(psi);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form6 sehirRehberiFormu = new Form6();
            sehirRehberiFormu.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form4 ucusAraFormu = new Form4();
            ucusAraFormu.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form7 seyahatimFormu = new Form7();
            seyahatimFormu.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            string url = "https://www.trivago.com.tr/tr/odr/otel-kapadokya-t%C3%BCrkiye?search=200-73920&sem_creativeid=599847500109&sem_network=g&sem_device=c&sem_target=&sem_adposition=&sem_campaignid=372516742&sem_adgroupid=22532938102&sem_targetid=aud-2401269865591:dsa-108432529462&sem_location=9197975&cipc=sem&cip=901131&gad_source=1&gad_campaignid=372516742&gbraid=0AAAAAD6-gN-nnb9JFmS5VOACLyyW7E7uE&gclid=CjwKCAiA3-3KBhBiEiwA2x7FdBYp1yg4ZEEVo1BPfsgFgEbfgOgZtudgsBopY40nzq1U2ZOixZhgJRoCaqsQAvD_BwE";
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            string url = "https://www.trivago.com.tr/tr/lm?themeId=1&search=200-15260&sem_keyword=bodrum%20otel&sem_creativeid=769605738218&sem_matchtype=e&sem_network=g&sem_device=c&sem_placement=&sem_target=&sem_adposition=&sem_param1=&sem_param2=&sem_campaignid=15292244860&sem_adgroupid=135130748852&sem_targetid=aud-1898770347031:kwd-914079269&sem_location=9197975&cipc=sem&cip=9019000403&gad_source=1&gad_campaignid=15292244860&gbraid=0AAAAAD6-gN_I1McmHrT4l5VShMNCSSgv3&gclid=CjwKCAiA3-3KBhBiEiwA2x7FdGhi8aiGLlpXnqpIZdHfH9EQ6f2jMm7Oc2LONrxzaC9o3dzpVYpvVxoCA74QAvD_BwE";
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
        }
        
        private void button6_Click(object sender, EventArgs e)
        {
            SeyahatData.Sehir = comboBox1.Text;
            SeyahatData.GirisTarihi = dtp1.Value;
            SeyahatData.CikisTarihi = dtp2.Value;
            SeyahatData.Yetiskin = int.Parse(comboBox2.Text);
            SeyahatData.Cocuk = int.Parse(comboBox3.Text);
            SeyahatData.OdaSayisi = int.Parse(comboBox3.Text);

            MessageBox.Show("Otel bilgileri seyahatinize eklendi ✨");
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

