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
    public partial class LoginForm : MaterialForm
    {
        private int yanlisDeneme = 0;
        public LoginForm()
        {
            InitializeComponent();

            // Uygulamanın teması ve renkleri buradan değişir.
            var tema = MaterialSkinManager.Instance;
            tema.AddFormToManage(this);
            tema.Theme = MaterialSkinManager.Themes.LIGHT;
            tema.ColorScheme = new ColorScheme(
                Primary.Blue700, Primary.Blue900, Primary.Blue200,
                Accent.LightBlue400, TextShade.WHITE);

            ApplyLanguage();
        }

        private void HandleLanguageButtonClick(object sender, EventArgs e)
        {
            Localization.ToggleLanguage();
            ApplyLanguage();
        }

        // Ekrandaki yazıları seçili dile göre yeniden yazar.
        private void ApplyLanguage()
        {
            Text = Localization.SelectText("Ödev Takip", "Homework Tracker");
            lblBaslik.Text = Localization.SelectText("Hoş geldiniz", "Welcome");
            lblAltBaslik.Text = Localization.SelectText("Devam etmek için giriş yapın", "Sign in to continue");
            txtKullaniciAdi.Hint = Localization.SelectText("Kullanıcı Adı", "Username");
            txtSifre.Hint = Localization.SelectText("Şifre", "Password");
            chkSifreGoster.Text = Localization.SelectText("Şifreyi göster", "Show password");
            btnGiris.Text = Localization.SelectText("Giriş Yap", "Sign In");
            btnDil.Text = Localization.ButonYazisi;
            Invalidate(true);
        }

        private void HandleShowPasswordCheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void HandleSignInClick(object sender, EventArgs e)
        {

            
            string name = txtKullaniciAdi.Text.Trim();
            string password = txtSifre.Text;

            if (password.Length == 0 || name.Length == 0)
            {
                MessageBox.Show(Localization.SelectText("Şifre veya isim kısmı boş olamaz", "Username and password cannot be empty."), Localization.SelectText("Uyarı!", "Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            string adsoyad;
            string rol;

            using (var baglanti = Database.OpenConnection())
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
                        MessageBox.Show(Localization.SelectText("Şifre veya isim yanlış.", "Wrong username or password."), Localization.SelectText("Uyarı!", "Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        
                        if (yanlisDeneme == 3)
                        {
                            MessageBox.Show(Localization.SelectText("3 kez yanlış giriş yaptınız. Program kapanıyor.", "You entered wrong details 3 times. The program is closing."), Localization.SelectText("Uyarı!", "Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            Application.Exit();
                        }
                        else
                        {
                            MessageBox.Show(Localization.SelectText("Kalan deneme hakkınız: ", "Attempts left: ") + (3 - yanlisDeneme), Localization.SelectText("Uyarı!", "Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                acilacak = new TeacherForm(id, adsoyad);
            else
                acilacak = new StudentForm(id, adsoyad);

            txtSifre.Clear();
            yanlisDeneme = 0;
            this.Hide();
            acilacak.ShowDialog();
            ApplyLanguage(); // dil diğer formda değişmiş olabilir
            Show();
        }
    }
}
