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
    public partial class StudentForm : MaterialForm
    {
        private const long EnBuyukDosyaBoyutu = 10 * 1024 * 1024; // 10 MB

        private readonly int ogrenciId;
        private readonly string adSoyad;
        // Opens the student screen for the signed-in student and loads their assignments.
        public StudentForm(int id, string adSoyad)
        {
            InitializeComponent();
            ogrenciId = id;
            this.adSoyad = adSoyad;
            ApplyLanguage();

            // Renkleri giriş ekranı ayarladı, burada aynı tema kullanılıyor.
            var tema = MaterialSkinManager.Instance;
            tema.EnforceBackcolorOnAllComponents = false;
            tema.AddFormToManage(this);
            FormClosed += (sender, e) => tema.RemoveFormToManage(this);

            ConfigureGrid(dgvAktifOdevler);
            ConfigureGrid(dgvSuresiDolanOdevler);

            // Yapıcıda doldurulursa gizlenen Id sütunu yeniden görünebiliyor.
            Load += (sender, e) => RefreshAssignmentList();

            dgvAktifOdevler.SelectionChanged += HandleActiveAssignmentSelectionChanged;

            dgvSuresiDolanOdevler.SelectionChanged +=
                HandleExpiredAssignmentSelectionChanged;

            txtPdfYolu.TextChanged +=
                (sender, e) => UpdateSubmitButtonState();

            txtTeslimAciklamasi.TextChanged +=
                (sender, e) => UpdateSubmitButtonState();

            Shown += (sender, e) =>
            {
                dgvAktifOdevler.ClearSelection();
                dgvSuresiDolanOdevler.ClearSelection();
                UpdateSubmitButtonState();
            };

            btnOdevYukle.Click += HandleSubmitAssignmentClick;
        }



        // Gives a table the shared look: colours, row height and fonts.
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

            tablo.CellFormatting += FormatSubmissionStatusCell;
        }

        // Shows the status in green when submitted and in red when not submitted.
        private void FormatSubmissionStatusCell(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var tablo = (DataGridView)sender;

            string sutun = tablo.Columns[e.ColumnIndex].Name;

            // Tablodaki veri Türkçe kalır, sadece ekranda görünen yazı çevrilir.
            if (sutun == "Puan" && Convert.ToString(e.Value) == "Puanlanmadı")
                e.Value = Localization.SelectText("Puanlanmadı", "Not Graded");

            if (sutun != "Durum")
                return;

            bool teslimEdildi = Convert.ToString(e.Value) == "Teslim Edildi";
            Color renk = teslimEdildi ? Color.Green : Color.Firebrick;

            e.Value = teslimEdildi
                ? Localization.SelectText("Teslim Edildi", "Submitted")
                : Localization.SelectText("Teslim Edilmedi", "Not Submitted");

            e.CellStyle.ForeColor = renk;
            e.CellStyle.SelectionForeColor = renk;
        }

        // Switches between Turkish and English.
        private void HandleLanguageButtonClick(object sender, EventArgs e)
        {
            Localization.ToggleLanguage();
            ApplyLanguage();
            RefreshAssignmentList(); // sütun adları ve kalan süre yenilensin
        }

        // Writes all texts on the student screen again in the selected language.
        private void ApplyLanguage()
        {
            Text = Localization.SelectText("Ödev Takip - Öğrenci", "Homework Tracker - Student");
            lblHosgeldin.Text = Localization.SelectText("Hoş geldin, ", "Welcome, ") + adSoyad;
            lblAktif.Text = Localization.SelectText("Aktif Ödevler", "Active Assignments");
            lblSuresiDolan.Text = Localization.SelectText("Süresi Dolan Ödevler", "Expired Assignments");
            lblTeslim.Text = Localization.SelectText("Ödev Teslimi", "Submit Assignment");
            txtPdfYolu.Hint = Localization.SelectText("PDF Dosyası", "PDF File");
            txtTeslimAciklamasi.Hint = Localization.SelectText("Teslim Açıklaması", "Submission Note");
            btnDosyaSec.Text = Localization.SelectText("PDF Seç", "Choose PDF");
            btnOdevYukle.Text = Localization.SelectText("Ödevi Teslim Et", "Submit");
            btnTeslimAc.Text = Localization.SelectText("Teslimimi Aç", "Open My File");
            btnCikis.Text = Localization.SelectText("Çıkış Yap", "Log Out");
            ofdPdf.Title = Localization.SelectText("Ödev PDF'ini Seç", "Choose Assignment PDF");
            ofdPdf.Filter = Localization.SelectText("PDF Dosyaları (*.pdf)|*.pdf", "PDF Files (*.pdf)|*.pdf");
            btnDil.Text = Localization.ButonYazisi;
            Invalidate(true);
        }

        // Writes the column titles of an assignment table in the selected language.
        private void LocalizeAssignmentColumns(DataGridView tablo)
        {
            Localization.SetColumnHeader(tablo, "Ödev", "Assignment");

            Localization.SetColumnHeader(tablo, "Açıklama", "Description");

            Localization.SetColumnHeader(tablo, "Başlangıç", "Start");

            Localization.SetColumnHeader(tablo, "Son Teslim", "Due Date");

            Localization.SetColumnHeader(tablo, "Durum", "Status");

            Localization.SetColumnHeader(tablo, "Puan", "Grade");

            if (tablo.Columns.Contains("ClassName"))
            {
                tablo.Columns["ClassName"].HeaderText =
                    Localization.SelectText("Sınıf", "Class");
            }
        }

        // Closes the student screen and goes back to the login screen.
        private void HandleLogOutClick(object sender, EventArgs e)
        {
            Close();
        }

        // Lets the student choose a PDF and checks its size and type.
        private void HandleChoosePdfClick(object sender, EventArgs e)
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
                        Localization.SelectText("PDF dosyası en fazla 10 MB olabilir.", "The PDF file can be at most 10 MB."),
                        Localization.SelectText("Dosya Çok Büyük", "File Too Large"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (!IsValidPdf(dosyaYolu))
                {
                    txtPdfYolu.Clear();

                    MessageBox.Show(
                        Localization.SelectText("Lütfen geçerli bir PDF dosyası seçin.", "Please select a valid PDF file."),
                        Localization.SelectText("Geçersiz Dosya", "Invalid File"),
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
                    Localization.SelectText("Dosya okunamadı: ", "File could not be read: ") + ex.Message,
                    Localization.SelectText("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Returns true when the file really starts like a PDF file (%PDF-).
        private bool IsValidPdf(string dosyaYolu)
        {
            if (Path.GetExtension(dosyaYolu).ToLowerInvariant() != ".pdf")
                return false;

            using (BinaryReader reader = new BinaryReader(File.OpenRead(dosyaYolu)))
            {
                byte[] header = reader.ReadBytes(5);

                return Encoding.ASCII.GetString(header) == "%PDF-";
            }
        }


        // Returns the student's active or expired assignments with status and grade.
        private DataTable GetAssignments(bool aktif, string simdi)
        {
            using (var baglanti = Database.OpenConnection())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = @"

            SELECT
                o.Id AS AssignmentId,
                c.Name AS ClassName,
                o.Baslik AS [Ödev],
                o.Aciklama AS [Açıklama],
                o.BaslangicTarihi AS [Başlangıç],
                o.BitisTarihi AS [Son Teslim],

                CASE
                    WHEN t.Id IS NULL
                        THEN 'Teslim Edilmedi'
                    ELSE 'Teslim Edildi'
                END AS Durum,

                CASE
                    WHEN t.Puan IS NULL
                        THEN 'Puanlanmadı'
                    ELSE CAST(t.Puan AS TEXT)
                END AS Puan

            FROM OdevTanimlari o

            INNER JOIN Classes c
                ON c.Id = o.ClassId
                AND c.TeacherId = o.OgretmenId

            INNER JOIN ClassStudents m
                ON m.ClassId = c.Id
                AND m.StudentId = @ogrenciId

            LEFT JOIN Odevler t
                ON t.OdevTanimId = o.Id
                AND t.OgrenciId = @ogrenciId

            WHERE (
                m.JoinedAt <= o.BitisTarihi
                OR t.Id IS NOT NULL
            )

        " + (aktif
                    ? @"AND o.BaslangicTarihi <= @simdi
                AND o.BitisTarihi >= @simdi"

                    : @"AND o.BitisTarihi < @simdi")

                + " ORDER BY o.BitisTarihi;";

                komut.Parameters.AddWithValue(
                    "@ogrenciId", ogrenciId);

                komut.Parameters.AddWithValue(
                    "@simdi", simdi);

                using (var okuyucu = komut.ExecuteReader())
                {
                    DataTable tablo = new DataTable();

                    tablo.Load(okuyucu);

                    return tablo;
                }
            }
        }


        // Loads both assignment lists again and adds the time-left column.
        private void RefreshAssignmentList()
        {
            try
            {
                string simdi = DateTime.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss",
                    CultureInfo.InvariantCulture);

                DataTable aktifOdevler = GetAssignments(true, simdi);
                DataTable suresiDolanOdevler = GetAssignments(false, simdi);

                aktifOdevler.Columns.Add("KalanSure");

                foreach (DataRow satir in aktifOdevler.Rows)
                {
                    DateTime bitis = DateTime.ParseExact(
                    satir["Son Teslim"].ToString(),
                    "yyyy-MM-dd HH:mm:ss",
                    CultureInfo.InvariantCulture);

                    satir["KalanSure"] = FormatTimeRemaining(bitis);

                }


                dgvAktifOdevler.AutoGenerateColumns = true;
                dgvSuresiDolanOdevler.AutoGenerateColumns = true;

                dgvAktifOdevler.DataSource = aktifOdevler;
                dgvSuresiDolanOdevler.DataSource = suresiDolanOdevler;

                dgvAktifOdevler.Columns["AssignmentId"].Visible = false;
                dgvSuresiDolanOdevler.Columns["AssignmentId"].Visible = false;

                LocalizeAssignmentColumns(dgvAktifOdevler);
                LocalizeAssignmentColumns(dgvSuresiDolanOdevler);
                dgvAktifOdevler.Columns["KalanSure"].HeaderText =
                    Localization.SelectText("Kalan Süre", "Time Left");

                dgvAktifOdevler.ClearSelection();
                dgvSuresiDolanOdevler.ClearSelection();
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


        // Turns the submit button on only when an assignment, a PDF and a note are ready.
        private void UpdateSubmitButtonState()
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

        // Clears the other list when the student picks an active assignment.
        private void HandleActiveAssignmentSelectionChanged(object sender, EventArgs e)
        {
            if (dgvAktifOdevler.SelectedRows.Count > 0)
            {
                dgvSuresiDolanOdevler.ClearSelection();
            }

            UpdateSubmitButtonState();
        }

        // Clears the other list when the student picks an expired assignment.
        private void HandleExpiredAssignmentSelectionChanged(object sender, EventArgs e)
        {
            if (dgvSuresiDolanOdevler.SelectedRows.Count > 0)
            {
                dgvAktifOdevler.ClearSelection();
            }

            UpdateSubmitButtonState();
        }

        // Saves the submission in the database. Returns false if it is too late or already submitted.
        private bool SubmitAssignment(long odevId, string dosyaAdi,
    byte[] dosya, string aciklama)
        {
            using (var baglanti = Database.OpenConnection())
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

AND EXISTS (
    SELECT 1

    FROM ClassStudents m

    INNER JOIN Classes c
        ON c.Id = m.ClassId

    WHERE m.ClassId = o.ClassId

    AND m.StudentId = @ogrenciId

    AND c.TeacherId = o.OgretmenId

    AND m.JoinedAt <= datetime('now', 'localtime')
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

        // Reads the chosen PDF and submits it for the selected assignment.
        private void HandleSubmitAssignmentClick(object sender, EventArgs e)
        {
            UpdateSubmitButtonState();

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
                        Localization.SelectText("PDF dosyası en fazla 10 MB olabilir.", "The PDF file can be at most 10 MB."),
                        Localization.SelectText("Dosya Çok Büyük", "File Too Large"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (!IsValidPdf(dosyaYolu))
                {
                    txtPdfYolu.Clear();

                    MessageBox.Show(
                        Localization.SelectText("Lütfen geçerli bir PDF dosyası seçin.", "Please select a valid PDF file."),
                        Localization.SelectText("Geçersiz Dosya", "Invalid File"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                byte[] dosya = File.ReadAllBytes(dosyaYolu);

                if (!SubmitAssignment(odevId, dosyaAdi, dosya, aciklama))
                {
                    MessageBox.Show(
                        Localization.SelectText("Ödev teslim edilemedi. Süresi dolmuş ya da daha önce teslim edilmiş olabilir.", "The assignment could not be submitted. It may be expired or already submitted."),
                        Localization.SelectText("Teslim Edilemedi", "Submission Failed"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    RefreshAssignmentList();
                    return;
                }

                txtPdfYolu.Clear();
                txtTeslimAciklamasi.Clear();

                RefreshAssignmentList();
                UpdateSubmitButtonState();

                MessageBox.Show(
                    Localization.SelectText("Ödev başarıyla teslim edildi.", "Assignment submitted successfully."),
                    Localization.SelectText("Başarılı", "Success"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Localization.SelectText("Teslim işlemi tamamlanamadı: ", "Submission could not be completed: ") + ex.Message,
                    Localization.SelectText("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Opens the PDF the student submitted for the selected assignment.
        private void HandleOpenSubmissionClick(object sender, EventArgs e)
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
                MessageBox.Show(Localization.SelectText("Lütfen bir ödev seçin.", "Please select an assignment."), Localization.SelectText("Seçim Yapılmadı", "Nothing Selected"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            long odevId = Convert.ToInt64(satir.Cells["AssignmentId"].Value);
            using(var baglanti = Database.OpenConnection())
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
                       MessageBox.Show(Localization.SelectText("Ödev dosyasını teslim etmediniz.", "You have not submitted this assignment."), Localization.SelectText("Dosya Bulunamadı", "File Not Found"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    string dosyaAdi = okuyucu.GetString(0);
                    byte[] dosya = (byte[])okuyucu["Dosya"];

                    PdfHelper.OpenPdf(dosyaAdi, dosya);
                }
            }
        }

        // Returns how much time is left until the deadline, in days, hours or minutes.
        private string FormatTimeRemaining(DateTime bitis)
        {
            TimeSpan kalan = bitis - DateTime.Now;

            if (kalan.TotalDays >= 1)
                return kalan.Days + Localization.SelectText(" gün kaldı", " day(s) left");

            else if (kalan.TotalHours >= 1)
                return (int)kalan.TotalHours + Localization.SelectText(" saat kaldı", " hour(s) left");
            return (int)kalan.TotalMinutes + Localization.SelectText(" dakika kaldı", " minute(s) left");



        }
    }
}
