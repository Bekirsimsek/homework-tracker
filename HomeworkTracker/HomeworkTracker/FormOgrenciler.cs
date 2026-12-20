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
            DiliUygula();
            Load += (sender, e) => OgrencileriListele();
        }

        private void btnDil_Click(object sender, EventArgs e)
        {
            Dil.Degistir();
            DiliUygula();
        }

        // Ekrandaki yazıları seçili dile göre yeniden yazar.
        private void DiliUygula()
        {
            Text = Dil.Sec("Öğrenciler", "Students");
            lblListe.Text = Dil.Sec("Kayıtlı Öğrenciler", "Registered Students");
            lblBilgi.Text = Dil.Sec("Öğrenci Bilgileri", "Student Details");
            txtAdSoyad.Hint = Dil.Sec("Ad Soyad", "Full Name");
            txtKullaniciAdi.Hint = Dil.Sec("Kullanıcı Adı", "Username");
            txtSifre.Hint = Dil.Sec("Şifre", "Password");
            btnOgrenciEkle.Text = Dil.Sec("Öğrenci Ekle", "Add Student");
            btnSifreSifirla.Text = Dil.Sec("Şifreyi Sıfırla", "Reset Password");
            btnDil.Text = Dil.ButonYazisi;

            Dil.SutunBasligi(dgvOgrenciler, "Ad Soyad", "Full Name");
            Dil.SutunBasligi(dgvOgrenciler, "Kullanıcı Adı", "Username");
            Invalidate(true);
        }

        private void OgrencileriListele()
        {
            using (var baglanti = Veritabani.BaglantiAc())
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
            DiliUygula();
        }

        private void btnOgrenciEkle_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (sifre.Length < 4)
            {
                MessageBox.Show(Dil.Sec("Şifre en az 4 karakter olmalıdır.", "The password must be at least 4 characters."), Dil.Sec("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if(string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show(Dil.Sec("Ad Soyad ve Kullanıcı Adı boş bırakılamaz.", "Full name and username cannot be empty."), Dil.Sec("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                using (var baglanti = Veritabani.BaglantiAc())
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
                OgrencileriListele();
                txtAdSoyad.Clear();
                txtKullaniciAdi.Clear();
                txtSifre.Clear();
                MessageBox.Show(Dil.Sec("Öğrenci başarıyla eklendi.", "Student added successfully."), Dil.Sec("Başarılı", "Success"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                MessageBox.Show(Dil.Sec("Bu kullanıcı adı zaten mevcut. Lütfen farklı bir kullanıcı adı deneyin.", "This username is already taken. Please try another one."), Dil.Sec("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSifreSifirla_Click(object sender, EventArgs e)
        {
            if (dgvOgrenciler.SelectedRows.Count != 1)
            {
                MessageBox.Show(Dil.Sec("Lütfen şifresini sıfırlamak istediğiniz öğrenciyi seçin.", "Please select the student whose password you want to reset."), Dil.Sec("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string yeniSifre = txtSifre.Text;

            if (yeniSifre.Length < 4)
            {
                MessageBox.Show(Dil.Sec("Yeni şifre en az 4 karakter olmalıdır.", "The new password must be at least 4 characters."), Dil.Sec("Hata", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataGridViewRow satir = dgvOgrenciler.SelectedRows[0];
            long id=Convert.ToInt32(satir.Cells["Id"].Value);
            string ad= Convert.ToString(satir.Cells["Ad Soyad"].Value);

            DialogResult cevap = MessageBox.Show(
                Dil.Sec(
                    $"{ad} adlı öğrencinin şifresi değiştirilsin mi?",
                    $"Change the password of {ad}?"),
                Dil.Sec("Onay", "Confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap !=DialogResult.Yes)
            {
                return;
            }

            using (var baglanti = Veritabani.BaglantiAc())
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
            MessageBox.Show(Dil.Sec("Şifre başarıyla değiştirildi.", "Password changed successfully."), Dil.Sec("Başarılı", "Success"), MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
