using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace HomeworkTracker
{
    public partial class FormGiris : MaterialForm
    {
        private int yanlisDeneme = 0;
        public FormGiris()
        {
            InitializeComponent();

            // Uygulamanın teması ve renkleri buradan değişir.
            var tema = MaterialSkinManager.Instance;
            tema.AddFormToManage(this);
            tema.Theme = MaterialSkinManager.Themes.LIGHT;
            tema.ColorScheme = new ColorScheme(
                Primary.Blue700, Primary.Blue900, Primary.Blue200,
                Accent.LightBlue400, TextShade.WHITE);

            DiliUygula();
        }

        private void btnDil_Click(object sender, EventArgs e)
        {
            Dil.Degistir();
            DiliUygula();
        }

        // Ekrandaki yazıları seçili dile göre yeniden yazar.
        private void DiliUygula()
        {
            Text = Dil.Sec("Ödev Takip", "Homework Tracker");
            lblBaslik.Text = Dil.Sec("Hoş geldiniz", "Welcome");
            lblAltBaslik.Text = Dil.Sec("Devam etmek için giriş yapın", "Sign in to continue");
            txtKullaniciAdi.Hint = Dil.Sec("Kullanıcı Adı", "Username");
            txtSifre.Hint = Dil.Sec("Şifre", "Password");
            chkSifreGoster.Text = Dil.Sec("Şifreyi göster", "Show password");
            btnGiris.Text = Dil.Sec("Giriş Yap", "Sign In");
            btnDil.Text = Dil.ButonYazisi;
            Invalidate(true);
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {

            
            string name = txtKullaniciAdi.Text.Trim();
            string password = txtSifre.Text;

            if (password.Length == 0 || name.Length == 0)
            {
                MessageBox.Show(Dil.Sec("Şifre veya isim kısmı boş olamaz", "Username and password cannot be empty."), Dil.Sec("Uyarı!", "Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            string adsoyad;
            string rol;

            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"SELECT Id, AdSoyad, Rol FROM Kullanicilar
                          WHERE KullaniciAdi = @ad AND Sifre = @sifre";

                komut.Parameters.AddWithValue("@ad", name);
                komut.Parameters.AddWithValue("@sifre", password);

                using (var okuyucu = komut.ExecuteReader())
                {
                    if (!okuyucu.Read())
                    {
                        yanlisDeneme++;
                        MessageBox.Show(Dil.Sec("Şifre veya isim yanlış.", "Wrong username or password."), Dil.Sec("Uyarı!", "Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        
                        if (yanlisDeneme == 3)
                        {
                            MessageBox.Show(Dil.Sec("3 kez yanlış giriş yaptınız. Program kapanıyor.", "You entered wrong details 3 times. The program is closing."), Dil.Sec("Uyarı!", "Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            Application.Exit();
                        }
                        else
                        {
                            MessageBox.Show(Dil.Sec("Kalan deneme hakkınız: ", "Attempts left: ") + (3 - yanlisDeneme), Dil.Sec("Uyarı!", "Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        
                        return;
                    }
                    id = okuyucu.GetInt32(0);
                    adsoyad = okuyucu.GetString(1);
                    rol = okuyucu.GetString(2);
                }
            }

            Form acilacak;
            if (rol == "Ogretmen")
                acilacak = new FormOgretmen(id, adsoyad);
            else
                acilacak = new FormOgrenci(id, adsoyad);

            txtSifre.Clear();
            yanlisDeneme = 0;
            this.Hide();
            acilacak.ShowDialog();
            DiliUygula(); // dil diğer formda değişmiş olabilir
            Show();
        }
    }
}
