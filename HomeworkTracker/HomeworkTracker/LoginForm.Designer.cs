namespace HomeworkTracker
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAdminSetup = new MaterialSkin.Controls.MaterialButton();
            this.btnDil = new MaterialSkin.Controls.MaterialButton();
            this.kartGiris = new MaterialSkin.Controls.MaterialCard();
            this.lblBaslik = new MaterialSkin.Controls.MaterialLabel();
            this.lblAltBaslik = new MaterialSkin.Controls.MaterialLabel();
            this.txtKullaniciAdi = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtSifre = new MaterialSkin.Controls.MaterialTextBox2();
            this.chkSifreGoster = new MaterialSkin.Controls.MaterialCheckbox();
            this.btnGiris = new MaterialSkin.Controls.MaterialButton();
            this.kartGiris.SuspendLayout();
            this.SuspendLayout();
            // 
            // kartGiris
            // 
            this.kartGiris.BackColor = System.Drawing.Color.White;
            this.kartGiris.Controls.Add(this.btnDil);
            this.kartGiris.Controls.Add(this.lblBaslik);
            this.kartGiris.Controls.Add(this.lblAltBaslik);
            this.kartGiris.Controls.Add(this.txtKullaniciAdi);
            this.kartGiris.Controls.Add(this.txtSifre);
            this.kartGiris.Controls.Add(this.chkSifreGoster);
            this.kartGiris.Controls.Add(this.btnGiris);
            this.kartGiris.Depth = 0;
            this.kartGiris.Location = new System.Drawing.Point(30, 94);
            this.kartGiris.MouseState = MaterialSkin.MouseState.HOVER;
            this.kartGiris.Name = "kartGiris";
            this.kartGiris.Size = new System.Drawing.Size(360, 376);
            this.kartGiris.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Depth = 0;
            this.lblBaslik.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBaslik.FontType = MaterialSkin.MaterialSkinManager.fontType.H5;
            this.lblBaslik.Location = new System.Drawing.Point(24, 26);
            this.lblBaslik.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(244, 32);
            this.lblBaslik.TabIndex = 4;
            this.lblBaslik.Text = "Hoş geldiniz";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.Depth = 0;
            this.lblAltBaslik.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAltBaslik.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            this.lblAltBaslik.Location = new System.Drawing.Point(24, 64);
            this.lblAltBaslik.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(312, 22);
            this.lblAltBaslik.TabIndex = 5;
            this.lblAltBaslik.Text = "Devam etmek için giriş yapın";
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.AnimateReadOnly = false;
            this.txtKullaniciAdi.Depth = 0;
            this.txtKullaniciAdi.HideSelection = true;
            this.txtKullaniciAdi.Hint = "Kullanıcı Adı";
            this.txtKullaniciAdi.Location = new System.Drawing.Point(24, 108);
            this.txtKullaniciAdi.MaxLength = 100;
            this.txtKullaniciAdi.MouseState = MaterialSkin.MouseState.OUT;
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(312, 48);
            this.txtKullaniciAdi.TabIndex = 0;
            this.txtKullaniciAdi.UseSystemPasswordChar = false;
            // 
            // txtSifre
            // 
            this.txtSifre.AnimateReadOnly = false;
            this.txtSifre.Depth = 0;
            this.txtSifre.HideSelection = true;
            this.txtSifre.Hint = "Şifre";
            this.txtSifre.Location = new System.Drawing.Point(24, 174);
            this.txtSifre.MaxLength = 100;
            this.txtSifre.MouseState = MaterialSkin.MouseState.OUT;
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(312, 48);
            this.txtSifre.TabIndex = 1;
            this.txtSifre.UseSystemPasswordChar = true;
            // 
            // chkSifreGoster
            // 
            this.chkSifreGoster.Depth = 0;
            this.chkSifreGoster.Location = new System.Drawing.Point(16, 232);
            this.chkSifreGoster.Margin = new System.Windows.Forms.Padding(0);
            this.chkSifreGoster.MouseLocation = new System.Drawing.Point(-1, -1);
            this.chkSifreGoster.MouseState = MaterialSkin.MouseState.HOVER;
            this.chkSifreGoster.Name = "chkSifreGoster";
            this.chkSifreGoster.ReadOnly = false;
            this.chkSifreGoster.Ripple = true;
            this.chkSifreGoster.Size = new System.Drawing.Size(180, 37);
            this.chkSifreGoster.TabIndex = 2;
            this.chkSifreGoster.Text = "Şifreyi göster";
            this.chkSifreGoster.UseVisualStyleBackColor = true;
            this.chkSifreGoster.CheckedChanged += new System.EventHandler(this.HandleShowPasswordCheckedChanged);
            // 
            // btnGiris
            // 
            this.btnGiris.AutoSize = false;
            this.btnGiris.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnGiris.Depth = 0;
            this.btnGiris.HighEmphasis = true;
            this.btnGiris.Icon = null;
            this.btnGiris.Location = new System.Drawing.Point(24, 294);
            this.btnGiris.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnGiris.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnGiris.Size = new System.Drawing.Size(312, 46);
            this.btnGiris.TabIndex = 3;
            this.btnGiris.Text = "Giriş Yap";
            this.btnGiris.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnGiris.UseAccentColor = false;
            this.btnGiris.UseVisualStyleBackColor = true;
            this.btnGiris.Click += new System.EventHandler(this.HandleSignInClick);
            // 
            // btnDil
            // 
            this.btnDil.AutoSize = false;
            this.btnDil.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDil.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDil.Depth = 0;
            this.btnDil.HighEmphasis = true;
            this.btnDil.Icon = null;
            this.btnDil.Location = new System.Drawing.Point(276, 22);
            this.btnDil.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnDil.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDil.Name = "btnDil";
            this.btnDil.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnDil.Size = new System.Drawing.Size(60, 36);
            this.btnDil.TabIndex = 6;
            this.btnDil.Text = "EN";
            this.btnDil.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnDil.UseAccentColor = false;
            this.btnDil.UseVisualStyleBackColor = true;
            this.btnDil.Click += new System.EventHandler(this.HandleLanguageButtonClick);
            // 
            // btnAdminSetup
            //
            this.btnAdminSetup.AutoSize = false;
            this.btnAdminSetup.Location = new System.Drawing.Point(54, 480);
            this.btnAdminSetup.Name = "btnAdminSetup";
            this.btnAdminSetup.Size = new System.Drawing.Size(312, 42);
            this.btnAdminSetup.TabIndex = 1;
            this.btnAdminSetup.Text = "First administrator setup";
            this.btnAdminSetup.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnAdminSetup.Visible = false;
            this.btnAdminSetup.Click += new System.EventHandler(this.HandleAdminSetupClick);
            //
            // LoginForm
            // 
            this.AcceptButton = this.btnGiris;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(420, 500);
            this.Controls.Add(this.btnAdminSetup);
            this.Controls.Add(this.kartGiris);
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ödev Takip";
            this.kartGiris.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MaterialSkin.Controls.MaterialButton btnAdminSetup;
        private MaterialSkin.Controls.MaterialCard kartGiris;
        private MaterialSkin.Controls.MaterialLabel lblBaslik;
        private MaterialSkin.Controls.MaterialLabel lblAltBaslik;
        private MaterialSkin.Controls.MaterialTextBox2 txtKullaniciAdi;
        private MaterialSkin.Controls.MaterialTextBox2 txtSifre;
        private MaterialSkin.Controls.MaterialCheckbox chkSifreGoster;
        private MaterialSkin.Controls.MaterialButton btnGiris;
        private MaterialSkin.Controls.MaterialButton btnDil;
    }
}
