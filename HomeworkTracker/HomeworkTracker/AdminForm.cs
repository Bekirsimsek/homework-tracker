using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace HomeworkTracker
{
    public partial class AdminForm : MaterialForm
    {
        private readonly int adminId;
        private readonly string adminName;
        private List<UserAccount> accounts = new List<UserAccount>();
        private UserAccount selectedAccount;
        private bool refreshing;

        // The parameterless constructor is used by the Windows Forms designer.
        public AdminForm()
        {
            InitializeComponent();
            ApplyLanguage();
        }

        internal AdminForm(int adminId, string adminName) : this()
        {
            this.adminId = adminId;
            this.adminName = adminName;
            var theme = MaterialSkinManager.Instance;
            theme.AddFormToManage(this);
            FormClosed += (sender, e) => theme.RemoveFormToManage(this);
            Load += (sender, e) =>
            {
                ApplyLanguage();
                RunAction(RefreshAccounts);
            };
        }

        private void ApplyLanguage()
        {
            refreshing = true;
            try
            {
                Text = T("Ödev Takip - Yönetici", "Homework Tracker - Admin");
                lblWelcome.Text = T("Hoş geldiniz, ", "Welcome, ") + adminName;
                btnLanguage.Text = Localization.ButonYazisi;
                btnLogout.Text = T("Çıkış yap", "Log out");
                lblAccounts.Text = T("Kullanıcı Hesapları", "User Accounts");
                lblFilter.Text = T("Rol", "Role");
                txtSearch.Hint = T("Öğrenci no, ad veya kullanıcı adı", "Student no, name or username");
                int filter = Math.Max(0, cmbFilter.SelectedIndex);
                int role = Math.Max(0, cmbRole.SelectedIndex);
                cmbFilter.Items.Clear();
                cmbFilter.Items.AddRange(new object[] { T("Tümü", "All"), T("Öğretmen", "Teacher"), T("Öğrenci", "Student") });
                cmbFilter.SelectedIndex = filter;
                cmbRole.Items.Clear();
                cmbRole.Items.AddRange(new object[] { T("Öğretmen", "Teacher"), T("Öğrenci", "Student") });
                cmbRole.SelectedIndex = role;
                lblDetails.Text = T("Hesap Bilgileri", "Account Details");
                lblRole.Text = T("Rol", "Role");
                txtFullName.Hint = T("Ad Soyad", "Full Name");
                txtUsername.Hint = T("Kullanıcı Adı", "Username");
                txtStudentNumber.Hint = T("Öğrenci Numarası", "Student Number");
                txtPassword.Hint = T("Yeni şifre (en az 12 karakter)", "New password (min. 12 characters)");
                btnCreate.Text = T("Oluştur", "Create");
                btnUpdate.Text = T("Güncelle", "Update");
                btnReset.Text = T("Şifreyi sıfırla", "Reset password");
                btnClear.Text = T("Temizle", "Clear");
                colStudentNumber.HeaderText = T("Öğrenci No", "Student No.");
                colFullName.HeaderText = T("Ad Soyad", "Full Name");
                colUsername.HeaderText = T("Kullanıcı Adı", "Username");
                colRole.HeaderText = T("Rol", "Role");
                colStatus.HeaderText = T("Durum", "Status");

                foreach (DataGridViewRow row in dgvAccounts.Rows)
                {
                    var account = row.Tag as UserAccount;
                    if (account == null) continue;
                    row.Cells[colRole.Index].Value = RoleText(account.Role);
                    row.Cells[colStatus.Index].Value = StatusText(account.IsActive);
                }
                UpdateSummary();
                UpdateButtons();
            }
            finally
            {
                refreshing = false;
            }
        }

        private void RefreshAccounts()
        {
            accounts = AccountService.GetManagedAccounts(adminId);
            RenderAccounts();
            UpdateSummary();
        }

        private void RenderAccounts()
        {
            refreshing = true;
            try
            {
                dgvAccounts.Rows.Clear();
                string filterRole = cmbFilter.SelectedIndex == 1 ? AccountService.TeacherRole :
                    cmbFilter.SelectedIndex == 2 ? AccountService.StudentRole : null;
                string search = txtSearch.Text.Trim();
                foreach (var account in accounts)
                {
                    if (filterRole != null && account.Role != filterRole) continue;
                    if (search.Length > 0 &&
                        account.FullName.IndexOf(search, StringComparison.CurrentCultureIgnoreCase) < 0 &&
                        account.Username.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0 &&
                        (account.StudentNumber ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0)
                        continue;
                    int index = dgvAccounts.Rows.Add(account.StudentNumber ?? string.Empty, account.FullName, account.Username,
                        RoleText(account.Role), StatusText(account.IsActive));
                    dgvAccounts.Rows[index].Tag = account;
                }
                dgvAccounts.ClearSelection();
                dgvAccounts.CurrentCell = null;
                ClearDetails();
            }
            finally
            {
                refreshing = false;
            }
        }

        private void UpdateSummary()
        {
            int teachers = 0, students = 0, inactive = 0;
            foreach (var account in accounts)
            {
                if (account.Role == AccountService.TeacherRole) teachers++;
                else students++;
                if (!account.IsActive) inactive++;
            }
            lblSummary.Text = T($"Öğretmen: {teachers}    Öğrenci: {students}    Pasif: {inactive}",
                $"Teachers: {teachers}    Students: {students}    Inactive: {inactive}");
        }

        private void HandleFilterChanged(object sender, EventArgs e)
        {
            if (!refreshing) RenderAccounts();
        }

        private void HandleSelectionChanged(object sender, EventArgs e)
        {
            if (refreshing) return;
            if (dgvAccounts.SelectedRows.Count != 1)
            {
                ClearDetails();
                return;
            }
            selectedAccount = dgvAccounts.SelectedRows[0].Tag as UserAccount;
            if (selectedAccount == null) return;
            txtFullName.Text = selectedAccount.FullName;
            txtUsername.Text = selectedAccount.Username;
            cmbRole.SelectedIndex = selectedAccount.Role == AccountService.TeacherRole ? 0 : 1;
            txtStudentNumber.Text = selectedAccount.StudentNumber ?? string.Empty;
            txtPassword.Clear();
            UpdateButtons();
        }

        private void ClearDetails()
        {
            selectedAccount = null;
            txtFullName.Clear();
            txtUsername.Clear();
            txtStudentNumber.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = 0;
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool selected = selectedAccount != null;
            cmbRole.Enabled = !selected;
            bool isStudent = selected
                ? selectedAccount.Role == AccountService.StudentRole
                : cmbRole.SelectedIndex == 1;
            txtStudentNumber.Enabled = isStudent;
            if (!isStudent) txtStudentNumber.Clear();
            btnCreate.Enabled = !selected;
            btnUpdate.Enabled = selected;
            btnReset.Enabled = selected;
            btnStatus.Enabled = selected;
            btnStatus.Text = selected && !selectedAccount.IsActive
                ? T("Etkinleştir", "Activate") : T("Devre dışı bırak", "Deactivate");
        }

        private void HandleRoleChanged(object sender, EventArgs e)
        {
            if (!refreshing) UpdateButtons();
        }

        private void HandleCreateClick(object sender, EventArgs e)
        {
            if (selectedAccount != null) return;
            RunAction(() =>
            {
                AccountService.CreateAccount(adminId, txtFullName.Text, txtUsername.Text, txtPassword.Text,
                    cmbRole.SelectedIndex == 0 ? AccountService.TeacherRole : AccountService.StudentRole,
                    txtStudentNumber.Text);
                cmbFilter.SelectedIndex = 0;
                txtSearch.Clear();
                RefreshAccounts();
                ShowSuccess(T("Hesap oluşturuldu.", "Account created."));
            });
        }

        private void HandleUpdateClick(object sender, EventArgs e)
        {
            if (selectedAccount == null) return;
            RunAction(() =>
            {
                AccountService.UpdateAccount(adminId, selectedAccount.Id, txtFullName.Text, txtUsername.Text,
                    txtStudentNumber.Text);
                RefreshAccounts();
                ShowSuccess(T("Hesap güncellendi.", "Account updated."));
            });
        }

        private void HandleResetClick(object sender, EventArgs e)
        {
            if (selectedAccount == null || !Confirm(T("Seçili hesabın şifresi sıfırlansın mı?", "Reset the selected account's password?"))) return;
            RunAction(() =>
            {
                AccountService.ResetPassword(adminId, selectedAccount.Id, txtPassword.Text);
                txtPassword.Clear();
                ShowSuccess(T("Şifre sıfırlandı.", "Password reset."));
            });
        }

        private void HandleStatusClick(object sender, EventArgs e)
        {
            if (selectedAccount == null) return;
            bool activate = !selectedAccount.IsActive;
            if (!Confirm(activate
                ? T("Hesap tekrar etkinleştirilsin mi?", "Reactivate this account?")
                : T("Bu hesabın girişini engellemek istiyor musunuz? Mevcut verileri korunacaktır.",
                    "Block sign-in for this account? Existing data will be preserved."))) return;
            RunAction(() =>
            {
                AccountService.SetActive(adminId, selectedAccount.Id, activate);
                RefreshAccounts();
                ShowSuccess(activate ? T("Hesap etkinleştirildi.", "Account activated.") :
                    T("Hesap devre dışı bırakıldı.", "Account deactivated."));
            });
        }

        private void HandleClearClick(object sender, EventArgs e)
        {
            dgvAccounts.ClearSelection();
            dgvAccounts.CurrentCell = null;
            ClearDetails();
            txtFullName.Focus();
        }

        private void HandleLanguageClick(object sender, EventArgs e)
        {
            Localization.ToggleLanguage();
            ApplyLanguage();
        }

        private void HandleLogoutClick(object sender, EventArgs e) => Close();

        private static string T(string turkish, string english) => Localization.SelectText(turkish, english);
        private static string RoleText(string role) => role == AccountService.TeacherRole ? T("Öğretmen", "Teacher") : T("Öğrenci", "Student");
        private static string StatusText(bool active) => active ? T("Aktif", "Active") : T("Pasif", "Inactive");

        private bool Confirm(string message) => MessageBox.Show(this, message, T("Onay", "Confirm"),
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        private void ShowSuccess(string message) => MessageBox.Show(this, message, T("Başarılı", "Success"),
            MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void RunAction(Action action)
        {
            try { action(); }
            catch (Exception ex) { AccountUi.ShowError(this, ex); }
        }
    }
}
