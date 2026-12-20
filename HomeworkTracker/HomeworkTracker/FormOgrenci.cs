using MaterialSkin;
using MaterialSkin.Controls;
using Microsoft.Data.Sqlite;
using System.Globalization;
using System.IO;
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
    public partial class FormOgrenci : MaterialForm
    {
        private const long EnBuyukDosyaBoyutu = 10 * 1024 * 1024; // 10 MB

        private readonly int ogrenciId;
        public FormOgrenci(int id, string adSoyad)
        {
            InitializeComponent();
            ogrenciId = id;
            lblHosgeldin.Text = "Hoş geldin, " + adSoyad;

            // Renkleri giriş ekranı ayarladı, burada aynı tema kullanılıyor.
            var tema = MaterialSkinManager.Instance;
            tema.EnforceBackcolorOnAllComponents = false;
            tema.AddFormToManage(this);
            FormClosed += (sender, e) => tema.RemoveFormToManage(this);

            TabloyuDuzenle(dgvAktifOdevler);
            TabloyuDuzenle(dgvSuresiDolanOdevler);

            // Yapıcıda doldurulursa gizlenen Id sütunu yeniden görünebiliyor.
            Load += (sender, e) => OdevleriListele();

            dgvAktifOdevler.SelectionChanged += AktifOdevSecimiDegisti;

            dgvSuresiDolanOdevler.SelectionChanged +=
                SuresiDolanOdevSecimiDegisti;

            txtPdfYolu.TextChanged +=
                (sender, e) => TeslimButonunuGuncelle();

            txtTeslimAciklamasi.TextChanged +=
                (sender, e) => TeslimButonunuGuncelle();

            Shown += (sender, e) =>
            {
                dgvAktifOdevler.ClearSelection();
                dgvSuresiDolanOdevler.ClearSelection();
                TeslimButonunuGuncelle();
            };

            btnOdevYukle.Click += btnOdevYukle_Click;
        }



        private void TabloyuDuzenle(DataGridView tablo)
        {
            Color anaRenk = MaterialSkinManager.Instance.ColorScheme.PrimaryColor;

            tablo.Font = new Font("Segoe UI", 10F);
            tablo.BackgroundColor = Color.White;
            tablo.BorderStyle = BorderStyle.None;
            tablo.GridColor = Color.Gainsboro;
            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.RowTemplate.Height = 34;

            // Windows'un başlık stilini kapatmazsak kendi rengimiz görünmez.
            tablo.EnableHeadersVisualStyles = false;
            tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tablo.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tablo.ColumnHeadersHeight = 36;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = anaRenk;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = anaRenk;

            tablo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            tablo.DefaultCellStyle.SelectionForeColor = Color.Black;

            tablo.CellFormatting += DurumuRenklendir;
        }

        // "Durum" sütununu teslim edildiyse yeşil, edilmediyse kırmızı yazar.
        private void DurumuRenklendir(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var tablo = (DataGridView)sender;

            if (tablo.Columns[e.ColumnIndex].Name != "Durum")
                return;

            bool teslimEdildi = Convert.ToString(e.Value) == "Teslim Edildi";
            Color renk = teslimEdildi ? Color.Green : Color.Firebrick;

            e.CellStyle.ForeColor = renk;
            e.CellStyle.SelectionForeColor = renk;
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnDosyaSec_Click(object sender, EventArgs e)
        {
            if (ofdPdf.ShowDialog() != DialogResult.OK)
                return;

            string dosyaYolu = ofdPdf.FileName;

            try
            {
                if (new FileInfo(dosyaYolu).Length > EnBuyukDosyaBoyutu)
                {
                    txtPdfYolu.Clear();

                    MessageBox.Show(
                        "PDF dosyası en fazla 10 MB olabilir.",
                        "Dosya Çok Büyük",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (!PdfGecerliMi(dosyaYolu))
                {
                    txtPdfYolu.Clear();

                    MessageBox.Show(
                        "Lütfen geçerli bir PDF dosyası seçin.",
                        "Geçersiz Dosya",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                txtPdfYolu.Text = dosyaYolu;
            }
            catch (Exception ex)
            {
                txtPdfYolu.Clear();

                MessageBox.Show(
                    "Dosya okunamadı: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool PdfGecerliMi(string dosyaYolu)
        {
            if (Path.GetExtension(dosyaYolu).ToLowerInvariant() != ".pdf")
                return false;

            using (BinaryReader reader = new BinaryReader(File.OpenRead(dosyaYolu)))
            {
                byte[] header = reader.ReadBytes(5);

                return Encoding.ASCII.GetString(header) == "%PDF-";
            }
        }


        private DataTable OdevleriGetir(bool aktif, string simdi)
        {
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"
            SELECT
                o.Id AS AssignmentId,
                o.Baslik AS [Ödev],
                o.Aciklama AS [Açıklama],
                o.BaslangicTarihi AS [Başlangıç],
                o.BitisTarihi AS [Son Teslim],

                CASE
                    WHEN t.Id IS NULL THEN 'Teslim Edilmedi'
                    ELSE 'Teslim Edildi'
                END AS Durum,

                CASE
                    WHEN t.Puan IS NULL THEN 'Puanlanmadı'
                    ELSE CAST(t.Puan AS TEXT)
                END AS Puan

            FROM OdevTanimlari o

            LEFT JOIN Odevler t
                ON t.OdevTanimId = o.Id
                AND t.OgrenciId = @ogrenciId

        " + (aktif
                    ? @"WHERE o.BaslangicTarihi <= @simdi
                AND o.BitisTarihi >= @simdi"
                    : @"WHERE o.BitisTarihi < @simdi")

                + " ORDER BY o.BitisTarihi;";

                komut.Parameters.AddWithValue("@ogrenciId", ogrenciId);
                komut.Parameters.AddWithValue("@simdi", simdi);

                using (var okuyucu = komut.ExecuteReader())
                {
                    DataTable tablo = new DataTable();
                    tablo.Load(okuyucu);

                    return tablo;
                }
            }
        }


        private void OdevleriListele()
        {
            try
            {
                string simdi = DateTime.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss",
                    CultureInfo.InvariantCulture);

                DataTable aktifOdevler = OdevleriGetir(true, simdi);
                DataTable suresiDolanOdevler = OdevleriGetir(false, simdi);

                aktifOdevler.Columns.Add("KalanSure");

                foreach (DataRow satir in aktifOdevler.Rows)
                {
                    DateTime bitis = DateTime.ParseExact(
                    satir["Son Teslim"].ToString(),
                    "yyyy-MM-dd HH:mm:ss",
                    CultureInfo.InvariantCulture);

                    satir["KalanSure"] = KalanSureYaz(bitis);

                }


                dgvAktifOdevler.AutoGenerateColumns = true;
                dgvSuresiDolanOdevler.AutoGenerateColumns = true;

                dgvAktifOdevler.DataSource = aktifOdevler;
                dgvSuresiDolanOdevler.DataSource = suresiDolanOdevler;

                dgvAktifOdevler.Columns["AssignmentId"].Visible = false;
                dgvSuresiDolanOdevler.Columns["AssignmentId"].Visible = false;

                dgvAktifOdevler.ClearSelection();
                dgvSuresiDolanOdevler.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ödevler yüklenemedi: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void TeslimButonunuGuncelle()
        {
            bool uygunOdev = false;

            if (dgvAktifOdevler.SelectedRows.Count == 1)
            {
                var satir = dgvAktifOdevler.SelectedRows[0];

                uygunOdev =
                    Convert.ToString(satir.Cells["Durum"].Value)
                    == "Teslim Edilmedi";
            }

            bool pdfSecildi =
                !string.IsNullOrWhiteSpace(txtPdfYolu.Text)
                && File.Exists(txtPdfYolu.Text);

            bool aciklamaGirildi =
                !string.IsNullOrWhiteSpace(txtTeslimAciklamasi.Text);

            btnOdevYukle.Enabled =
                uygunOdev && pdfSecildi && aciklamaGirildi;
        }

        private void AktifOdevSecimiDegisti(object sender, EventArgs e)
        {
            if (dgvAktifOdevler.SelectedRows.Count > 0)
            {
                dgvSuresiDolanOdevler.ClearSelection();
            }

            TeslimButonunuGuncelle();
        }

        private void SuresiDolanOdevSecimiDegisti(object sender, EventArgs e)
        {
            if (dgvSuresiDolanOdevler.SelectedRows.Count > 0)
            {
                dgvAktifOdevler.ClearSelection();
            }

            TeslimButonunuGuncelle();
        }

        private bool OdevTeslimEt(long odevId, string dosyaAdi,
    byte[] dosya, string aciklama)
        {
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"
            INSERT INTO Odevler
            (
                OgrenciId,
                OdevTanimId,
                Baslik,
                DosyaAdi,
                Dosya,
                YuklemeTarihi,
                TeslimAciklamasi
            )
            SELECT
                @ogrenciId,
                o.Id,
                o.Baslik,
                @dosyaAdi,
                @dosya,
                datetime('now', 'localtime'),
                @aciklama

            FROM OdevTanimlari o

            WHERE o.Id = @odevId
            AND o.BaslangicTarihi <= datetime('now', 'localtime')
            AND o.BitisTarihi >= datetime('now', 'localtime')

            AND EXISTS (
                SELECT 1 FROM Kullanicilar
                WHERE Id = @ogrenciId
                AND Rol = 'Ogrenci'
            )

            AND NOT EXISTS (
                SELECT 1 FROM Odevler
                WHERE OgrenciId = @ogrenciId
                AND OdevTanimId = @odevId
            );";

                komut.Parameters.AddWithValue("@ogrenciId", ogrenciId);
                komut.Parameters.AddWithValue("@odevId", odevId);
                komut.Parameters.AddWithValue("@dosyaAdi", dosyaAdi);
                komut.Parameters.AddWithValue("@aciklama", aciklama);

                komut.Parameters.Add("@dosya", SqliteType.Blob).Value = dosya;

                return komut.ExecuteNonQuery() == 1;
            }
        }

        private void btnOdevYukle_Click(object sender, EventArgs e)
        {
            TeslimButonunuGuncelle();

            if (!btnOdevYukle.Enabled)
                return;

            try
            {
                var satir = dgvAktifOdevler.SelectedRows[0];

                long odevId = Convert.ToInt64(
                    satir.Cells["AssignmentId"].Value);

                string dosyaYolu = txtPdfYolu.Text;
                string dosyaAdi = Path.GetFileName(dosyaYolu);
                string aciklama = txtTeslimAciklamasi.Text.Trim();

                if (new FileInfo(dosyaYolu).Length > EnBuyukDosyaBoyutu)
                {
                    txtPdfYolu.Clear();

                    MessageBox.Show(
                        "PDF dosyası en fazla 10 MB olabilir.",
                        "Dosya Çok Büyük",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (!PdfGecerliMi(dosyaYolu))
                {
                    txtPdfYolu.Clear();

                    MessageBox.Show(
                        "Lütfen geçerli bir PDF dosyası seçin.",
                        "Geçersiz Dosya",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                byte[] dosya = File.ReadAllBytes(dosyaYolu);

                if (!OdevTeslimEt(odevId, dosyaAdi, dosya, aciklama))
                {
                    MessageBox.Show(
                        "Ödev teslim edilemedi. Süresi dolmuş ya da daha önce teslim edilmiş olabilir.",
                        "Teslim Edilemedi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    OdevleriListele();
                    return;
                }

                txtPdfYolu.Clear();
                txtTeslimAciklamasi.Clear();

                OdevleriListele();
                TeslimButonunuGuncelle();

                MessageBox.Show(
                    "Ödev başarıyla teslim edildi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Teslim işlemi tamamlanamadı: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnTeslimAc_Click(object sender, EventArgs e)
        {
            DataGridViewRow satir = null;

            if (dgvAktifOdevler.SelectedRows.Count == 1)
            {
                satir = dgvAktifOdevler.SelectedRows[0];

            }
            else if(dgvSuresiDolanOdevler.SelectedRows.Count == 1)
            {
                satir = dgvSuresiDolanOdevler.SelectedRows[0];
            }
            if (satir == null)
            {
                MessageBox.Show("Lütfen bir ödev seçin.", "Seçim Yapılmadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            long odevId = Convert.ToInt64(satir.Cells["AssignmentId"].Value);
            using(var baglanti = Veritabani.BaglantiAc())
                using(var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"SELECT DosyaAdi, Dosya
                          FROM Odevler
                          WHERE OgrenciId = @ogrenciId
                          AND OdevTanimId = @odevId";
                komut.Parameters.AddWithValue("@odevId", odevId);
                komut.Parameters.AddWithValue("@ogrenciId", ogrenciId);

                using (var okuyucu = komut.ExecuteReader())
                {
                    if (!okuyucu.Read())
                    {
                       MessageBox.Show("Ödev dosyasını teslim etmediniz.", "Dosya Bulunamadı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    string dosyaAdi = okuyucu.GetString(0);
                    byte[] dosya = (byte[])okuyucu["Dosya"];

                    PdfYardimci.Ac(dosyaAdi, dosya);
                }
            }
        }

        private string KalanSureYaz(DateTime bitis)
        {
            TimeSpan kalan = bitis - DateTime.Now;

            if (kalan.TotalDays >= 1)
                return $"{kalan.Days} gün kaldı";

            else if (kalan.TotalHours >= 1)
                return $"{(int)kalan.TotalHours} saat kaldı";
            return $"{(int)kalan.TotalMinutes} dakika kaldı";



        }
    }
}
