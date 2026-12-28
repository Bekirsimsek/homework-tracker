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
    public partial class StudentManagementForm : MaterialSkin.Controls.MaterialForm
    {
        public StudentManagementForm()
        {
            InitializeComponent();
            ApplyLanguage();
            Load += (sender, e) => RefreshStudentList();
        }

        private void HandleLanguageButtonClick(object sender, EventArgs e)
        {
            Localization.ToggleLanguage();
            ApplyLanguage();
        }

        // Ekrandaki yazıları seçili dile göre yeniden yazar.
        private void ApplyLanguage()
        {
            Text = Localization.SelectText("Öğrenciler", "Students");
            lblListe.Text = Localization.SelectText("Kayıtlı Öğrenciler", "Registered Students");
            lblBilgi.Text = Localization.SelectText("Öğrenci Bilgileri", "Student Details");
            txtAdSoyad.Hint = Localization.SelectText("Ad Soyad", "Full Name");
            txtKullaniciAdi.Hint = Localization.SelectText("Kullanıcı Adı", "Username");
            txtSifre.Hint = Localization.SelectText("Şifre", "Password");
            btnOgrenciEkle.Text = Localization.SelectText("Öğrenci Ekle", "Add Student");
            btnSifreSifirla.Text = Localization.SelectText("Şifreyi Sıfırla", "Reset Password");
            btnDil.Text = Localization.ButonYazisi;

            Localization.SetColumnHeader(dgvOgrenciler, "Ad Soyad", "Full Name");
            Localization.SetColumnHeader(dgvOgrenciler, "Kullanıcı Adı", "Username");
            Invalidate(true);
        }

        private void RefreshStudentList()
        {
            using (var baglanti = Database.OpenConnection())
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
                MessageBox.Show(Localization.SelectText("Şifre en az 4 karakter olmalıdır.", "The password must be at least 4 characters."), Localization.SelectText("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if(string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show(Localization.SelectText("Ad Soyad ve Kullanıcı Adı boş bırakılamaz.", "Full name and username cannot be empty."), Localization.SelectText("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                using (var baglanti = Database.OpenConnection())
                using (var komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"INSERT INTO Kullanicilar
                                  (KullaniciAdi, Sifre, PasswordHash, AdSoyad, Rol)
                              VALUES
                                  (@kullaniciAdi, '', @sifre, @adSoyad, 'Ogrenci')";

                   komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                   komut.Parameters.AddWithValue("@sifre", PasswordService.Hash(sifre));
                   komut.Parameters.AddWithValue("@adSoyad", adSoyad);

                    komut.ExecuteNonQuery();
                }
                RefreshStudentList();
                txtAdSoyad.Clear();
                txtKullaniciAdi.Clear();
                txtSifre.Clear();
                MessageBox.Show(Localization.SelectText("Öğrenci başarıyla eklendi.", "Student added successfully."), Localization.SelectText("Başarılı", "Success"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                MessageBox.Show(Localization.SelectText("Bu kullanıcı adı zaten mevcut. Lütfen farklı bir kullanıcı adı deneyin.", "This username is already taken. Please try another one."), Localization.SelectText("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                AccountUi.ShowError(this, ex);
            }
        }

        private void HandleResetPasswordClick(object sender, EventArgs e)
        {
            if (dgvOgrenciler.SelectedRows.Count != 1)
            {
                MessageBox.Show(Localization.SelectText("Lütfen şifresini sıfırlamak istediğiniz öğrenciyi seçin.", "Please select the student whose password you want to reset."), Localization.SelectText("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string yeniSifre = txtSifre.Text;

            if (yeniSifre.Length < 4)
            {
                MessageBox.Show(Localization.SelectText("Yeni şifre en az 4 karakter olmalıdır.", "The new password must be at least 4 characters."), Localization.SelectText("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataGridViewRow satir = dgvOgrenciler.SelectedRows[0];
            long id=Convert.ToInt32(satir.Cells["Id"].Value);
            string ad= Convert.ToString(satir.Cells["Ad Soyad"].Value);

            DialogResult cevap = MessageBox.Show(
                Localization.SelectText(
                    $"{ad} adlı öğrencinin şifresi değiştirilsin mi?",
                    $"Change the password of {ad}?"),
                Localization.SelectText("Onay", "Confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap !=DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (var baglanti = Database.OpenConnection())
                using (var komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"UPDATE Kullanicilar
                              SET Sifre = '', PasswordHash = @sifre
                              WHERE Id = @id AND Rol = 'Ogrenci'";

                    komut.Parameters.AddWithValue("@sifre", PasswordService.Hash(yeniSifre));
                    komut.Parameters.AddWithValue("@id", id);

                    if (komut.ExecuteNonQuery() != 1)
                        throw new AccountException("Öğrenci bulunamadı.", "Student not found.");
                }

                txtSifre.Clear();
                MessageBox.Show(Localization.SelectText("Şifre başarıyla değiştirildi.", "Password changed successfully."), Localization.SelectText("Başarılı", "Success"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AccountUi.ShowError(this, ex);
            }

        }
    }
}
