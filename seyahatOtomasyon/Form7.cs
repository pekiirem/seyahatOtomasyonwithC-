using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static seyahatOtomasyon.Form5;
using static seyahatOtomasyon.Form6;

namespace seyahatOtomasyon
{
 
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form4 ucusAraFormu = new Form4();
            ucusAraFormu.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form5 otelBulFormu = new Form5();
            otelBulFormu.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form6 sehirRehberiFormu = new Form6();
            sehirRehberiFormu.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
       
       
        private void Form7_Load(object sender, EventArgs e)
        {
            VerileriGuncelle();
        }
        private void Form7_Activated(object sender, EventArgs e)
        {
            VerileriGuncelle();
        }

        public void VerileriGuncelle()
        {

          
            // Uçuş Bilgileri Ataması
            label2.Text = $"Kalkış: {SeyahatData.Kalkis}";
            label15.Text = $"Varış: {SeyahatData.Varis}";
            label16.Text = $"Yolcu: {SeyahatData.YolcuSayisi}";

            // Konaklama Bilgileri Ataması
            label17.Text = SeyahatData.Sehir;
            label18.Text =
                 SeyahatData.GirisTarihi.ToShortDateString() +
                  " - " +
                 SeyahatData.CikisTarihi.ToShortDateString();

            label19.Text = $"Yetişkin: {SeyahatData.Yetiskin} · Çocuk: {SeyahatData.Cocuk} · Oda: {SeyahatData.OdaSayisi}";

            // Dinamik Şehir Rehberi Listesi (FlowLayoutPanel)
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.WrapContents = false;

            foreach (string mekan in SeyahatVerisi.SecilenMekanlar)
            {
                System.Windows.Forms.Label lbl = new System.Windows.Forms.Label();
                lbl.Text = mekan;
                lbl.AutoSize = true;

                if (mekan.Contains("📍")) // Şehir başlıkları için stil
                {
                    lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    lbl.ForeColor = Color.DarkRed;
                    lbl.Margin = new Padding(0, 10, 0, 10);
                }
                else // Mekan isimleri için stil
                {
                    lbl.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                    lbl.ForeColor = Color.Black;
                    lbl.Margin = new Padding(20, 0, 0, 5);
                }
                flowLayoutPanel1.Controls.Add(lbl);
            }
        } 

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

            flowLayoutPanel1.Controls.Clear();


            foreach (Control item in panel3.Controls)
            {
                if (item is System.Windows.Forms.Label)
                {
                    item.Text = "";

                }
            }

            foreach (Control item in panel4.Controls)
            {
                if (item is System.Windows.Forms.Label)
                {
                    item.Text = "";
                }
            }

            SeyahatVerisi.SecilenMekanlar.Clear();
            MessageBox.Show("Tüm rotalar temizlendi!");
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

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
