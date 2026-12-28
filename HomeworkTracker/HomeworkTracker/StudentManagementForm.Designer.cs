namespace HomeworkTracker
{
    partial class StudentManagementForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnDil = new MaterialSkin.Controls.MaterialButton();
            this.kartListe = new MaterialSkin.Controls.MaterialCard();
            this.dgvOgrenciler = new System.Windows.Forms.DataGridView();
            this.lblListe = new MaterialSkin.Controls.MaterialLabel();
            this.kartBilgi = new MaterialSkin.Controls.MaterialCard();
            this.lblBilgi = new MaterialSkin.Controls.MaterialLabel();
            this.txtAdSoyad = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtKullaniciAdi = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtSifre = new MaterialSkin.Controls.MaterialTextBox2();
            this.btnOgrenciEkle = new MaterialSkin.Controls.MaterialButton();
            this.btnSifreSifirla = new MaterialSkin.Controls.MaterialButton();
            this.kartListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).BeginInit();
            this.kartBilgi.SuspendLayout();
            this.SuspendLayout();
            // 
            // kartListe
            // 
            this.kartListe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.kartListe.Controls.Add(this.btnDil);
            this.kartListe.Controls.Add(this.dgvOgrenciler);
            this.kartListe.Controls.Add(this.lblListe);
            this.kartListe.Depth = 0;
            this.kartListe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.kartListe.Location = new System.Drawing.Point(16, 80);
            this.kartListe.Margin = new System.Windows.Forms.Padding(8);
            this.kartListe.MouseState = MaterialSkin.MouseState.HOVER;
            this.kartListe.Name = "kartListe";
            this.kartListe.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.kartListe.Size = new System.Drawing.Size(668, 280);
            this.kartListe.TabIndex = 0;
            // 
            // dgvOgrenciler
            // 
            this.dgvOgrenciler.AllowUserToAddRows = false;
            this.dgvOgrenciler.AllowUserToDeleteRows = false;
            this.dgvOgrenciler.AllowUserToResizeRows = false;
            this.dgvOgrenciler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOgrenciler.BackgroundColor = System.Drawing.Color.White;
            this.dgvOgrenciler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOgrenciler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOgrenciler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dgvOgrenciler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvOgrenciler.ColumnHeadersHeight = 36;
            this.dgvOgrenciler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOgrenciler.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvOgrenciler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOgrenciler.EnableHeadersVisualStyles = false;
            this.dgvOgrenciler.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvOgrenciler.Location = new System.Drawing.Point(16, 44);
            this.dgvOgrenciler.MultiSelect = false;
            this.dgvOgrenciler.Name = "dgvOgrenciler";
            this.dgvOgrenciler.ReadOnly = true;
            this.dgvOgrenciler.RowHeadersVisible = false;
            this.dgvOgrenciler.RowHeadersWidth = 51;
            this.dgvOgrenciler.RowTemplate.Height = 34;
            this.dgvOgrenciler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOgrenciler.Size = new System.Drawing.Size(636, 224);
            this.dgvOgrenciler.TabIndex = 1;
            // 
            // lblListe
            // 
            this.lblListe.Depth = 0;
            this.lblListe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListe.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblListe.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblListe.Location = new System.Drawing.Point(16, 12);
            this.lblListe.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblListe.Name = "lblListe";
            this.lblListe.Size = new System.Drawing.Size(636, 32);
            this.lblListe.TabIndex = 0;
            this.lblListe.Text = "Kayıtlı Öğrenciler";
            // 
            // kartBilgi
            // 
            this.kartBilgi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.kartBilgi.Controls.Add(this.lblBilgi);
            this.kartBilgi.Controls.Add(this.txtAdSoyad);
            this.kartBilgi.Controls.Add(this.txtKullaniciAdi);
            this.kartBilgi.Controls.Add(this.txtSifre);
            this.kartBilgi.Controls.Add(this.btnOgrenciEkle);
            this.kartBilgi.Controls.Add(this.btnSifreSifirla);
            this.kartBilgi.Depth = 0;
            this.kartBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.kartBilgi.Location = new System.Drawing.Point(16, 376);
            this.kartBilgi.Margin = new System.Windows.Forms.Padding(8);
            this.kartBilgi.MouseState = MaterialSkin.MouseState.HOVER;
            this.kartBilgi.Name = "kartBilgi";
            this.kartBilgi.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.kartBilgi.Size = new System.Drawing.Size(668, 200);
            this.kartBilgi.TabIndex = 1;
            // 
            // lblBilgi
            // 
            this.lblBilgi.Depth = 0;
            this.lblBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBilgi.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBilgi.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblBilgi.Location = new System.Drawing.Point(16, 12);
            this.lblBilgi.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(636, 32);
            this.lblBilgi.TabIndex = 5;
            this.lblBilgi.Text = "Öğrenci Bilgileri";
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.AnimateReadOnly = false;
            this.txtAdSoyad.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtAdSoyad.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtAdSoyad.Depth = 0;
            this.txtAdSoyad.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtAdSoyad.HideSelection = true;
            this.txtAdSoyad.Hint = "Ad Soyad";
            this.txtAdSoyad.LeadingIcon = null;
            this.txtAdSoyad.Location = new System.Drawing.Point(16, 56);
            this.txtAdSoyad.MaxLength = 100;
            this.txtAdSoyad.MouseState = MaterialSkin.MouseState.OUT;
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.PasswordChar = '\0';
            this.txtAdSoyad.PrefixSuffixText = null;
            this.txtAdSoyad.ReadOnly = false;
            this.txtAdSoyad.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtAdSoyad.SelectedText = "";
            this.txtAdSoyad.SelectionLength = 0;
            this.txtAdSoyad.SelectionStart = 0;
            this.txtAdSoyad.ShortcutsEnabled = true;
            this.txtAdSoyad.Size = new System.Drawing.Size(204, 48);
            this.txtAdSoyad.TabIndex = 0;
            this.txtAdSoyad.TabStop = false;
            this.txtAdSoyad.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtAdSoyad.TrailingIcon = null;
            this.txtAdSoyad.UseSystemPasswordChar = false;
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.AnimateReadOnly = false;
            this.txtKullaniciAdi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtKullaniciAdi.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtKullaniciAdi.Depth = 0;
            this.txtKullaniciAdi.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtKullaniciAdi.HideSelection = true;
            this.txtKullaniciAdi.Hint = "Kullanıcı Adı";
            this.txtKullaniciAdi.LeadingIcon = null;
            this.txtKullaniciAdi.Location = new System.Drawing.Point(232, 56);
            this.txtKullaniciAdi.MaxLength = 100;
            this.txtKullaniciAdi.MouseState = MaterialSkin.MouseState.OUT;
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.PasswordChar = '\0';
            this.txtKullaniciAdi.PrefixSuffixText = null;
            this.txtKullaniciAdi.ReadOnly = false;
            this.txtKullaniciAdi.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtKullaniciAdi.SelectedText = "";
            this.txtKullaniciAdi.SelectionLength = 0;
            this.txtKullaniciAdi.SelectionStart = 0;
            this.txtKullaniciAdi.ShortcutsEnabled = true;
            this.txtKullaniciAdi.Size = new System.Drawing.Size(204, 48);
            this.txtKullaniciAdi.TabIndex = 1;
            this.txtKullaniciAdi.TabStop = false;
            this.txtKullaniciAdi.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtKullaniciAdi.TrailingIcon = null;
            this.txtKullaniciAdi.UseSystemPasswordChar = false;
            // 
            // txtSifre
            // 
            this.txtSifre.AnimateReadOnly = false;
            this.txtSifre.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtSifre.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtSifre.Depth = 0;
            this.txtSifre.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtSifre.HideSelection = true;
            this.txtSifre.Hint = "Şifre";
            this.txtSifre.LeadingIcon = null;
            this.txtSifre.Location = new System.Drawing.Point(448, 56);
            this.txtSifre.MaxLength = 100;
            this.txtSifre.MouseState = MaterialSkin.MouseState.OUT;
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.PasswordChar = '\0';
            this.txtSifre.PrefixSuffixText = null;
            this.txtSifre.ReadOnly = false;
            this.txtSifre.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSifre.SelectedText = "";
            this.txtSifre.SelectionLength = 0;
            this.txtSifre.SelectionStart = 0;
            this.txtSifre.ShortcutsEnabled = true;
            this.txtSifre.Size = new System.Drawing.Size(204, 48);
            this.txtSifre.TabIndex = 2;
            this.txtSifre.TabStop = false;
            this.txtSifre.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSifre.TrailingIcon = null;
            this.txtSifre.UseSystemPasswordChar = false;
            // 
            // btnOgrenciEkle
            // 
            this.btnOgrenciEkle.AutoSize = false;
            this.btnOgrenciEkle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOgrenciEkle.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnOgrenciEkle.Depth = 0;
            this.btnOgrenciEkle.HighEmphasis = true;
            this.btnOgrenciEkle.Icon = null;
            this.btnOgrenciEkle.Location = new System.Drawing.Point(16, 128);
            this.btnOgrenciEkle.Margin = new System.Windows.Forms.Padding(8, 6, 0, 6);
            this.btnOgrenciEkle.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnOgrenciEkle.Name = "btnOgrenciEkle";
            this.btnOgrenciEkle.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnOgrenciEkle.Size = new System.Drawing.Size(312, 44);
            this.btnOgrenciEkle.TabIndex = 3;
            this.btnOgrenciEkle.Text = "Öğrenci Ekle";
            this.btnOgrenciEkle.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnOgrenciEkle.UseAccentColor = false;
            this.btnOgrenciEkle.UseVisualStyleBackColor = true;
            this.btnOgrenciEkle.Click += new System.EventHandler(this.HandleAddStudentClick);
            // 
            // btnSifreSifirla
            // 
            this.btnSifreSifirla.AutoSize = false;
            this.btnSifreSifirla.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSifreSifirla.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnSifreSifirla.Depth = 0;
            this.btnSifreSifirla.HighEmphasis = true;
            this.btnSifreSifirla.Icon = null;
            this.btnSifreSifirla.Location = new System.Drawing.Point(340, 128);
            this.btnSifreSifirla.Margin = new System.Windows.Forms.Padding(8, 6, 0, 6);
            this.btnSifreSifirla.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnSifreSifirla.Name = "btnSifreSifirla";
            this.btnSifreSifirla.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnSifreSifirla.Size = new System.Drawing.Size(312, 44);
            this.btnSifreSifirla.TabIndex = 4;
            this.btnSifreSifirla.Text = "Şifreyi Sıfırla";
            this.btnSifreSifirla.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnSifreSifirla.UseAccentColor = false;
            this.btnSifreSifirla.UseVisualStyleBackColor = true;
            this.btnSifreSifirla.Click += new System.EventHandler(this.HandleResetPasswordClick);
            // 
            // btnDil
            // 
            this.btnDil.AutoSize = false;
            this.btnDil.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDil.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDil.Depth = 0;
            this.btnDil.HighEmphasis = true;
            this.btnDil.Icon = null;
            this.btnDil.Location = new System.Drawing.Point(592, 6);
            this.btnDil.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnDil.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDil.Name = "btnDil";
            this.btnDil.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnDil.Size = new System.Drawing.Size(60, 34);
            this.btnDil.TabIndex = 2;
            this.btnDil.Text = "EN";
            this.btnDil.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnDil.UseAccentColor = false;
            this.btnDil.UseVisualStyleBackColor = true;
            this.btnDil.Click += new System.EventHandler(this.HandleLanguageButtonClick);
            // 
            // StudentManagementForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(700, 600);
            this.Controls.Add(this.kartListe);
            this.Controls.Add(this.kartBilgi);
            this.MaximizeBox = false;
            this.Name = "StudentManagementForm";
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Öğrenciler";
            this.kartListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).EndInit();
            this.kartBilgi.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MaterialSkin.Controls.MaterialCard kartListe;
        private MaterialSkin.Controls.MaterialLabel lblListe;
        private System.Windows.Forms.DataGridView dgvOgrenciler;
        private MaterialSkin.Controls.MaterialCard kartBilgi;
        private MaterialSkin.Controls.MaterialLabel lblBilgi;
        private MaterialSkin.Controls.MaterialTextBox2 txtAdSoyad;
        private MaterialSkin.Controls.MaterialTextBox2 txtKullaniciAdi;
        private MaterialSkin.Controls.MaterialTextBox2 txtSifre;
        private MaterialSkin.Controls.MaterialButton btnOgrenciEkle;
        private MaterialSkin.Controls.MaterialButton btnSifreSifirla;
        private MaterialSkin.Controls.MaterialButton btnDil;
    }
}
