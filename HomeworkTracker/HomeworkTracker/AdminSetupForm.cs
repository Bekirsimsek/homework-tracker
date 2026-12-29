using System;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace HomeworkTracker
{
    public partial class AdminSetupForm : MaterialForm
    {
        // Empty constructor used by the Windows Forms designer.
        public AdminSetupForm()
        {
            InitializeComponent();
            ApplyLanguage();
        }

        // Opens the first administrator setup window.
        internal AdminSetupForm(bool runtime) : this()
        {
            if (!runtime) return;
            var theme = MaterialSkinManager.Instance;
            theme.AddFormToManage(this);
            FormClosed += (sender, e) => theme.RemoveFormToManage(this);
        }

        // Writes the texts of the setup window in the selected language.
        private void ApplyLanguage()
        {
            Text = Localization.SelectText("Yönetici Kurulumu", "Administrator Setup");
            lblExplanation.Text = Localization.SelectText("Bu bilgisayardaki ilk yönetici hesabını oluşturun.",
                "Create the first administrator account on this computer.");
            txtFullName.Hint = Localization.SelectText("Ad Soyad", "Full Name");
            txtUsername.Hint = Localization.SelectText("Kullanıcı Adı", "Username");
            txtPassword.Hint = Localization.SelectText("Şifre (en az 12 karakter)", "Password (min. 12 characters)");
            txtConfirm.Hint = Localization.SelectText("Şifreyi doğrulayın", "Confirm password");
            btnCreate.Text = Localization.SelectText("Yönetici oluştur", "Create administrator");
            btnCancel.Text = Localization.SelectText("İptal", "Cancel");
        }

        // Checks the boxes and creates the first administrator account.
        private void HandleCreateClick(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirm.Text)
            {
                AccountUi.ShowError(this, new AccountException("Şifreler eşleşmiyor.", "Passwords do not match."));
                return;
            }
            try
            {
                AccountService.CreateFirstAdmin(txtFullName.Text, txtUsername.Text, txtPassword.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { AccountUi.ShowError(this, ex); }
        }
    }
}
