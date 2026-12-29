using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace HomeworkTracker
{
    public partial class LoginForm : MaterialForm
    {
        private int yanlisDeneme = 0;
        // Prepares the login screen, the theme and the language.
        public LoginForm()
        {
            InitializeComponent();

            // Uygulamanın teması ve renkleri buradan değişir.
            var tema = MaterialSkinManager.Instance;
            tema.AddFormToManage(this);
            tema.Theme = MaterialSkinManager.Themes.LIGHT;
            tema.ColorScheme = new ColorScheme(
                Primary.Blue700, Primary.Blue900, Primary.Blue200,
                Accent.LightBlue400, TextShade.WHITE);

            ApplyLanguage();
            Load += (sender, e) => RefreshSetupButton();
        }

        // Switches between Turkish and English.
        private void HandleLanguageButtonClick(object sender, EventArgs e)
        {
            Localization.ToggleLanguage();
            ApplyLanguage();
        }

        // Writes all texts on the login screen again in the selected language.
        private void ApplyLanguage()
        {
            Text = Localization.SelectText("Ödev Takip", "Homework Tracker");
            lblBaslik.Text = Localization.SelectText("Hoş geldiniz", "Welcome");
            lblAltBaslik.Text = Localization.SelectText("Devam etmek için giriş yapın", "Sign in to continue");
            txtKullaniciAdi.Hint = Localization.SelectText("Kullanıcı Adı", "Username");
            txtSifre.Hint = Localization.SelectText("Şifre", "Password");
            chkSifreGoster.Text = Localization.SelectText("Şifreyi göster", "Show password");
            btnGiris.Text = Localization.SelectText("Giriş Yap", "Sign In");
            btnDil.Text = Localization.ButonYazisi;
            btnAdminSetup.Text = Localization.SelectText("İlk yönetici kurulumu", "First administrator setup");
            Invalidate(true);
        }

        // Shows or hides the password when the check box changes.
        private void HandleShowPasswordCheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        // Checks the login and opens the screen of the user's role. Closes the program after 3 wrong tries.
        private void HandleSignInClick(object sender, EventArgs e)
        {

            
            string name = txtKullaniciAdi.Text.Trim();
            string password = txtSifre.Text;

            if (password.Length == 0 || name.Length == 0)
            {
                MessageBox.Show(Localization.SelectText("Şifre veya isim kısmı boş olamaz", "Username and password cannot be empty."), Localization.SelectText("Uyarı!", "Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserAccount account;
            try
            {
                account = AccountService.Authenticate(name, password);
            }
            catch (Exception ex)
            {
                AccountUi.ShowError(this, ex);
                return;
            }

            if (account == null)
            {
                yanlisDeneme++;
                MessageBox.Show(Localization.SelectText("Kullanıcı adı veya şifre yanlış ya da hesap pasif.",
                    "Invalid username or password, or inactive account."),
                    Localization.SelectText("Uyarı!", "Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);

                if (yanlisDeneme == 3)
                {
                    MessageBox.Show(Localization.SelectText("3 kez yanlış giriş yaptınız. Program kapanıyor.",
                        "You entered wrong details 3 times. The program is closing."),
                        Localization.SelectText("Uyarı!", "Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show(Localization.SelectText("Kalan deneme hakkınız: ", "Attempts left: ") + (3 - yanlisDeneme),
                        Localization.SelectText("Uyarı!", "Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            Form target;
            switch (account.Role)
            {
                case AccountService.AdminRole:
                    target = new AdminForm(account.Id, account.FullName);
                    break;
                case AccountService.TeacherRole:
                    target = new TeacherForm(account.Id, account.FullName);
                    break;
                case AccountService.StudentRole:
                    target = new StudentForm(account.Id, account.FullName);
                    break;
                default:
                    return;
            }

            txtSifre.Clear();
            yanlisDeneme = 0;
            Hide();
            try
            {
                using (target) target.ShowDialog();
            }
            finally
            {
                ApplyLanguage();
                RefreshSetupButton();
                Show();
            }
        }

        // Shows the first admin setup button only when there is no admin yet.
        private void RefreshSetupButton()
        {
            try
            {
                bool needsSetup = AccountService.NeedsAdminSetup();
                btnAdminSetup.Visible = needsSetup;
                ClientSize = new Size(420, needsSetup ? 548 : 500);
            }
            catch (Exception ex)
            {
                btnAdminSetup.Visible = false;
                AccountUi.ShowError(this, ex);
            }
        }

        // Opens the window that creates the first administrator.
        private void HandleAdminSetupClick(object sender, EventArgs e)
        {
            try
            {
                if (!AccountService.NeedsAdminSetup())
                {
                    RefreshSetupButton();
                    return;
                }

                using (var form = new AdminSetupForm(true))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        MessageBox.Show(this, Localization.SelectText("Yönetici hesabı oluşturuldu. Giriş yapabilirsiniz.",
                            "Administrator account created. You can now sign in."),
                            Localization.SelectText("Başarılı", "Success"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                RefreshSetupButton();
            }
            catch (Exception ex) { AccountUi.ShowError(this, ex); }
        }
    }
}
