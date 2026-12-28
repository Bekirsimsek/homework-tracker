using System;
using System.Data;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace HomeworkTracker
{
    public partial class StudentManagementForm : MaterialForm
    {
        private readonly int teacherId;
        private DataTable students;

        // Keep the parameterless constructor for the Windows Forms designer.
        public StudentManagementForm()
        {
            InitializeComponent();
            ApplyLanguage();
        }

        internal StudentManagementForm(int teacherId) : this()
        {
            this.teacherId = teacherId;
            var theme = MaterialSkinManager.Instance;
            theme.AddFormToManage(this);
            FormClosed += (sender, e) => theme.RemoveFormToManage(this);
            Load += (sender, e) => RefreshStudentList();
        }

        private void HandleLanguageButtonClick(object sender, EventArgs e)
        {
            Localization.ToggleLanguage();
            ApplyLanguage();
        }

        private void ApplyLanguage()
        {
            Text = Localization.SelectText("Öğrencilerim", "My Students");
            lblTitle.Text = Localization.SelectText("Sınıflarıma Kayıtlı Öğrenciler", "Students Enrolled in My Classes");
            btnLanguage.Text = Localization.ButonYazisi;
            colFullName.HeaderText = Localization.SelectText("Ad Soyad", "Full Name");
            colUsername.HeaderText = Localization.SelectText("Kullanıcı Adı", "Username");
            colClassCount.HeaderText = Localization.SelectText("Sınıf Sayısı", "Classes");
            colStatus.HeaderText = Localization.SelectText("Durum", "Status");

            UpdateSummary();
            dgvStudents.Invalidate();
            Invalidate(true);
        }

        private void RefreshStudentList()
        {
            try
            {
                students = ClassService.GetTeacherStudents(teacherId);
                dgvStudents.DataSource = students;
                dgvStudents.ClearSelection();
                ApplyLanguage();
            }
            catch (Exception ex)
            {
                students = null;
                dgvStudents.DataSource = null;
                UpdateSummary();
                AccountUi.ShowError(this, ex);
                Close();
            }
        }

        private void UpdateSummary()
        {
            int count = students == null ? 0 : students.Rows.Count;
            lblSummary.Text = count == 0
                ? Localization.SelectText("Sınıflarınıza kayıtlı öğrenci yok.", "No students enrolled in your classes.")
                : Localization.SelectText($"Toplam öğrenci: {count}", $"Total students: {count}");
        }

        private void HandleStudentCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != colStatus.Index || e.Value == null || e.Value == DBNull.Value)
                return;

            bool isActive = Convert.ToInt32(e.Value) == 1;
            e.Value = isActive
                ? Localization.SelectText("Aktif", "Active")
                : Localization.SelectText("Pasif", "Inactive");
            e.FormattingApplied = true;
        }
    }
}
