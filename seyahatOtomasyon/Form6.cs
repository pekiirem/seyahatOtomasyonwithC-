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
using static seyahatOtomasyon.Form5;

namespace seyahatOtomasyon
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)

        {
            string baglantiCumlesi = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=SeyahatOtomasyonu;Integrated Security=True";

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = @"SELECT g.YerAdi, g.yerTuru, g.Acıklama 
                            FROM GezilecekYerler g 
                            INNER JOIN Sehirler s ON g.SehirID = s.SehirID 
                            WHERE s.SehirAdi LIKE @p1";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@p1", "%" + textBox1.Text + "%");

                    SqlDataAdapter da = new SqlDataAdapter(komut);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dt;
                    }
                    else
                    {
                        MessageBox.Show("Bu şehre ait gezilecek yer bulunamadı.");
                        dataGridView1.DataSource = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }

        }
        private void Form6_Load(object sender, EventArgs e)
        {

        }
        private void button4_Click(object sender, EventArgs e)
        {
            Form7 seyahatimFormu = new Form7();
            seyahatimFormu.Show();
            this.Hide();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Form5 otelBulFormu = new Form5();
            otelBulFormu.Show();
            this.Hide();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form4 ucusAraFormu = new Form4();
            ucusAraFormu.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=SeyahatOtomasyonu;Integrated Security=True");

            try
            {
                baglanti.Open();
                string sorgu = "SELECT YerAdi, yerTuru, Aciklama FROM GezilecekYerler WHERE SehirID = @p1";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", textBox1.Text); 

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            Brush arkaPlanRengi = new SolidBrush(Color.LavenderBlush); 
            Brush yaziRengi = new SolidBrush(Color.Black); 
            Rectangle sekmeAlani = tabControl1.GetTabRect(e.Index);

            e.Graphics.FillRectangle(arkaPlanRengi, sekmeAlani);
            TextRenderer.DrawText(e.Graphics, tabControl1.TabPages[e.Index].Text,
                                  e.Font, sekmeAlani, Color.DarkBlue,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        public static class SeyahatVerisi
        {
            public static List<string> SecilenMekanlar = new List<string>();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            SeyahatVerisi.SecilenMekanlar.Clear();

            SeyahatVerisi.SecilenMekanlar.Add("📍 " + textBox1.Text.ToUpper() + " GEZİLECEK YERLER");

            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                if (satir.Cells["YerAdi"].Value != null)
                {
                    string yerAdi = satir.Cells["YerAdi"].Value.ToString();
                    SeyahatVerisi.SecilenMekanlar.Add(" " + " • " + yerAdi);
                }
            }

            MessageBox.Show("Veriler hazır! Seyahatim formunu açtığında listelenecek.");
        }

        private void button7_Click(object sender, EventArgs e)
        {
           
            DialogResult secenek = MessageBox.Show("Oturumu kapatıp çıkış yapmak istediğinize emin misiniz?", "Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (secenek == DialogResult.Yes)
            {
                Form1 girisFormu = new Form1();
                girisFormu.Show();

                this.Close();
            }
        }
    }
}
