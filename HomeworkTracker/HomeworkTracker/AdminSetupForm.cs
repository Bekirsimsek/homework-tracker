using System;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace HomeworkTracker
{
    public partial class AdminSetupForm : MaterialForm
    {
        public AdminSetupForm()
        {
            InitializeComponent();
            ApplyLanguage();
        }

        internal AdminSetupForm(bool runtime) : this()
        {
            if (!runtime) return;
            var theme = MaterialSkinManager.Instance;
            theme.AddFormToManage(this);
            FormClosed += (sender, e) => theme.RemoveFormToManage(this);
        }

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
