using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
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
    public partial class FormOgretmen : MaterialForm
    {
        private readonly int ogretmenId;
        private long? seciliOdevId;
        private long? seciliTeslimId;
        public FormOgretmen(int id, string adSoyad)
        {
            InitializeComponent();

            ogretmenId = id;
            lblHosgeldin.Text = "Hoş geldin, " + adSoyad;

            // Renkleri giriş ekranı ayarladı, burada aynı tema kullanılıyor.
            var tema = MaterialSkinManager.Instance;
            tema.EnforceBackcolorOnAllComponents = false;
            tema.AddFormToManage(this);
            FormClosed += (sender, e) => tema.RemoveFormToManage(this);

            TabloyuDuzenle(dgvOdevler);
            TabloyuDuzenle(dgvTeslimler);
            dgvOdevler.CellFormatting += DurumuRenklendir;

            dtpBaslangic.Value = DateTime.Now;
            dtpBitis.Value = DateTime.Now.AddDays(7);

            // Yapıcıda doldurulursa gizlenen Id sütunu yeniden görünebiliyor.
            Load += (sender, e) =>
            {
                OdevleriListele();
                TeslimleriListele();
            };

            dgvOdevler.SelectionChanged += OdevSecimiDegisti;

            btnTemizle.Click += (sender, e) =>
                OdevFormunuTemizle();

            Shown += (sender, e) =>
                OdevFormunuTemizle();

            btnOdevEkle.Click += btnOdevEkle_Click;
            btnOdevGuncelle.Click += btnOdevGuncelle_Click;
            btnOdevSil.Click += btnOdevSil_Click;
            dgvTeslimler.SelectionChanged += TeslimSecimiDegisti;

            btnPuanKaydet.Click += btnPuanKaydet_Click;
            btnPdfAc.Click += btnPdfAc_Click;
            btnPdfIndir.Click += btnPdfIndir_Click;

            tabOgretmen.SelectedIndexChanged += (sender, e) =>
            {
                if (tabOgretmen.SelectedTab == tabTeslimler)
                {
                    TeslimleriListele();
                }
            };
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
        }

        // "Durum" sütununu ödevin durumuna göre renklendirir.
        private void DurumuRenklendir(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvOdevler.Columns[e.ColumnIndex].Name != "Durum")
                return;

            string durum = Convert.ToString(e.Value);
            Color renk = Color.DarkOrange; // Yaklaşan

            if (durum == "Aktif")
                renk = Color.Green;
            else if (durum == "Süresi Doldu")
                renk = Color.Firebrick;

            e.CellStyle.ForeColor = renk;
            e.CellStyle.SelectionForeColor = renk;
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void OdevleriListele()
        {
            try
            {
                using (var baglanti = Veritabani.BaglantiAc())
                using (var komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"
                SELECT
                    o.Id AS AssignmentId,
                    o.Baslik AS [Başlık],
                    o.Aciklama AS [Açıklama],
                    o.BaslangicTarihi AS [Başlangıç],
                    o.BitisTarihi AS [Son Teslim],

                    CASE
                        WHEN o.BaslangicTarihi >
                            datetime('now', 'localtime')
                            THEN 'Yaklaşan'
                        WHEN o.BitisTarihi <
                            datetime('now', 'localtime')
                            THEN 'Süresi Doldu'
                        ELSE 'Aktif'
                    END AS Durum,

                    (
                        SELECT COUNT(*)
                        FROM Odevler t
                        WHERE t.OdevTanimId = o.Id
                    ) AS [Teslim Sayısı]

                FROM OdevTanimlari o
                WHERE o.OgretmenId = @ogretmenId
                ORDER BY o.BitisTarihi;";

                    komut.Parameters.AddWithValue(
                        "@ogretmenId", ogretmenId);

                    using (var okuyucu = komut.ExecuteReader())
                    {
                        DataTable tablo = new DataTable();
                        tablo.Load(okuyucu);

                        dgvOdevler.DataSource = null;
                        dgvOdevler.Columns.Clear();

                        dgvOdevler.AutoGenerateColumns = true;
                        dgvOdevler.DataSource = tablo;

                        dgvOdevler.Columns["AssignmentId"].Visible = false;
                        OdevFormunuTemizle();
                    }
                }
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

        private void btnOdevEkle_Click(object sender, EventArgs e)
        {
            string baslik = txtOdevBaslik.Text.Trim();
            string aciklama = txtOdevAciklama.Text.Trim();

            if (string.IsNullOrWhiteSpace(baslik) ||
                string.IsNullOrWhiteSpace(aciklama))
            {
                MessageBox.Show(
                    "Lütfen başlık ve açıklama girin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dtpBitis.Value < dtpBaslangic.Value)
            {
                MessageBox.Show(
                    "Son teslim tarihi başlangıçtan önce olamaz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiAc())
                using (var komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"
                INSERT INTO OdevTanimlari
                (
                    OgretmenId,
                    Baslik,
                    Aciklama,
                    BaslangicTarihi,
                    BitisTarihi
                )
                VALUES
                (
                    @ogretmenId,
                    @baslik,
                    @aciklama,
                    @baslangic,
                    @bitis
                );";

                    komut.Parameters.AddWithValue(
                        "@ogretmenId", ogretmenId);

                    komut.Parameters.AddWithValue(
                        "@baslik", baslik);

                    komut.Parameters.AddWithValue(
                        "@aciklama", aciklama);

                    komut.Parameters.AddWithValue(
                        "@baslangic",
                        dtpBaslangic.Value.ToString(
                            "yyyy-MM-dd HH:mm:ss",
                            CultureInfo.InvariantCulture));

                    komut.Parameters.AddWithValue(
                        "@bitis",
                        dtpBitis.Value.ToString(
                            "yyyy-MM-dd HH:mm:ss",
                            CultureInfo.InvariantCulture));

                    komut.ExecuteNonQuery();
                }

               

                OdevleriListele();

                MessageBox.Show(
                    "Ödev oluşturuldu.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ödev oluşturulamadı: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void OdevSecimiDegisti(object sender, EventArgs e)
        {
            seciliOdevId = null;

            btnOdevEkle.Enabled = true;
            btnOdevGuncelle.Enabled = false;
            btnOdevSil.Enabled = false;

            if (dgvOdevler.SelectedRows.Count != 1)
                return;

            var satir = dgvOdevler.SelectedRows[0]
                .DataBoundItem as DataRowView;

            if (satir == null)
                return;

            seciliOdevId = Convert.ToInt64(satir["AssignmentId"]);

            txtOdevBaslik.Text = Convert.ToString(satir["Başlık"]);

            txtOdevAciklama.Text =
                Convert.ToString(satir["Açıklama"]);

            dtpBaslangic.Value = DateTime.ParseExact(
                Convert.ToString(satir["Başlangıç"]),
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture);

            dtpBitis.Value = DateTime.ParseExact(
                Convert.ToString(satir["Son Teslim"]),
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture);

            btnOdevEkle.Enabled = false;
            btnOdevGuncelle.Enabled = true;
            btnOdevSil.Enabled = true;
        }


        private void OdevFormunuTemizle()
        {
            dgvOdevler.ClearSelection();

            seciliOdevId = null;

            txtOdevBaslik.Clear();
            txtOdevAciklama.Clear();

            dtpBaslangic.Value = DateTime.Now;
            dtpBitis.Value = DateTime.Now.AddDays(7);

            btnOdevEkle.Enabled = true;
            btnOdevGuncelle.Enabled = false;
            btnOdevSil.Enabled = false;
        }


        private void btnOdevGuncelle_Click(object sender, EventArgs e)
        {
            if (!seciliOdevId.HasValue)
                return;

            string baslik = txtOdevBaslik.Text.Trim();
            string aciklama = txtOdevAciklama.Text.Trim();

            if (string.IsNullOrWhiteSpace(baslik) ||
                string.IsNullOrWhiteSpace(aciklama))
            {
                MessageBox.Show(
                    "Lütfen başlık ve açıklama girin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dtpBitis.Value < dtpBaslangic.Value)
            {
                MessageBox.Show(
                    "Son teslim tarihi başlangıçtan önce olamaz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiAc())
                using (var islem = baglanti.BeginTransaction())
                {
                    using (var komut = baglanti.CreateCommand())
                    {
                        komut.Transaction = islem;

                        komut.CommandText = @"
                    UPDATE OdevTanimlari
                    SET Baslik = @baslik,
                        Aciklama = @aciklama,
                        BaslangicTarihi = @baslangic,
                        BitisTarihi = @bitis
                    WHERE Id = @odevId
                    AND OgretmenId = @ogretmenId
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM Odevler
                        WHERE OdevTanimId = @odevId
                        AND
                        (
                            YuklemeTarihi < @baslangic
                            OR YuklemeTarihi > @bitis
                        )
                    );";

                        komut.Parameters.AddWithValue(
                            "@odevId", seciliOdevId.Value);

                        komut.Parameters.AddWithValue(
                            "@ogretmenId", ogretmenId);

                        komut.Parameters.AddWithValue(
                            "@baslik", baslik);

                        komut.Parameters.AddWithValue(
                            "@aciklama", aciklama);

                        komut.Parameters.AddWithValue(
                            "@baslangic",
                            dtpBaslangic.Value.ToString(
                                "yyyy-MM-dd HH:mm:ss",
                                CultureInfo.InvariantCulture));

                        komut.Parameters.AddWithValue(
                            "@bitis",
                            dtpBitis.Value.ToString(
                                "yyyy-MM-dd HH:mm:ss",
                                CultureInfo.InvariantCulture));

                        if (komut.ExecuteNonQuery() != 1)
                        {
                            islem.Rollback();

                            MessageBox.Show(
                                "Ödev güncellenemedi. Yapılmış teslimler yeni tarihlerin dışında kalıyor olabilir.",
                                "Uyarı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }

                    using (var komut = baglanti.CreateCommand())
                    {
                        komut.Transaction = islem;

                        komut.CommandText = @"
                    UPDATE Odevler
                    SET Baslik = @baslik
                    WHERE OdevTanimId = @odevId;";

                        komut.Parameters.AddWithValue(
                            "@baslik", baslik);

                        komut.Parameters.AddWithValue(
                            "@odevId", seciliOdevId.Value);

                        komut.ExecuteNonQuery();
                    }

                    islem.Commit();
                }

                OdevleriListele();

                MessageBox.Show(
                    "Ödev güncellendi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ödev güncellenemedi: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnOdevSil_Click(object sender, EventArgs e)
        {
            if (!seciliOdevId.HasValue)
                return;

            DialogResult sonuc = MessageBox.Show(
                "Bu ödevi silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (sonuc != DialogResult.Yes)
                return;

            try
            {
                using (var baglanti = Veritabani.BaglantiAc())
                using (var komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"
                DELETE FROM OdevTanimlari
                WHERE Id = @odevId
                AND OgretmenId = @ogretmenId
                AND NOT EXISTS
                (
                    SELECT 1
                    FROM Odevler
                    WHERE OdevTanimId = @odevId
                );";

                    komut.Parameters.AddWithValue(
                        "@odevId", seciliOdevId.Value);

                    komut.Parameters.AddWithValue(
                        "@ogretmenId", ogretmenId);

                    if (komut.ExecuteNonQuery() != 1)
                    {
                        MessageBox.Show(
                            "Ödev silinemedi. Bu ödeve teslim yapılmış olabilir.",
                            "Uyarı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        OdevleriListele();
                        return;
                    }
                }

                OdevleriListele();

                MessageBox.Show(
                    "Ödev silindi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ödev silinemedi: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void TeslimleriListele()
        {
            try
            {
                using (var baglanti = Veritabani.BaglantiAc())
                using (var komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"
                SELECT
                    t.Id AS SubmissionId,
                    k.AdSoyad AS [Öğrenci],
                    o.Baslik AS [Ödev],
                    t.DosyaAdi AS [PDF Dosyası],
                    t.YuklemeTarihi AS [Teslim Tarihi],
                    t.TeslimAciklamasi AS SubmissionDescription,
                    t.Puan AS Puan

                FROM Odevler t

                INNER JOIN OdevTanimlari o
                    ON t.OdevTanimId = o.Id

                INNER JOIN Kullanicilar k
                    ON t.OgrenciId = k.Id

                WHERE o.OgretmenId = @ogretmenId

                ORDER BY t.YuklemeTarihi DESC;";

                    komut.Parameters.AddWithValue(
                        "@ogretmenId", ogretmenId);

                    using (var okuyucu = komut.ExecuteReader())
                    {
                        DataTable tablo = new DataTable();
                        tablo.Load(okuyucu);

                        dgvTeslimler.DataSource = null;
                        dgvTeslimler.Columns.Clear();

                        dgvTeslimler.AutoGenerateColumns = true;
                        dgvTeslimler.DataSource = tablo;

                        if (chkPuansiz.Checked)
                        {
                            tablo.DefaultView.RowFilter = "Puan IS NULL";
                        }






                        int toplam = tablo.Rows.Count;

                        lblTeslimListesi.Text = $"Öğrenci Teslimleri: {toplam} teslim";

                        int puansiz = 0;
                        int puanToplam = 0;
                        foreach (DataRow row in tablo.Rows)
                        {
                            if (row["Puan"] == DBNull.Value)
                                puansiz++;
                            else
                                puanToplam += Convert.ToInt32(row["Puan"]);
                        }
                        lblTeslimListesi.Text += $", {puansiz} puansız teslim";

                        int puanli = toplam - puansiz;

                        if (puanli > 0)
                        {
                            double ortalama =(double) puanToplam / puanli;
                            lblTeslimListesi.Text += $", {ortalama:F1} puan ortalaması";
                        }
                        

                        dgvTeslimler.Columns["SubmissionId"]
                            .Visible = false;

                        dgvTeslimler.Columns["SubmissionDescription"]
                            .Visible = false;

                        dgvTeslimler.Columns["Puan"]
                            .DefaultCellStyle.NullValue = "Puanlanmadı";

                        dgvTeslimler.ClearSelection();
                        TeslimSecimiDegisti(dgvTeslimler, EventArgs.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Teslimler yüklenemedi: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TeslimSecimiDegisti(object sender, EventArgs e)
        {
            seciliTeslimId = null;

            txtTeslimDetayAciklama.Clear();
            nudPuan.Value = 0;

            btnPdfAc.Enabled = false;
            btnPdfIndir.Enabled = false;
            btnPuanKaydet.Enabled = false;
            nudPuan.Enabled = false;

            if (dgvTeslimler.SelectedRows.Count != 1)
                return;

            var satir = dgvTeslimler.SelectedRows[0]
                .DataBoundItem as DataRowView;

            if (satir == null)
                return;

            seciliTeslimId =
                Convert.ToInt64(satir["SubmissionId"]);

            txtTeslimDetayAciklama.Text =
                Convert.ToString(satir["SubmissionDescription"]);

            if (satir["Puan"] != DBNull.Value)
            {
                decimal puan = Convert.ToDecimal(satir["Puan"]);

                if (puan >= nudPuan.Minimum &&
                    puan <= nudPuan.Maximum)
                {
                    nudPuan.Value = puan;
                }
            }

            nudPuan.Enabled = true;
            btnPuanKaydet.Enabled = true;

            btnPdfAc.Enabled = true;
            btnPdfIndir.Enabled = true;
        }

        private void btnPuanKaydet_Click(object sender, EventArgs e)
        {
            if (!seciliTeslimId.HasValue)
                return;

            int puan = (int)nudPuan.Value;

            try
            {
                using (var baglanti = Veritabani.BaglantiAc())
                using (var komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"
                UPDATE Odevler
                SET Puan = @puan
                WHERE Id = @teslimId
                AND EXISTS
                (
                    SELECT 1
                    FROM OdevTanimlari o
                    WHERE o.Id = Odevler.OdevTanimId
                    AND o.OgretmenId = @ogretmenId
                );";

                    komut.Parameters.AddWithValue(
                        "@puan", puan);

                    komut.Parameters.AddWithValue(
                        "@teslimId", seciliTeslimId.Value);

                    komut.Parameters.AddWithValue(
                        "@ogretmenId", ogretmenId);

                    if (komut.ExecuteNonQuery() != 1)
                    {
                        MessageBox.Show(
                            "Puan kaydedilemedi.",
                            "Uyarı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                TeslimleriListele();

                MessageBox.Show(
                    "Puan kaydedildi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Puan kaydedilemedi: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private byte[] TeslimPdfGetir(long teslimId, out string dosyaAdi)
        {
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"
            SELECT t.DosyaAdi, t.Dosya
            FROM Odevler t
            INNER JOIN OdevTanimlari o
                ON t.OdevTanimId = o.Id
            WHERE t.Id = @teslimId
            AND o.OgretmenId = @ogretmenId;";

                komut.Parameters.AddWithValue(
                    "@teslimId", teslimId);

                komut.Parameters.AddWithValue(
                    "@ogretmenId", ogretmenId);

                using (var okuyucu = komut.ExecuteReader())
                {
                    if (!okuyucu.Read())
                    {
                        throw new InvalidOperationException(
                            "Teslim bulunamadı.");
                    }

                    dosyaAdi = Path.GetFileName(
                        Convert.ToString(okuyucu["DosyaAdi"]));

                    byte[] dosya = okuyucu["Dosya"] as byte[];

                    if (dosya == null ||
                        dosya.Length < 5 ||
                        Encoding.ASCII.GetString(dosya, 0, 5) != "%PDF-")
                    {
                        throw new InvalidDataException(
                            "Kayıtlı dosya geçerli bir PDF değil.");
                    }

                    return dosya;
                }
            }
        }

        private void btnPdfAc_Click(object sender, EventArgs e)
        {
            if (!seciliTeslimId.HasValue)
                return;

            try
            {
                string dosyaAdi;

                byte[] dosya = TeslimPdfGetir(
                    seciliTeslimId.Value, out dosyaAdi);

                string geciciYol = Path.Combine(
                    Path.GetTempPath(),
                    "HomeworkTracker-PDF-" +
                    Guid.NewGuid().ToString("N") + ".pdf");

                File.WriteAllBytes(geciciYol, dosya);

                Process.Start(new ProcessStartInfo
                {
                    FileName = geciciYol,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "PDF açılamadı: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnPdfIndir_Click(object sender, EventArgs e)
        {
            if (!seciliTeslimId.HasValue)
                return;

            try
            {
                string dosyaAdi;

                byte[] dosya = TeslimPdfGetir(
                    seciliTeslimId.Value, out dosyaAdi);

                using (SaveFileDialog pencere = new SaveFileDialog())
                {
                    pencere.Filter = "PDF Dosyaları (*.pdf)|*.pdf";
                    pencere.DefaultExt = "pdf";
                    pencere.AddExtension = true;
                    pencere.OverwritePrompt = true;

                    pencere.FileName =
                        string.IsNullOrWhiteSpace(dosyaAdi)
                        ? "Teslim.pdf"
                        : Path.GetFileNameWithoutExtension(dosyaAdi)
                            + ".pdf";

                    if (pencere.ShowDialog() != DialogResult.OK)
                        return;

                    File.WriteAllBytes(pencere.FileName, dosya);
                }

                MessageBox.Show(
                    "PDF kaydedildi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "PDF kaydedilemedi: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void chkPuansiz_CheckedChanged(object sender, EventArgs e)
        {
            TeslimleriListele();
        }
    }
}
