using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
namespace HomeworkTracker
{
    public partial class FormOgrenciler : MaterialSkin.Controls.MaterialForm
    {
        public FormOgrenciler()
        {
            InitializeComponent();
            ApplyLanguage();
            Load += (sender, e) => RefreshStudentList();
        }

        private void HandleLanguageButtonClick(object sender, EventArgs e)
        {
            Dil.ToggleLanguage();
            ApplyLanguage();
        }

        // Ekrandaki yazıları seçili dile göre yeniden yazar.
        private void ApplyLanguage()
        {
            Text = Dil.SelectText("Öğrenciler", "Students");
            lblListe.Text = Dil.SelectText("Kayıtlı Öğrenciler", "Registered Students");
            lblBilgi.Text = Dil.SelectText("Öğrenci Bilgileri", "Student Details");
            txtAdSoyad.Hint = Dil.SelectText("Ad Soyad", "Full Name");
            txtKullaniciAdi.Hint = Dil.SelectText("Kullanıcı Adı", "Username");
            txtSifre.Hint = Dil.SelectText("Şifre", "Password");
            btnOgrenciEkle.Text = Dil.SelectText("Öğrenci Ekle", "Add Student");
            btnSifreSifirla.Text = Dil.SelectText("Şifreyi Sıfırla", "Reset Password");
            btnDil.Text = Dil.ButonYazisi;

            Dil.SetColumnHeader(dgvOgrenciler, "Ad Soyad", "Full Name");
            Dil.SetColumnHeader(dgvOgrenciler, "Kullanıcı Adı", "Username");
            Invalidate(true);
        }

        private void RefreshStudentList()
        {
            using (var baglanti = Veritabani.OpenConnection())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"SELECT Id,
                                     AdSoyad AS [Ad Soyad],
                                     KullaniciAdi AS [Kullanıcı Adı]
                              FROM Kullanicilar
                              WHERE Rol='Ogrenci' 
                              ORDER BY AdSoyad";

                using (var okuyucu = komut.ExecuteReader())
                {
                    DataTable tablo = new DataTable();
                    tablo.Load(okuyucu);
                    dgvOgrenciler.DataSource = tablo;
                }
            }

            dgvOgrenciler.Columns["Id"].Visible = false;
            ApplyLanguage();
        }

        private void HandleAddStudentClick(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (sifre.Length < 4)
            {
                MessageBox.Show(Dil.SelectText("Şifre en az 4 karakter olmalıdır.", "The password must be at least 4 characters."), Dil.SelectText("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if(string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show(Dil.SelectText("Ad Soyad ve Kullanıcı Adı boş bırakılamaz.", "Full name and username cannot be empty."), Dil.SelectText("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                using (var baglanti = Veritabani.OpenConnection())
                using (var komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"INSERT INTO Kullanicilar
                                  (KullaniciAdi, Sifre, AdSoyad, Rol)
                              VALUES
                                  (@kullaniciAdi, @sifre, @adSoyad, 'Ogrenci')";

                   komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                   komut.Parameters.AddWithValue("@sifre", sifre);
                   komut.Parameters.AddWithValue("@adSoyad", adSoyad);

                    komut.ExecuteNonQuery();
                }
                RefreshStudentList();
                txtAdSoyad.Clear();
                txtKullaniciAdi.Clear();
                txtSifre.Clear();
                MessageBox.Show(Dil.SelectText("Öğrenci başarıyla eklendi.", "Student added successfully."), Dil.SelectText("Başarılı", "Success"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                MessageBox.Show(Dil.SelectText("Bu kullanıcı adı zaten mevcut. Lütfen farklı bir kullanıcı adı deneyin.", "This username is already taken. Please try another one."), Dil.SelectText("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleResetPasswordClick(object sender, EventArgs e)
        {
            if (dgvOgrenciler.SelectedRows.Count != 1)
            {
                MessageBox.Show(Dil.SelectText("Lütfen şifresini sıfırlamak istediğiniz öğrenciyi seçin.", "Please select the student whose password you want to reset."), Dil.SelectText("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string yeniSifre = txtSifre.Text;

            if (yeniSifre.Length < 4)
            {
                MessageBox.Show(Dil.SelectText("Yeni şifre en az 4 karakter olmalıdır.", "The new password must be at least 4 characters."), Dil.SelectText("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataGridViewRow satir = dgvOgrenciler.SelectedRows[0];
            long id=Convert.ToInt32(satir.Cells["Id"].Value);
            string ad= Convert.ToString(satir.Cells["Ad Soyad"].Value);

            DialogResult cevap = MessageBox.Show(
                Dil.SelectText(
                    $"{ad} adlı öğrencinin şifresi değiştirilsin mi?",
                    $"Change the password of {ad}?"),
                Dil.SelectText("Onay", "Confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap !=DialogResult.Yes)
            {
                return;
            }

            using (var baglanti = Veritabani.OpenConnection())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"UPDATE Kullanicilar
                          SET Sifre = @sifre
                          WHERE Id = @id AND Rol = 'Ogrenci'";

               komut.Parameters.AddWithValue("@sifre", yeniSifre);
                komut.Parameters.AddWithValue("@id", id);

                komut.ExecuteNonQuery();
            }

            txtSifre.Clear();
            MessageBox.Show(Dil.SelectText("Şifre başarıyla değiştirildi.", "Password changed successfully."), Dil.SelectText("Başarılı", "Success"), MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
