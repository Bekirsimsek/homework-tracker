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
        private int visibleStudentCount;

        // Keep the parameterless constructor for the Windows Forms designer.
        public StudentManagementForm()
        {
            InitializeComponent();
            ApplyLanguage();
        }

        // Opens the list of students in the teacher's classes.
        internal StudentManagementForm(int teacherId) : this()
        {
            this.teacherId = teacherId;
            var theme = MaterialSkinManager.Instance;
            theme.AddFormToManage(this);
            FormClosed += (sender, e) => theme.RemoveFormToManage(this);
            Load += (sender, e) => RefreshStudentList();
        }

        // Switches between Turkish and English.
        private void HandleLanguageButtonClick(object sender, EventArgs e)
        {
            Localization.ToggleLanguage();
            ApplyLanguage();
        }

        // Writes all texts on this screen again in the selected language.
        private void ApplyLanguage()
        {
            Text = Localization.SelectText("Öğrencilerim", "My Students");
            lblTitle.Text = Localization.SelectText("Sınıflarıma Kayıtlı Öğrenciler", "Students Enrolled in My Classes");
            btnLanguage.Text = Localization.ButonYazisi;
            txtSearch.Hint = Localization.SelectText("Öğrenci no, ad veya kullanıcı adı", "Student no, name or username");
            colStudentNumber.HeaderText = Localization.SelectText("Öğrenci No", "Student No.");
            colFullName.HeaderText = Localization.SelectText("Ad Soyad", "Full Name");
            colUsername.HeaderText = Localization.SelectText("Kullanıcı Adı", "Username");
            colClassCount.HeaderText = Localization.SelectText("Sınıf Sayısı", "Classes");
            colStatus.HeaderText = Localization.SelectText("Durum", "Status");

            UpdateSummary();
            dgvStudents.Invalidate();
            Invalidate(true);
        }

        // Loads the teacher's students from the database again.
        private void RefreshStudentList()
        {
            try
            {
                students = ClassService.GetTeacherStudents(teacherId);
                RenderStudentList();
                ApplyLanguage();
            }
            catch (Exception ex)
            {
                students = null;
                visibleStudentCount = 0;
                dgvStudents.DataSource = null;
                UpdateSummary();
                AccountUi.ShowError(this, ex);
                Close();
            }
        }

        private void HandleSearchChanged(object sender, EventArgs e)
        {
            RenderStudentList();
        }

        private void RenderStudentList()
        {
            if (students == null) return;
            DataTable filtered = ClassService.FilterStudentRows(students, txtSearch.Text);
            dgvStudents.DataSource = filtered;
            dgvStudents.ClearSelection();
            visibleStudentCount = filtered.Rows.Count;
            UpdateSummary();
        }

        // Shows total students and the number of matching search results.
        private void UpdateSummary()
        {
            int count = students == null ? 0 : students.Rows.Count;
            lblSummary.Text = visibleStudentCount == count
                ? Localization.SelectText($"Toplam öğrenci: {count}", $"Total students: {count}")
                : Localization.SelectText($"Gösterilen: {visibleStudentCount} / {count}", $"Showing: {visibleStudentCount} / {count}");
        }

        // Shows "Active" or "Inactive" instead of 1 or 0 in the status column.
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
