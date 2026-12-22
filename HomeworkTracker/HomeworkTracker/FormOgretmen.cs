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
        private readonly string adSoyad;
        private long? seciliOdevId;
        private long? seciliTeslimId;

        private MaterialComboBox submissionClassPicker;
        private bool loadingSubmissionClasses;
        public FormOgretmen(int id, string adSoyad)
        {
            InitializeComponent();

            ogretmenId = id;
            this.adSoyad = adSoyad;

            InitializeAnalyticsTab();

            InitializeClassManagementTab();

            InitializeAssignmentClassPicker();
            InitializeSubmissionClassFilter();




            DiliUygula();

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
                    TeslimleriListele(true);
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
            string yazi = Dil.Sec("Yaklaşan", "Upcoming");

            if (durum == "Aktif")
            {
                renk = Color.Green;
                yazi = Dil.Sec("Aktif", "Active");
            }
            else if (durum == "Süresi Doldu")
            {
                renk = Color.Firebrick;
                yazi = Dil.Sec("Süresi Doldu", "Expired");
            }

            // Tablodaki veri Türkçe kalır, sadece ekranda görünen yazı çevrilir.
            e.Value = yazi;

            e.CellStyle.ForeColor = renk;
            e.CellStyle.SelectionForeColor = renk;
        }

        private void btnDil_Click(object sender, EventArgs e)
        {
            Dil.Degistir();
            DiliUygula();
            TeslimleriListele(true); // özet yazısı yenilensin
        }

        // Ekrandaki yazıları seçili dile göre yeniden yazar.
        private void DiliUygula()
        {
            Text = Dil.Sec("Ödev Takip - Öğretmen", "Homework Tracker - Teacher");
            lblHosgeldin.Text = Dil.Sec("Hoş geldin, ", "Welcome, ") + adSoyad;
            tabOdevler.Text = Dil.Sec("Ödevler", "Assignments");
            tabTeslimler.Text = Dil.Sec("Teslimler", "Submissions");
            lblOdevListesi.Text = Dil.Sec("Ödev Listesi", "Assignment List");
            lblOdevDetay.Text = Dil.Sec("Ödev Bilgileri", "Assignment Details");
            txtOdevBaslik.Hint = Dil.Sec("Başlık", "Title");
            txtOdevAciklama.Hint = Dil.Sec("Açıklama", "Description");
            lblBaslangic.Text = Dil.Sec("Başlangıç", "Start");
            lblBitis.Text = Dil.Sec("Son Teslim", "Due Date");
            btnOdevEkle.Text = Dil.Sec("Ödev Oluştur", "Create");
            btnOdevGuncelle.Text = Dil.Sec("Güncelle", "Update");
            btnOdevSil.Text = Dil.Sec("Sil", "Delete");
            btnTemizle.Text = Dil.Sec("Temizle", "Clear");
            btnEtmeyenler.Text = Dil.Sec("Teslim Etmeyenler", "Not Submitted");
            chkPuansiz.Text = Dil.Sec("Sadece puanlanmayanlar", "Ungraded only");
            lblTeslimDetay.Text = Dil.Sec("Teslim Detayı ve Puanlama", "Submission Details and Grading");
            txtTeslimDetayAciklama.Hint = Dil.Sec("Öğrencinin Açıklaması", "Student's Note");
            btnPdfAc.Text = Dil.Sec("PDF Aç", "Open PDF");
            btnPdfIndir.Text = Dil.Sec("PDF İndir", "Download PDF");
            lblPuan.Text = Dil.Sec("Puan (0-100)", "Grade (0-100)");
            btnPuanKaydet.Text = Dil.Sec("Puanı Kaydet", "Save Grade");
            btnOgrenciler.Text = Dil.Sec("Öğrenciler", "Students");
            btnCikis.Text = Dil.Sec("Çıkış Yap", "Log Out");
            btnDil.Text = Dil.ButonYazisi;

            OdevSutunlariniCevir();
            ApplyAnalyticsLanguage();
            ApplyClassManagementLanguage();
            ApplyAssignmentClassLanguage();


            Invalidate(true);
        }

        private void OdevSutunlariniCevir()
        {
            Dil.SutunBasligi(dgvOdevler, "Başlık", "Title");
            Dil.SutunBasligi(dgvOdevler, "Açıklama", "Description");
            Dil.SutunBasligi(dgvOdevler, "Başlangıç", "Start");
            Dil.SutunBasligi(dgvOdevler, "Son Teslim", "Due Date");
            Dil.SutunBasligi(dgvOdevler, "Durum", "Status");
            Dil.SutunBasligi(dgvOdevler, "Teslim Sayısı", "Submissions");

            if (dgvOdevler.Columns.Contains("ClassName"))
            {
                dgvOdevler.Columns["ClassName"].HeaderText =
                    Dil.Sec("Sınıf", "Class");
            }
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
                    o.ClassId AS ClassId,
                    c.Name AS ClassName,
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

               INNER JOIN Classes c
               ON c.Id = o.ClassId
                AND c.TeacherId = o.OgretmenId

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
                        dgvOdevler.Columns["ClassId"].Visible = false;
                        OdevSutunlariniCevir();
                        OdevFormunuTemizle();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Dil.Sec("Ödevler yüklenemedi: ", "Assignments could not be loaded: ") + ex.Message,
                    Dil.Sec("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnOdevEkle_Click(object sender, EventArgs e)
        {
            string baslik = txtOdevBaslik.Text.Trim();

            string aciklama = txtOdevAciklama.Text.Trim();

            long? classId = GetAssignmentClassId();

            if (!classId.HasValue)
            {
                MessageBox.Show(
                    Dil.Sec(
                        "Lütfen bir sınıf seçin.",
                        "Please select a class."),

                    Dil.Sec("Uyarı", "Warning"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(baslik)
                || string.IsNullOrWhiteSpace(aciklama))
            {
                MessageBox.Show(
                    Dil.Sec(
                        "Lütfen başlık ve açıklama girin.",
                        "Please enter a title and description."),

                    Dil.Sec("Uyarı", "Warning"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dtpBitis.Value < dtpBaslangic.Value)
            {
                MessageBox.Show(
                    Dil.Sec(
                        "Son teslim tarihi başlangıçtan önce olamaz.",
                        "The due date cannot be earlier than the start date."),

                    Dil.Sec("Uyarı", "Warning"),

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
                    ClassId,
                    Baslik,
                    Aciklama,
                    BaslangicTarihi,
                    BitisTarihi
                )

                SELECT
                    @ogretmenId,
                    c.Id,
                    @baslik,
                    @aciklama,
                    @baslangic,
                    @bitis

                FROM Classes c

                WHERE c.Id = @classId

                    AND c.TeacherId = @ogretmenId;
            ";

                    komut.Parameters.AddWithValue(
                        "@classId", classId.Value);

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
                        MessageBox.Show(
                            Dil.Sec(
                                "Seçilen sınıf geçersiz.",
                                "The selected class is invalid."),

                            Dil.Sec("Uyarı", "Warning"),

                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                OdevleriListele();

                MessageBox.Show(
                    Dil.Sec(
                        "Ödev oluşturuldu.",
                        "Assignment created."),

                    Dil.Sec("Başarılı", "Success"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Dil.Sec(
                        "Ödev oluşturulamadı: ",
                        "Assignment could not be created: ")
                    + ex.Message,

                    Dil.Sec("Hata", "Error"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void OdevSecimiDegisti(object sender, EventArgs e)
        {
            seciliOdevId = null;
            ResetAssignmentClassSelection();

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
            SelectAssignmentClass(
    Convert.ToInt64(satir["ClassId"]));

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
            ResetAssignmentClassSelection();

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
                    Dil.Sec("Lütfen başlık ve açıklama girin.", "Please enter a title and description."),
                    Dil.Sec("Uyarı", "Warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dtpBitis.Value < dtpBaslangic.Value)
            {
                MessageBox.Show(
                    Dil.Sec("Son teslim tarihi başlangıçtan önce olamaz.", "The due date cannot be earlier than the start date."),
                    Dil.Sec("Uyarı", "Warning"),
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
                                Dil.Sec("Ödev güncellenemedi. Yapılmış teslimler yeni tarihlerin dışında kalıyor olabilir.", "The assignment could not be updated. Existing submissions may fall outside the new dates."),
                                Dil.Sec("Uyarı", "Warning"),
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
                    Dil.Sec("Ödev güncellendi.", "Assignment updated."),
                    Dil.Sec("Başarılı", "Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Dil.Sec("Ödev güncellenemedi: ", "Assignment could not be updated: ") + ex.Message,
                    Dil.Sec("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnOdevSil_Click(object sender, EventArgs e)
        {
            if (!seciliOdevId.HasValue)
                return;

            DialogResult sonuc = MessageBox.Show(
                Dil.Sec("Bu ödevi silmek istediğinize emin misiniz?", "Are you sure you want to delete this assignment?"),
                Dil.Sec("Silme Onayı", "Confirm Delete"),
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
                            Dil.Sec("Ödev silinemedi. Bu ödeve teslim yapılmış olabilir.", "The assignment could not be deleted. It may have submissions."),
                            Dil.Sec("Uyarı", "Warning"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        OdevleriListele();
                        return;
                    }
                }

                OdevleriListele();

                MessageBox.Show(
                    Dil.Sec("Ödev silindi.", "Assignment deleted."),
                    Dil.Sec("Başarılı", "Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Dil.Sec("Ödev silinemedi: ", "Assignment could not be deleted: ") + ex.Message,
                    Dil.Sec("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void TeslimleriListele(bool refreshClasses = false)
        {
            try
            {

                if (refreshClasses ||
    submissionClassPicker.DataSource == null)
                {
                    RefreshSubmissionClasses();
                }

                using (var baglanti = Veritabani.BaglantiAc())
                using (var komut = baglanti.CreateCommand())
                {
                    komut.CommandText = @"
    SELECT
        t.Id AS SubmissionId,
        c.Name AS ClassName,
        k.AdSoyad AS [Öğrenci],
        o.Baslik AS [Ödev],
        t.DosyaAdi AS [PDF Dosyası],
        t.YuklemeTarihi AS [Teslim Tarihi],
        t.TeslimAciklamasi AS SubmissionDescription,
        t.Puan AS Puan

    FROM Odevler t

    INNER JOIN OdevTanimlari o
        ON t.OdevTanimId = o.Id

    INNER JOIN Classes c
        ON c.Id = o.ClassId
        AND c.TeacherId = o.OgretmenId

    INNER JOIN Kullanicilar k
        ON t.OgrenciId = k.Id

    WHERE o.OgretmenId = @ogretmenId

    AND (@classId = 0 OR o.ClassId = @classId)

    ORDER BY t.YuklemeTarihi DESC;";

                    komut.Parameters.AddWithValue(
                        "@ogretmenId", ogretmenId);

                    komut.Parameters.AddWithValue(
    "@classId", GetSelectedSubmissionClassId());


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

                        lblTeslimListesi.Text = Dil.Sec(
                            $"Öğrenci Teslimleri: {toplam} teslim",
                            $"Student Submissions: {toplam} total");

                        int puansiz = 0;
                        int puanToplam = 0;
                        foreach (DataRow row in tablo.Rows)
                        {
                            if (row["Puan"] == DBNull.Value)
                                puansiz++;
                            else
                                puanToplam += Convert.ToInt32(row["Puan"]);
                        }
                        lblTeslimListesi.Text += Dil.Sec(
                            $", {puansiz} puansız teslim",
                            $", {puansiz} ungraded");

                        int puanli = toplam - puansiz;

                        if (puanli > 0)
                        {
                            double ortalama =(double) puanToplam / puanli;
                            lblTeslimListesi.Text += Dil.Sec(
                                $", {ortalama:F1} puan ortalaması",
                                $", average grade {ortalama:F1}");
                        }

                        dgvTeslimler.Columns["ClassName"].HeaderText = Dil.Sec("Sınıf", "Class");
                        Dil.SutunBasligi(dgvTeslimler, "Öğrenci", "Student");
                        Dil.SutunBasligi(dgvTeslimler, "Ödev", "Assignment");
                        Dil.SutunBasligi(dgvTeslimler, "PDF Dosyası", "PDF File");
                        Dil.SutunBasligi(dgvTeslimler, "Teslim Tarihi", "Submitted At");
                        Dil.SutunBasligi(dgvTeslimler, "Puan", "Grade");

                        dgvTeslimler.Columns["SubmissionId"]
                            .Visible = false;

                        dgvTeslimler.Columns["SubmissionDescription"]
                            .Visible = false;

                        dgvTeslimler.Columns["Puan"]
                            .DefaultCellStyle.NullValue = Dil.Sec("Puanlanmadı", "Not Graded");

                        dgvTeslimler.ClearSelection();
                        TeslimSecimiDegisti(dgvTeslimler, EventArgs.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Dil.Sec("Teslimler yüklenemedi: ", "Submissions could not be loaded: ") + ex.Message,
                    Dil.Sec("Hata", "Error"),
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
                            Dil.Sec("Puan kaydedilemedi.", "The grade could not be saved."),
                            Dil.Sec("Uyarı", "Warning"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                TeslimleriListele();

                MessageBox.Show(
                    Dil.Sec("Puan kaydedildi.", "Grade saved."),
                    Dil.Sec("Başarılı", "Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Dil.Sec("Puan kaydedilemedi: ", "The grade could not be saved: ") + ex.Message,
                    Dil.Sec("Hata", "Error"),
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
                            Dil.Sec("Teslim bulunamadı.", "Submission not found."));
                    }

                    dosyaAdi = Path.GetFileName(
                        Convert.ToString(okuyucu["DosyaAdi"]));

                    byte[] dosya = okuyucu["Dosya"] as byte[];

                    if (dosya == null ||
                        dosya.Length < 5 ||
                        Encoding.ASCII.GetString(dosya, 0, 5) != "%PDF-")
                    {
                        throw new InvalidDataException(
                            Dil.Sec("Kayıtlı dosya geçerli bir PDF değil.", "The stored file is not a valid PDF."));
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
                    Dil.Sec("PDF açılamadı: ", "The PDF could not be opened: ") + ex.Message,
                    Dil.Sec("Hata", "Error"),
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
                    pencere.Filter = Dil.Sec("PDF Dosyaları (*.pdf)|*.pdf", "PDF Files (*.pdf)|*.pdf");
                    pencere.DefaultExt = "pdf";
                    pencere.AddExtension = true;
                    pencere.OverwritePrompt = true;

                    pencere.FileName =
                        string.IsNullOrWhiteSpace(dosyaAdi)
                        ? Dil.Sec("Teslim.pdf", "Submission.pdf")
                        : Path.GetFileNameWithoutExtension(dosyaAdi)
                            + ".pdf";

                    if (pencere.ShowDialog() != DialogResult.OK)
                        return;

                    File.WriteAllBytes(pencere.FileName, dosya);
                }

                MessageBox.Show(
                    Dil.Sec("PDF kaydedildi.", "PDF saved."),
                    Dil.Sec("Başarılı", "Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Dil.Sec("PDF kaydedilemedi: ", "The PDF could not be saved: ") + ex.Message,
                    Dil.Sec("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void chkPuansiz_CheckedChanged(object sender, EventArgs e)
        {
            TeslimleriListele();
        }

        private void btnEtmeyenler_Click(object sender, EventArgs e)
        {
            if (!seciliOdevId.HasValue)
            {
                MessageBox.Show(
                    Dil.Sec("Önce bir ödev seçmelisiniz.", "Select an assignment first."),
                    Dil.Sec("Uyarı", "Warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            using (var baglanti = Veritabani.BaglantiAc())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"

    SELECT k.AdSoyad

    FROM OdevTanimlari a

    INNER JOIN Classes c
        ON c.Id = a.ClassId
        AND c.TeacherId = a.OgretmenId

    INNER JOIN ClassStudents m
        ON m.ClassId = c.Id

    INNER JOIN Kullanicilar k
        ON k.Id = m.StudentId

    LEFT JOIN Odevler t
        ON t.OgrenciId = k.Id
        AND t.OdevTanimId = a.Id

    WHERE a.Id = @odevId

        AND a.OgretmenId = @ogretmenId

        AND k.Rol = 'Ogrenci'

        AND m.JoinedAt <= a.BitisTarihi

        AND t.Id IS NULL

    ORDER BY k.AdSoyad;";

                komut.Parameters.AddWithValue(
                    "@odevId", seciliOdevId.Value);

                komut.Parameters.AddWithValue(
    "@ogretmenId", ogretmenId);

                var isimler = new List<string>();
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        isimler.Add(Convert.ToString(okuyucu["AdSoyad"]));
                    }
                }
                if (isimler.Count == 0)
                {
                    MessageBox.Show(
                        Dil.Sec("Tüm öğrenciler ödevi teslim etmiş.", "All students have submitted this assignment."),
                        Dil.Sec("Bilgi", "Info"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show(
                    Dil.Sec("Ödevi teslim etmeyen öğrenciler:\n\n", "Students who have not submitted:\n\n") +
                    string.Join("\n", isimler),
                    Dil.Sec("Bilgi", "Info"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnOgrenciler_Click(object sender, EventArgs e)
        {
            using (var form = new FormOgrenciler())
            {
                form.ShowDialog();
            }

            // Dil o formda değişmiş olabilir.
            DiliUygula();
            TeslimleriListele();
        }

        private void InitializeSubmissionClassFilter()
        {
            submissionClassPicker = new MaterialComboBox
            {
                Name = "submissionClassPicker",
                Hint = Dil.Sec("Sınıf", "Class"),
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 3, 12, 4)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 60F));

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 40F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 56F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            kartTeslimListesi.SuspendLayout();

            kartTeslimListesi.Controls.Remove(lblTeslimListesi);
            kartTeslimListesi.Controls.Remove(chkPuansiz);
            kartTeslimListesi.Controls.Remove(dgvTeslimler);

            lblTeslimListesi.Dock = DockStyle.Fill;
            lblTeslimListesi.AutoSize = false;
            lblTeslimListesi.Margin = new Padding(0);

            chkPuansiz.Anchor = AnchorStyles.Right;
            dgvTeslimler.Dock = DockStyle.Fill;

            layout.Controls.Add(lblTeslimListesi, 0, 0);
            layout.SetColumnSpan(lblTeslimListesi, 2);

            layout.Controls.Add(submissionClassPicker, 0, 1);
            layout.Controls.Add(chkPuansiz, 1, 1);

            layout.Controls.Add(dgvTeslimler, 0, 2);
            layout.SetColumnSpan(dgvTeslimler, 2);

            kartTeslimListesi.Controls.Add(layout);

            kartTeslimListesi.ResumeLayout(true);

            submissionClassPicker.SelectedIndexChanged +=
                (sender, e) =>
                {
                    if (!loadingSubmissionClasses)
                        TeslimleriListele();
                };
        }

        private long GetSelectedSubmissionClassId()
        {
            long classId;

            if (submissionClassPicker != null &&
                long.TryParse(
                    Convert.ToString(
                        submissionClassPicker.SelectedValue),
                    out classId))
            {
                return classId;
            }

            return 0;
        }

        private void RefreshSubmissionClasses()
        {
            long selectedClassId = GetSelectedSubmissionClassId();

            loadingSubmissionClasses = true;

            try
            {
                DataTable options = new DataTable();

                options.Columns.Add("ClassId", typeof(long));
                options.Columns.Add("ClassName", typeof(string));

                options.Rows.Add(
                    0L,
                    Dil.Sec("Tüm Sınıflar", "All Classes"));

                DataTable classes =
                    ClassService.GetClasses(ogretmenId);

                foreach (DataRow row in classes.Rows)
                {
                    options.Rows.Add(
                        Convert.ToInt64(row["ClassId"]),
                        Convert.ToString(row["ClassName"]));
                }

                submissionClassPicker.Hint =
                    Dil.Sec("Sınıf", "Class");

                submissionClassPicker.DisplayMember = "ClassName";
                submissionClassPicker.ValueMember = "ClassId";
                submissionClassPicker.DataSource = options;

                submissionClassPicker.SelectedValue =
                    selectedClassId;

                if (submissionClassPicker.SelectedIndex < 0)
                    submissionClassPicker.SelectedIndex = 0;
            }
            finally
            {
                loadingSubmissionClasses = false;
            }
        }

    }
}
