using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomeworkTracker
{
    public partial class FormGiris : Form
    {
        public FormGiris()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string name=txtKullaniciAdi.Text.Trim();
            string password = txtSifre.Text;

            if (password.Length == 0 || name.Length == 0) {
                MessageBox.Show("Şifre veya isim kısmı boş olamaz", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            string adsoyad;
            string rol;

            using (var baglanti = Veritabani.BaglantiAc())
            using(var komut = baglanti.CreateCommand())
            {
                komut.CommandText=@"SELECT Id, AdSoyad, Rol FROM Kullanicilar
                          WHERE KullaniciAdi = @ad AND Sifre = @sifre";

                komut.Parameters.AddWithValue("@ad", name );
                komut.Parameters.AddWithValue("@sifre", password);

                using(var okuyucu = komut.ExecuteReader())
                {
                    if (!okuyucu.Read())
                    {
                        MessageBox.Show("Şifre veya isim yanlış.", "Uyarı!", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        return;
                    }
                    id = okuyucu.GetInt32(0);
                    adsoyad = okuyucu.GetString(1);
                    rol = okuyucu.GetString(2);                
                }
                Form acilacak;
                if (rol == "Ogretmen")
                    acilacak = new FormOgretmen();
                else
                    acilacak = new FormOgrenci(id, adsoyad);

                txtSifre.Clear();
                Hide();
                acilacak.ShowDialog();
                Show();

            }
        }
    }
}
