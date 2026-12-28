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
    public partial class TeacherForm : MaterialForm
    {
        private readonly int ogretmenId;
        private readonly string adSoyad;
        private long? seciliOdevId;
        private long? seciliTeslimId;

        private MaterialComboBox submissionClassPicker;
        private bool loadingSubmissionClasses;
        public TeacherForm(int id, string adSoyad)
        {
            InitializeComponent();

            ogretmenId = id;
            this.adSoyad = adSoyad;

            InitializeAnalyticsTab();

            InitializeClassManagementTab();

            InitializeAssignmentClassPicker();
            InitializeSubmissionClassFilter();




            ApplyLanguage();

            // Renkleri giriş ekranı ayarladı, burada aynı tema kullanılıyor.
            var tema = MaterialSkinManager.Instance;
            tema.EnforceBackcolorOnAllComponents = false;
            tema.AddFormToManage(this);
            FormClosed += (sender, e) => tema.RemoveFormToManage(this);

            ConfigureGrid(dgvOdevler);
            ConfigureGrid(dgvTeslimler);
            dgvOdevler.CellFormatting += FormatAssignmentStatusCell;

            dtpBaslangic.Value = DateTime.Now;
            dtpBitis.Value = DateTime.Now.AddDays(7);

            // Yapıcıda doldurulursa gizlenen Id sütunu yeniden görünebiliyor.
            Load += (sender, e) =>
            {
                RefreshAssignmentList();
                RefreshSubmissionList();
            };

            dgvOdevler.SelectionChanged += HandleAssignmentSelectionChanged;

            btnTemizle.Click += (sender, e) =>
                ClearAssignmentForm();

            Shown += (sender, e) =>
                ClearAssignmentForm();

            btnOdevEkle.Click += HandleCreateAssignmentClick;
            btnOdevGuncelle.Click += HandleUpdateAssignmentClick;
            btnOdevSil.Click += HandleDeleteAssignmentClick;
            dgvTeslimler.SelectionChanged += HandleSubmissionSelectionChanged;

            btnPuanKaydet.Click += HandleSaveGradeClick;
            btnPdfAc.Click += HandleOpenPdfClick;
            btnPdfIndir.Click += HandleDownloadPdfClick;

            tabOgretmen.SelectedIndexChanged += (sender, e) =>
            {
                if (tabOgretmen.SelectedTab == tabTeslimler)
                {
                    RefreshSubmissionList(true);
                }
            };
        }

        private void ConfigureGrid(DataGridView tablo)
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
        private void FormatAssignmentStatusCell(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvOdevler.Columns[e.ColumnIndex].Name != "Durum")
                return;

            string durum = Convert.ToString(e.Value);
            Color renk = Color.DarkOrange; // Yaklaşan
            string yazi = Localization.SelectText("Yaklaşan", "Upcoming");

            if (durum == "Aktif")
            {
                renk = Color.Green;
                yazi = Localization.SelectText("Aktif", "Active");
            }
            else if (durum == "Süresi Doldu")
            {
                renk = Color.Firebrick;
                yazi = Localization.SelectText("Süresi Doldu", "Expired");
            }

            // Tablodaki veri Türkçe kalır, sadece ekranda görünen yazı çevrilir.
            e.Value = yazi;

            e.CellStyle.ForeColor = renk;
            e.CellStyle.SelectionForeColor = renk;
        }

        private void HandleLanguageButtonClick(object sender, EventArgs e)
        {
            Localization.ToggleLanguage();
            ApplyLanguage();
            RefreshSubmissionList(true); // özet yazısı yenilensin
        }

        // Ekrandaki yazıları seçili dile göre yeniden yazar.
        private void ApplyLanguage()
        {
            Text = Localization.SelectText("Ödev Takip - Öğretmen", "Homework Tracker - Teacher");
            lblHosgeldin.Text = Localization.SelectText("Hoş geldin, ", "Welcome, ") + adSoyad;
            tabOdevler.Text = Localization.SelectText("Ödevler", "Assignments");
            tabTeslimler.Text = Localization.SelectText("Teslimler", "Submissions");
            lblOdevListesi.Text = Localization.SelectText("Ödev Listesi", "Assignment List");
            lblOdevDetay.Text = Localization.SelectText("Ödev Bilgileri", "Assignment Details");
            txtOdevBaslik.Hint = Localization.SelectText("Başlık", "Title");
            txtOdevAciklama.Hint = Localization.SelectText("Açıklama", "Description");
            lblBaslangic.Text = Localization.SelectText("Başlangıç", "Start");
            lblBitis.Text = Localization.SelectText("Son Teslim", "Due Date");
            btnOdevEkle.Text = Localization.SelectText("Ödev Oluştur", "Create");
            btnOdevGuncelle.Text = Localization.SelectText("Güncelle", "Update");
            btnOdevSil.Text = Localization.SelectText("Sil", "Delete");
            btnTemizle.Text = Localization.SelectText("Temizle", "Clear");
            btnEtmeyenler.Text = Localization.SelectText("Teslim Etmeyenler", "Not Submitted");
            chkPuansiz.Text = Localization.SelectText("Sadece puanlanmayanlar", "Ungraded only");
            lblTeslimDetay.Text = Localization.SelectText("Teslim Detayı ve Puanlama", "Submission Details and Grading");
            txtTeslimDetayAciklama.Hint = Localization.SelectText("Öğrencinin Açıklaması", "Student's Note");
            btnPdfAc.Text = Localization.SelectText("PDF Aç", "Open PDF");
            btnPdfIndir.Text = Localization.SelectText("PDF İndir", "Download PDF");
            lblPuan.Text = Localization.SelectText("Puan (0-100)", "Grade (0-100)");
            btnPuanKaydet.Text = Localization.SelectText("Puanı Kaydet", "Save Grade");
            btnOgrenciler.Text = Localization.SelectText("Öğrencilerim", "My Students");
            btnCikis.Text = Localization.SelectText("Çıkış Yap", "Log Out");
            btnDil.Text = Localization.ButonYazisi;

            LocalizeAssignmentColumns();
            ApplyAnalyticsLanguage();
            ApplyClassManagementLanguage();
            ApplyAssignmentClassLanguage();


            Invalidate(true);
        }

        private void LocalizeAssignmentColumns()
        {
            Localization.SetColumnHeader(dgvOdevler, "Başlık", "Title");
            Localization.SetColumnHeader(dgvOdevler, "Açıklama", "Description");
            Localization.SetColumnHeader(dgvOdevler, "Başlangıç", "Start");
            Localization.SetColumnHeader(dgvOdevler, "Son Teslim", "Due Date");
            Localization.SetColumnHeader(dgvOdevler, "Durum", "Status");
            Localization.SetColumnHeader(dgvOdevler, "Teslim Sayısı", "Submissions");

            if (dgvOdevler.Columns.Contains("ClassName"))
            {
                dgvOdevler.Columns["ClassName"].HeaderText =
                    Localization.SelectText("Sınıf", "Class");
            }
        }

        private void HandleLogOutClick(object sender, EventArgs e)
        {
            Close();
        }

        private void RefreshAssignmentList()
        {
            try
            {
                using (var baglanti = Database.OpenConnection())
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
                        LocalizeAssignmentColumns();
                        ClearAssignmentForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Localization.SelectText("Ödevler yüklenemedi: ", "Assignments could not be loaded: ") + ex.Message,
                    Localization.SelectText("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void HandleCreateAssignmentClick(object sender, EventArgs e)
        {
            string baslik = txtOdevBaslik.Text.Trim();

            string aciklama = txtOdevAciklama.Text.Trim();

            long? classId = GetAssignmentClassId();

            if (!classId.HasValue)
            {
                MessageBox.Show(
                    Localization.SelectText(
                        "Lütfen bir sınıf seçin.",
                        "Please select a class."),

                    Localization.SelectText("Uyarı", "Warning"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(baslik)
                || string.IsNullOrWhiteSpace(aciklama))
            {
                MessageBox.Show(
                    Localization.SelectText(
                        "Lütfen başlık ve açıklama girin.",
                        "Please enter a title and description."),

                    Localization.SelectText("Uyarı", "Warning"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dtpBitis.Value < dtpBaslangic.Value)
            {
                MessageBox.Show(
                    Localization.SelectText(
                        "Son teslim tarihi başlangıçtan önce olamaz.",
                        "The due date cannot be earlier than the start date."),

                    Localization.SelectText("Uyarı", "Warning"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (var baglanti = Database.OpenConnection())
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
                            Localization.SelectText(
                                "Seçilen sınıf geçersiz.",
                                "The selected class is invalid."),

                            Localization.SelectText("Uyarı", "Warning"),

                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                RefreshAssignmentList();

                MessageBox.Show(
                    Localization.SelectText(
                        "Ödev oluşturuldu.",
                        "Assignment created."),

                    Localization.SelectText("Başarılı", "Success"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Localization.SelectText(
                        "Ödev oluşturulamadı: ",
                        "Assignment could not be created: ")
                    + ex.Message,

                    Localization.SelectText("Hata", "Error"),

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void HandleAssignmentSelectionChanged(object sender, EventArgs e)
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


        private void ClearAssignmentForm()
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


        private void HandleUpdateAssignmentClick(object sender, EventArgs e)
        {
            if (!seciliOdevId.HasValue)
                return;

            string baslik = txtOdevBaslik.Text.Trim();
            string aciklama = txtOdevAciklama.Text.Trim();

            if (string.IsNullOrWhiteSpace(baslik) ||
                string.IsNullOrWhiteSpace(aciklama))
            {
                MessageBox.Show(
                    Localization.SelectText("Lütfen başlık ve açıklama girin.", "Please enter a title and description."),
                    Localization.SelectText("Uyarı", "Warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dtpBitis.Value < dtpBaslangic.Value)
            {
                MessageBox.Show(
                    Localization.SelectText("Son teslim tarihi başlangıçtan önce olamaz.", "The due date cannot be earlier than the start date."),
                    Localization.SelectText("Uyarı", "Warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (var baglanti = Database.OpenConnection())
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
                                Localization.SelectText("Ödev güncellenemedi. Yapılmış teslimler yeni tarihlerin dışında kalıyor olabilir.", "The assignment could not be updated. Existing submissions may fall outside the new dates."),
                                Localization.SelectText("Uyarı", "Warning"),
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

                RefreshAssignmentList();

                MessageBox.Show(
                    Localization.SelectText("Ödev güncellendi.", "Assignment updated."),
                    Localization.SelectText("Başarılı", "Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Localization.SelectText("Ödev güncellenemedi: ", "Assignment could not be updated: ") + ex.Message,
                    Localization.SelectText("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void HandleDeleteAssignmentClick(object sender, EventArgs e)
        {
            if (!seciliOdevId.HasValue)
                return;

            DialogResult sonuc = MessageBox.Show(
                Localization.SelectText("Bu ödevi silmek istediğinize emin misiniz?", "Are you sure you want to delete this assignment?"),
                Localization.SelectText("Silme Onayı", "Confirm Delete"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (sonuc != DialogResult.Yes)
                return;

            try
            {
                using (var baglanti = Database.OpenConnection())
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
                            Localization.SelectText("Ödev silinemedi. Bu ödeve teslim yapılmış olabilir.", "The assignment could not be deleted. It may have submissions."),
                            Localization.SelectText("Uyarı", "Warning"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        RefreshAssignmentList();
                        return;
                    }
                }

                RefreshAssignmentList();

                MessageBox.Show(
                    Localization.SelectText("Ödev silindi.", "Assignment deleted."),
                    Localization.SelectText("Başarılı", "Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Localization.SelectText("Ödev silinemedi: ", "Assignment could not be deleted: ") + ex.Message,
                    Localization.SelectText("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void RefreshSubmissionList(bool refreshClasses = false)
        {
            try
            {

                if (refreshClasses ||
    submissionClassPicker.DataSource == null)
                {
                    RefreshSubmissionClasses();
                }

                using (var baglanti = Database.OpenConnection())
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

                        lblTeslimListesi.Text = Localization.SelectText(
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
                        lblTeslimListesi.Text += Localization.SelectText(
                            $", {puansiz} puansız teslim",
                            $", {puansiz} ungraded");

                        int puanli = toplam - puansiz;

                        if (puanli > 0)
                        {
                            double ortalama =(double) puanToplam / puanli;
                            lblTeslimListesi.Text += Localization.SelectText(
                                $", {ortalama:F1} puan ortalaması",
                                $", average grade {ortalama:F1}");
                        }

                        dgvTeslimler.Columns["ClassName"].HeaderText = Localization.SelectText("Sınıf", "Class");
                        Localization.SetColumnHeader(dgvTeslimler, "Öğrenci", "Student");
                        Localization.SetColumnHeader(dgvTeslimler, "Ödev", "Assignment");
                        Localization.SetColumnHeader(dgvTeslimler, "PDF Dosyası", "PDF File");
                        Localization.SetColumnHeader(dgvTeslimler, "Teslim Tarihi", "Submitted At");
                        Localization.SetColumnHeader(dgvTeslimler, "Puan", "Grade");

                        dgvTeslimler.Columns["SubmissionId"]
                            .Visible = false;

                        dgvTeslimler.Columns["SubmissionDescription"]
                            .Visible = false;

                        dgvTeslimler.Columns["Puan"]
                            .DefaultCellStyle.NullValue = Localization.SelectText("Puanlanmadı", "Not Graded");

                        dgvTeslimler.ClearSelection();
                        HandleSubmissionSelectionChanged(dgvTeslimler, EventArgs.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Localization.SelectText("Teslimler yüklenemedi: ", "Submissions could not be loaded: ") + ex.Message,
                    Localization.SelectText("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void HandleSubmissionSelectionChanged(object sender, EventArgs e)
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

        private void HandleSaveGradeClick(object sender, EventArgs e)
        {
            if (!seciliTeslimId.HasValue)
                return;

            int puan = (int)nudPuan.Value;

            try
            {
                using (var baglanti = Database.OpenConnection())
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
                            Localization.SelectText("Puan kaydedilemedi.", "The grade could not be saved."),
                            Localization.SelectText("Uyarı", "Warning"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                RefreshSubmissionList();

                MessageBox.Show(
                    Localization.SelectText("Puan kaydedildi.", "Grade saved."),
                    Localization.SelectText("Başarılı", "Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Localization.SelectText("Puan kaydedilemedi: ", "The grade could not be saved: ") + ex.Message,
                    Localization.SelectText("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private byte[] GetSubmissionPdf(long teslimId, out string dosyaAdi)
        {
            using (var baglanti = Database.OpenConnection())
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
                            Localization.SelectText("Teslim bulunamadı.", "Submission not found."));
                    }

                    dosyaAdi = Path.GetFileName(
                        Convert.ToString(okuyucu["DosyaAdi"]));

                    byte[] dosya = okuyucu["Dosya"] as byte[];

                    if (dosya == null ||
                        dosya.Length < 5 ||
                        Encoding.ASCII.GetString(dosya, 0, 5) != "%PDF-")
                    {
                        throw new InvalidDataException(
                            Localization.SelectText("Kayıtlı dosya geçerli bir PDF değil.", "The stored file is not a valid PDF."));
                    }

                    return dosya;
                }
            }
        }

        private void HandleOpenPdfClick(object sender, EventArgs e)
        {
            if (!seciliTeslimId.HasValue)
                return;

            try
            {
                string dosyaAdi;

                byte[] dosya = GetSubmissionPdf(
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
                    Localization.SelectText("PDF açılamadı: ", "The PDF could not be opened: ") + ex.Message,
                    Localization.SelectText("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void HandleDownloadPdfClick(object sender, EventArgs e)
        {
            if (!seciliTeslimId.HasValue)
                return;

            try
            {
                string dosyaAdi;

                byte[] dosya = GetSubmissionPdf(
                    seciliTeslimId.Value, out dosyaAdi);

                using (SaveFileDialog pencere = new SaveFileDialog())
                {
                    pencere.Filter = Localization.SelectText("PDF Dosyaları (*.pdf)|*.pdf", "PDF Files (*.pdf)|*.pdf");
                    pencere.DefaultExt = "pdf";
                    pencere.AddExtension = true;
                    pencere.OverwritePrompt = true;

                    pencere.FileName =
                        string.IsNullOrWhiteSpace(dosyaAdi)
                        ? Localization.SelectText("Teslim.pdf", "Submission.pdf")
                        : Path.GetFileNameWithoutExtension(dosyaAdi)
                            + ".pdf";

                    if (pencere.ShowDialog() != DialogResult.OK)
                        return;

                    File.WriteAllBytes(pencere.FileName, dosya);
                }

                MessageBox.Show(
                    Localization.SelectText("PDF kaydedildi.", "PDF saved."),
                    Localization.SelectText("Başarılı", "Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Localization.SelectText("PDF kaydedilemedi: ", "The PDF could not be saved: ") + ex.Message,
                    Localization.SelectText("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void HandleUngradedFilterChanged(object sender, EventArgs e)
        {
            RefreshSubmissionList();
        }

        private void HandleShowMissingSubmissionsClick(object sender, EventArgs e)
        {
            if (!seciliOdevId.HasValue)
            {
                MessageBox.Show(
                    Localization.SelectText("Önce bir ödev seçmelisiniz.", "Select an assignment first."),
                    Localization.SelectText("Uyarı", "Warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            using (var baglanti = Database.OpenConnection())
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
                        Localization.SelectText("Tüm öğrenciler ödevi teslim etmiş.", "All students have submitted this assignment."),
                        Localization.SelectText("Bilgi", "Info"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show(
                    Localization.SelectText("Ödevi teslim etmeyen öğrenciler:\n\n", "Students who have not submitted:\n\n") +
                    string.Join("\n", isimler),
                    Localization.SelectText("Bilgi", "Info"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void HandleOpenStudentsClick(object sender, EventArgs e)
        {
            using (var form = new StudentManagementForm(ogretmenId))
            {
                form.ShowDialog(this);
            }

            // Dil o formda değişmiş olabilir.
            ApplyLanguage();
            RefreshSubmissionList();
        }

        private void InitializeSubmissionClassFilter()
        {
            submissionClassPicker = new MaterialComboBox
            {
                Name = "submissionClassPicker",
                Hint = Localization.SelectText("Sınıf", "Class"),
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
                        RefreshSubmissionList();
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
                    Localization.SelectText("Tüm Sınıflar", "All Classes"));

                DataTable classes =
                    ClassService.GetClasses(ogretmenId);

                foreach (DataRow row in classes.Rows)
                {
                    options.Rows.Add(
                        Convert.ToInt64(row["ClassId"]),
                        Convert.ToString(row["ClassName"]));
                }

                submissionClassPicker.Hint =
                    Localization.SelectText("Sınıf", "Class");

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
