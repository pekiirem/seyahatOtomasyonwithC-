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
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
        }

        private void Form9_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=SeyahatOtomasyonu;Integrated Security=True");

            if (textBox2.Text != textBox3.Text)
            {
                MessageBox.Show("Hata: Yeni şifreler birbiriyle eşleşmiyor!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                baglanti.Open();

                // 2. SQL Güncelleme Sorgusu
                // Tablo adını (Kullanicilar) ve sütun adlarını (Sifre, Email) kendi DB'ne göre kontrol et.
                string sorgu = "UPDATE Kullanicilar SET Sifre=@p1 WHERE Eposta=@p2";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", textBox2.Text);
                komut.Parameters.AddWithValue("@p2", textBox1.Text);

                int etkilenenSatir = komut.ExecuteNonQuery();

                if (etkilenenSatir > 0)
                {
                    MessageBox.Show("Şifreniz başarıyla değiştirildi. Giriş ekranına aktarılıyorsunuz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 3. Form3'e (Giriş Formuna) yönlendirme
                    Form3 girisFormu = new Form3();
                    girisFormu.Show();
                    this.Hide(); // Şifre kurtarma formunu gizle
                }
                else
                {
                    MessageBox.Show("Hata: Girdiğiniz e-posta adresi sistemde kayıtlı değil!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }
    }
    }

