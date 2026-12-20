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
    public partial class FormOgretmen : Form
    {
        private readonly int ogretmenId;
        private long? seciliOdevId;
        private long? seciliTeslimId;
        public FormOgretmen(int id, string adSoyad)
        {
            InitializeComponent();

            ogretmenId = id;
            Text = "Welcome, " + adSoyad;

            dtpBaslangic.Value = DateTime.Now;
            dtpBitis.Value = DateTime.Now.AddDays(7);

            OdevleriListele();

            dgvOdevler.SelectionChanged += OdevSecimiDegisti;

            btnTemizle.Click += (sender, e) =>
                OdevFormunuTemizle();

            Shown += (sender, e) =>
                OdevFormunuTemizle();

            btnOdevEkle.Click += btnOdevEkle_Click;
            btnOdevGuncelle.Click += btnOdevGuncelle_Click;
            btnOdevSil.Click += btnOdevSil_Click;
            dgvTeslimler.SelectionChanged += TeslimSecimiDegisti;
            TeslimleriListele();
           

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
                    o.Baslik AS Title,
                    o.Aciklama AS Description,
                    o.BaslangicTarihi AS [Start Date],
                    o.BitisTarihi AS [Due Date],

                    CASE
                        WHEN o.BaslangicTarihi >
                            datetime('now', 'localtime')
                            THEN 'Upcoming'
                        WHEN o.BitisTarihi <
                            datetime('now', 'localtime')
                            THEN 'Expired'
                        ELSE 'Active'
                    END AS Status,

                    (
                        SELECT COUNT(*)
                        FROM Odevler t
                        WHERE t.OdevTanimId = o.Id
                    ) AS Submissions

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
                    "Assignments could not be loaded: " + ex.Message,
                    "Error",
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
                    "Please enter a title and description.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dtpBitis.Value < dtpBaslangic.Value)
            {
                MessageBox.Show(
                    "Due date cannot be earlier than start date.",
                    "Warning",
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
                    "Assignment created successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Assignment could not be created: " + ex.Message,
                    "Error",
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

            txtOdevBaslik.Text = Convert.ToString(satir["Title"]);

            txtOdevAciklama.Text =
                Convert.ToString(satir["Description"]);

            dtpBaslangic.Value = DateTime.ParseExact(
                Convert.ToString(satir["Start Date"]),
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture);

            dtpBitis.Value = DateTime.ParseExact(
                Convert.ToString(satir["Due Date"]),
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
                    "Please enter a title and description.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dtpBitis.Value < dtpBaslangic.Value)
            {
                MessageBox.Show(
                    "Due date cannot be earlier than start date.",
                    "Warning",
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
                                "Assignment could not be updated. Check existing submissions and dates.",
                                "Warning",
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
                    "Assignment updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Assignment could not be updated: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnOdevSil_Click(object sender, EventArgs e)
        {
            if (!seciliOdevId.HasValue)
                return;

            DialogResult sonuc = MessageBox.Show(
                "Are you sure you want to delete this assignment?",
                "Confirm Delete",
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
                            "Assignment cannot be deleted. It may have existing submissions.",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        OdevleriListele();
                        return;
                    }
                }

                OdevleriListele();

                MessageBox.Show(
                    "Assignment deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Assignment could not be deleted: " + ex.Message,
                    "Error",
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
                    k.AdSoyad AS Student,
                    o.Baslik AS Assignment,
                    t.DosyaAdi AS [PDF File],
                    t.YuklemeTarihi AS [Submitted At],
                    t.TeslimAciklamasi AS SubmissionDescription,
                    t.Puan AS Grade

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

                        dgvTeslimler.Columns["SubmissionId"]
                            .Visible = false;

                        dgvTeslimler.Columns["SubmissionDescription"]
                            .Visible = false;

                        dgvTeslimler.Columns["Grade"]
                            .DefaultCellStyle.NullValue = "Not Graded";

                        dgvTeslimler.ClearSelection();
                        TeslimSecimiDegisti(dgvTeslimler, EventArgs.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Submissions could not be loaded: " + ex.Message,
                    "Error",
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

            if (satir["Grade"] != DBNull.Value)
            {
                decimal puan = Convert.ToDecimal(satir["Grade"]);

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
                            "Grade could not be saved.",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                TeslimleriListele();

                MessageBox.Show(
                    "Grade saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Grade could not be saved: " + ex.Message,
                    "Error",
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
                            "Submission could not be found.");
                    }

                    dosyaAdi = Path.GetFileName(
                        Convert.ToString(okuyucu["DosyaAdi"]));

                    byte[] dosya = okuyucu["Dosya"] as byte[];

                    if (dosya == null ||
                        dosya.Length < 5 ||
                        Encoding.ASCII.GetString(dosya, 0, 5) != "%PDF-")
                    {
                        throw new InvalidDataException(
                            "The stored file is not a valid PDF.");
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
                    "PDF could not be opened: " + ex.Message,
                    "Error",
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
                    pencere.Filter = "PDF Files (*.pdf)|*.pdf";
                    pencere.DefaultExt = "pdf";
                    pencere.AddExtension = true;
                    pencere.OverwritePrompt = true;

                    pencere.FileName =
                        string.IsNullOrWhiteSpace(dosyaAdi)
                        ? "Submission.pdf"
                        : Path.GetFileNameWithoutExtension(dosyaAdi)
                            + ".pdf";

                    if (pencere.ShowDialog() != DialogResult.OK)
                        return;

                    File.WriteAllBytes(pencere.FileName, dosya);
                }

                MessageBox.Show(
                    "PDF downloaded successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "PDF could not be downloaded: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    }
}
