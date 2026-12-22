namespace HomeworkTracker
{
    partial class FormOgrenci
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
            this.btnDil = new MaterialSkin.Controls.MaterialButton();
            this.tlpAna = new System.Windows.Forms.TableLayoutPanel();
            this.tlpUst = new System.Windows.Forms.TableLayoutPanel();
            this.lblHosgeldin = new MaterialSkin.Controls.MaterialLabel();
            this.btnCikis = new MaterialSkin.Controls.MaterialButton();
            this.btnTeslimAc = new MaterialSkin.Controls.MaterialButton();
            this.kartAktif = new MaterialSkin.Controls.MaterialCard();
            this.dgvAktifOdevler = new System.Windows.Forms.DataGridView();
            this.lblAktif = new MaterialSkin.Controls.MaterialLabel();
            this.kartSuresiDolan = new MaterialSkin.Controls.MaterialCard();
            this.dgvSuresiDolanOdevler = new System.Windows.Forms.DataGridView();
            this.lblSuresiDolan = new MaterialSkin.Controls.MaterialLabel();
            this.kartTeslim = new MaterialSkin.Controls.MaterialCard();
            this.tlpTeslim = new System.Windows.Forms.TableLayoutPanel();
            this.txtPdfYolu = new MaterialSkin.Controls.MaterialTextBox2();
            this.btnDosyaSec = new MaterialSkin.Controls.MaterialButton();
            this.txtTeslimAciklamasi = new MaterialSkin.Controls.MaterialMultiLineTextBox2();
            this.btnOdevYukle = new MaterialSkin.Controls.MaterialButton();
            this.lblTeslim = new MaterialSkin.Controls.MaterialLabel();
            this.ofdPdf = new System.Windows.Forms.OpenFileDialog();
            this.tlpAna.SuspendLayout();
            this.tlpUst.SuspendLayout();
            this.kartAktif.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAktifOdevler)).BeginInit();
            this.kartSuresiDolan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuresiDolanOdevler)).BeginInit();
            this.kartTeslim.SuspendLayout();
            this.tlpTeslim.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpAna
            // 
            this.tlpAna.ColumnCount = 1;
            this.tlpAna.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAna.Controls.Add(this.tlpUst, 0, 0);
            this.tlpAna.Controls.Add(this.kartAktif, 0, 1);
            this.tlpAna.Controls.Add(this.kartSuresiDolan, 0, 2);
            this.tlpAna.Controls.Add(this.kartTeslim, 0, 3);
            this.tlpAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAna.Location = new System.Drawing.Point(3, 64);
            this.tlpAna.Name = "tlpAna";
            this.tlpAna.RowCount = 4;
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.tlpAna.Size = new System.Drawing.Size(994, 673);
            this.tlpAna.TabIndex = 0;
            // 
            // tlpUst
            // 
            this.tlpUst.ColumnCount = 4;
            this.tlpUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tlpUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpUst.Controls.Add(this.btnDil, 1, 0);
            this.tlpUst.Controls.Add(this.lblHosgeldin, 0, 0);
            this.tlpUst.Controls.Add(this.btnCikis, 3, 0);
            this.tlpUst.Controls.Add(this.btnTeslimAc, 2, 0);
            this.tlpUst.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpUst.Location = new System.Drawing.Point(16, 3);
            this.tlpUst.Margin = new System.Windows.Forms.Padding(16, 3, 8, 3);
            this.tlpUst.Name = "tlpUst";
            this.tlpUst.RowCount = 1;
            this.tlpUst.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpUst.Size = new System.Drawing.Size(970, 50);
            this.tlpUst.TabIndex = 0;
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.Depth = 0;
            this.lblHosgeldin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHosgeldin.Font = new System.Drawing.Font("Roboto Medium", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblHosgeldin.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            this.lblHosgeldin.Location = new System.Drawing.Point(3, 0);
            this.lblHosgeldin.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(664, 50);
            this.lblHosgeldin.TabIndex = 0;
            this.lblHosgeldin.Text = "Hoş geldin";
            this.lblHosgeldin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCikis
            // 
            this.btnCikis.AutoSize = false;
            this.btnCikis.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCikis.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCikis.Depth = 0;
            this.btnCikis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCikis.HighEmphasis = true;
            this.btnCikis.Icon = null;
            this.btnCikis.Location = new System.Drawing.Point(848, 6);
            this.btnCikis.Margin = new System.Windows.Forms.Padding(8, 6, 0, 6);
            this.btnCikis.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCikis.Size = new System.Drawing.Size(122, 38);
            this.btnCikis.TabIndex = 1;
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnCikis.UseAccentColor = false;
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.HandleLogOutClick);
            // 
            // btnTeslimAc
            // 
            this.btnTeslimAc.AutoSize = false;
            this.btnTeslimAc.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnTeslimAc.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnTeslimAc.Depth = 0;
            this.btnTeslimAc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTeslimAc.HighEmphasis = true;
            this.btnTeslimAc.Icon = null;
            this.btnTeslimAc.Location = new System.Drawing.Point(674, 6);
            this.btnTeslimAc.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnTeslimAc.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnTeslimAc.Name = "btnTeslimAc";
            this.btnTeslimAc.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnTeslimAc.Size = new System.Drawing.Size(162, 38);
            this.btnTeslimAc.TabIndex = 2;
            this.btnTeslimAc.Text = "Teslimimi Aç";
            this.btnTeslimAc.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnTeslimAc.UseAccentColor = false;
            this.btnTeslimAc.UseVisualStyleBackColor = true;
            this.btnTeslimAc.Click += new System.EventHandler(this.HandleOpenSubmissionClick);
            // 
            // kartAktif
            // 
            this.kartAktif.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.kartAktif.Controls.Add(this.dgvAktifOdevler);
            this.kartAktif.Controls.Add(this.lblAktif);
            this.kartAktif.Depth = 0;
            this.kartAktif.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kartAktif.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.kartAktif.Location = new System.Drawing.Point(8, 64);
            this.kartAktif.Margin = new System.Windows.Forms.Padding(8);
            this.kartAktif.MouseState = MaterialSkin.MouseState.HOVER;
            this.kartAktif.Name = "kartAktif";
            this.kartAktif.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.kartAktif.Size = new System.Drawing.Size(978, 187);
            this.kartAktif.TabIndex = 1;
            // 
            // dgvAktifOdevler
            // 
            this.dgvAktifOdevler.AllowUserToAddRows = false;
            this.dgvAktifOdevler.AllowUserToDeleteRows = false;
            this.dgvAktifOdevler.AllowUserToResizeRows = false;
            this.dgvAktifOdevler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAktifOdevler.BackgroundColor = System.Drawing.Color.White;
            this.dgvAktifOdevler.ColumnHeadersHeight = 29;
            this.dgvAktifOdevler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAktifOdevler.Location = new System.Drawing.Point(16, 44);
            this.dgvAktifOdevler.MultiSelect = false;
            this.dgvAktifOdevler.Name = "dgvAktifOdevler";
            this.dgvAktifOdevler.ReadOnly = true;
            this.dgvAktifOdevler.RowHeadersVisible = false;
            this.dgvAktifOdevler.RowHeadersWidth = 51;
            this.dgvAktifOdevler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAktifOdevler.Size = new System.Drawing.Size(946, 131);
            this.dgvAktifOdevler.TabIndex = 1;
            // 
            // lblAktif
            // 
            this.lblAktif.Depth = 0;
            this.lblAktif.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAktif.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAktif.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblAktif.Location = new System.Drawing.Point(16, 12);
            this.lblAktif.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblAktif.Name = "lblAktif";
            this.lblAktif.Size = new System.Drawing.Size(946, 32);
            this.lblAktif.TabIndex = 0;
            this.lblAktif.Text = "Aktif Ödevler";
            // 
            // kartSuresiDolan
            // 
            this.kartSuresiDolan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.kartSuresiDolan.Controls.Add(this.dgvSuresiDolanOdevler);
            this.kartSuresiDolan.Controls.Add(this.lblSuresiDolan);
            this.kartSuresiDolan.Depth = 0;
            this.kartSuresiDolan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kartSuresiDolan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.kartSuresiDolan.Location = new System.Drawing.Point(8, 267);
            this.kartSuresiDolan.Margin = new System.Windows.Forms.Padding(8);
            this.kartSuresiDolan.MouseState = MaterialSkin.MouseState.HOVER;
            this.kartSuresiDolan.Name = "kartSuresiDolan";
            this.kartSuresiDolan.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.kartSuresiDolan.Size = new System.Drawing.Size(978, 187);
            this.kartSuresiDolan.TabIndex = 2;
            // 
            // dgvSuresiDolanOdevler
            // 
            this.dgvSuresiDolanOdevler.AllowUserToAddRows = false;
            this.dgvSuresiDolanOdevler.AllowUserToDeleteRows = false;
            this.dgvSuresiDolanOdevler.AllowUserToResizeRows = false;
            this.dgvSuresiDolanOdevler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuresiDolanOdevler.BackgroundColor = System.Drawing.Color.White;
            this.dgvSuresiDolanOdevler.ColumnHeadersHeight = 29;
            this.dgvSuresiDolanOdevler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSuresiDolanOdevler.Location = new System.Drawing.Point(16, 44);
            this.dgvSuresiDolanOdevler.MultiSelect = false;
            this.dgvSuresiDolanOdevler.Name = "dgvSuresiDolanOdevler";
            this.dgvSuresiDolanOdevler.ReadOnly = true;
            this.dgvSuresiDolanOdevler.RowHeadersVisible = false;
            this.dgvSuresiDolanOdevler.RowHeadersWidth = 51;
            this.dgvSuresiDolanOdevler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuresiDolanOdevler.Size = new System.Drawing.Size(946, 131);
            this.dgvSuresiDolanOdevler.TabIndex = 1;
            // 
            // lblSuresiDolan
            // 
            this.lblSuresiDolan.Depth = 0;
            this.lblSuresiDolan.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSuresiDolan.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSuresiDolan.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblSuresiDolan.Location = new System.Drawing.Point(16, 12);
            this.lblSuresiDolan.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblSuresiDolan.Name = "lblSuresiDolan";
            this.lblSuresiDolan.Size = new System.Drawing.Size(946, 32);
            this.lblSuresiDolan.TabIndex = 0;
            this.lblSuresiDolan.Text = "Süresi Dolan Ödevler";
            // 
            // kartTeslim
            // 
            this.kartTeslim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.kartTeslim.Controls.Add(this.tlpTeslim);
            this.kartTeslim.Controls.Add(this.lblTeslim);
            this.kartTeslim.Depth = 0;
            this.kartTeslim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kartTeslim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.kartTeslim.Location = new System.Drawing.Point(8, 470);
            this.kartTeslim.Margin = new System.Windows.Forms.Padding(8);
            this.kartTeslim.MouseState = MaterialSkin.MouseState.HOVER;
            this.kartTeslim.Name = "kartTeslim";
            this.kartTeslim.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.kartTeslim.Size = new System.Drawing.Size(978, 195);
            this.kartTeslim.TabIndex = 3;
            // 
            // tlpTeslim
            // 
            this.tlpTeslim.ColumnCount = 2;
            this.tlpTeslim.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTeslim.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tlpTeslim.Controls.Add(this.txtPdfYolu, 0, 0);
            this.tlpTeslim.Controls.Add(this.btnDosyaSec, 1, 0);
            this.tlpTeslim.Controls.Add(this.txtTeslimAciklamasi, 0, 1);
            this.tlpTeslim.Controls.Add(this.btnOdevYukle, 1, 1);
            this.tlpTeslim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTeslim.Location = new System.Drawing.Point(16, 44);
            this.tlpTeslim.Name = "tlpTeslim";
            this.tlpTeslim.RowCount = 2;
            this.tlpTeslim.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tlpTeslim.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTeslim.Size = new System.Drawing.Size(946, 139);
            this.tlpTeslim.TabIndex = 1;
            // 
            // txtPdfYolu
            // 
            this.txtPdfYolu.AnimateReadOnly = false;
            this.txtPdfYolu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtPdfYolu.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtPdfYolu.Depth = 0;
            this.txtPdfYolu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPdfYolu.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtPdfYolu.HideSelection = true;
            this.txtPdfYolu.Hint = "PDF Dosyası";
            this.txtPdfYolu.LeadingIcon = null;
            this.txtPdfYolu.Location = new System.Drawing.Point(0, 3);
            this.txtPdfYolu.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtPdfYolu.MaxLength = 32767;
            this.txtPdfYolu.MouseState = MaterialSkin.MouseState.OUT;
            this.txtPdfYolu.Name = "txtPdfYolu";
            this.txtPdfYolu.PasswordChar = '\0';
            this.txtPdfYolu.PrefixSuffixText = null;
            this.txtPdfYolu.ReadOnly = true;
            this.txtPdfYolu.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtPdfYolu.SelectedText = "";
            this.txtPdfYolu.SelectionLength = 0;
            this.txtPdfYolu.SelectionStart = 0;
            this.txtPdfYolu.ShortcutsEnabled = true;
            this.txtPdfYolu.Size = new System.Drawing.Size(756, 48);
            this.txtPdfYolu.TabIndex = 0;
            this.txtPdfYolu.TabStop = false;
            this.txtPdfYolu.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtPdfYolu.TrailingIcon = null;
            this.txtPdfYolu.UseSystemPasswordChar = false;
            // 
            // btnDosyaSec
            // 
            this.btnDosyaSec.AutoSize = false;
            this.btnDosyaSec.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDosyaSec.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDosyaSec.Depth = 0;
            this.btnDosyaSec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDosyaSec.HighEmphasis = true;
            this.btnDosyaSec.Icon = null;
            this.btnDosyaSec.Location = new System.Drawing.Point(764, 6);
            this.btnDosyaSec.Margin = new System.Windows.Forms.Padding(8, 6, 0, 6);
            this.btnDosyaSec.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDosyaSec.Name = "btnDosyaSec";
            this.btnDosyaSec.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnDosyaSec.Size = new System.Drawing.Size(182, 44);
            this.btnDosyaSec.TabIndex = 1;
            this.btnDosyaSec.Text = "PDF Seç";
            this.btnDosyaSec.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnDosyaSec.UseAccentColor = false;
            this.btnDosyaSec.UseVisualStyleBackColor = true;
            this.btnDosyaSec.Click += new System.EventHandler(this.HandleChoosePdfClick);
            // 
            // txtTeslimAciklamasi
            // 
            this.txtTeslimAciklamasi.AnimateReadOnly = false;
            this.txtTeslimAciklamasi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtTeslimAciklamasi.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtTeslimAciklamasi.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTeslimAciklamasi.Depth = 0;
            this.txtTeslimAciklamasi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTeslimAciklamasi.HideSelection = true;
            this.txtTeslimAciklamasi.Hint = "Teslim Açıklaması";
            this.txtTeslimAciklamasi.Location = new System.Drawing.Point(0, 59);
            this.txtTeslimAciklamasi.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtTeslimAciklamasi.MaxLength = 32767;
            this.txtTeslimAciklamasi.MouseState = MaterialSkin.MouseState.OUT;
            this.txtTeslimAciklamasi.Name = "txtTeslimAciklamasi";
            this.txtTeslimAciklamasi.PasswordChar = '\0';
            this.txtTeslimAciklamasi.ReadOnly = false;
            this.txtTeslimAciklamasi.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTeslimAciklamasi.SelectedText = "";
            this.txtTeslimAciklamasi.SelectionLength = 0;
            this.txtTeslimAciklamasi.SelectionStart = 0;
            this.txtTeslimAciklamasi.ShortcutsEnabled = true;
            this.txtTeslimAciklamasi.Size = new System.Drawing.Size(756, 77);
            this.txtTeslimAciklamasi.TabIndex = 2;
            this.txtTeslimAciklamasi.TabStop = false;
            this.txtTeslimAciklamasi.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtTeslimAciklamasi.UseSystemPasswordChar = false;
            // 
            // btnOdevYukle
            // 
            this.btnOdevYukle.AutoSize = false;
            this.btnOdevYukle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOdevYukle.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnOdevYukle.Depth = 0;
            this.btnOdevYukle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnOdevYukle.Enabled = false;
            this.btnOdevYukle.HighEmphasis = true;
            this.btnOdevYukle.Icon = null;
            this.btnOdevYukle.Location = new System.Drawing.Point(764, 89);
            this.btnOdevYukle.Margin = new System.Windows.Forms.Padding(8, 6, 0, 6);
            this.btnOdevYukle.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnOdevYukle.Name = "btnOdevYukle";
            this.btnOdevYukle.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnOdevYukle.Size = new System.Drawing.Size(182, 44);
            this.btnOdevYukle.TabIndex = 3;
            this.btnOdevYukle.Text = "Ödevi Teslim Et";
            this.btnOdevYukle.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnOdevYukle.UseAccentColor = false;
            this.btnOdevYukle.UseVisualStyleBackColor = true;
            // 
            // lblTeslim
            // 
            this.lblTeslim.Depth = 0;
            this.lblTeslim.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTeslim.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTeslim.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblTeslim.Location = new System.Drawing.Point(16, 12);
            this.lblTeslim.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTeslim.Name = "lblTeslim";
            this.lblTeslim.Size = new System.Drawing.Size(946, 32);
            this.lblTeslim.TabIndex = 0;
            this.lblTeslim.Text = "Ödev Teslimi";
            // 
            // ofdPdf
            // 
            this.ofdPdf.Filter = "PDF Dosyaları (*.pdf)|*.pdf";
            this.ofdPdf.Title = "Ödev PDF\'ini Seç";
            // 
            // btnDil
            // 
            this.btnDil.AutoSize = false;
            this.btnDil.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDil.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDil.Depth = 0;
            this.btnDil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDil.HighEmphasis = true;
            this.btnDil.Icon = null;
            this.btnDil.Location = new System.Drawing.Point(600, 6);
            this.btnDil.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnDil.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDil.Name = "btnDil";
            this.btnDil.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnDil.Size = new System.Drawing.Size(62, 38);
            this.btnDil.TabIndex = 3;
            this.btnDil.Text = "EN";
            this.btnDil.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnDil.UseAccentColor = false;
            this.btnDil.UseVisualStyleBackColor = true;
            this.btnDil.Click += new System.EventHandler(this.HandleLanguageButtonClick);
            // 
            // FormOgrenci
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1000, 740);
            this.Controls.Add(this.tlpAna);
            this.MinimumSize = new System.Drawing.Size(860, 660);
            this.Name = "FormOgrenci";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ödev Takip - Öğrenci";
            this.tlpAna.ResumeLayout(false);
            this.tlpUst.ResumeLayout(false);
            this.kartAktif.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAktifOdevler)).EndInit();
            this.kartSuresiDolan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuresiDolanOdevler)).EndInit();
            this.kartTeslim.ResumeLayout(false);
            this.tlpTeslim.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpAna;
        private System.Windows.Forms.TableLayoutPanel tlpUst;
        private MaterialSkin.Controls.MaterialLabel lblHosgeldin;
        private MaterialSkin.Controls.MaterialButton btnCikis;
        private MaterialSkin.Controls.MaterialCard kartAktif;
        private MaterialSkin.Controls.MaterialLabel lblAktif;
        private System.Windows.Forms.DataGridView dgvAktifOdevler;
        private MaterialSkin.Controls.MaterialCard kartSuresiDolan;
        private MaterialSkin.Controls.MaterialLabel lblSuresiDolan;
        private System.Windows.Forms.DataGridView dgvSuresiDolanOdevler;
        private MaterialSkin.Controls.MaterialCard kartTeslim;
        private MaterialSkin.Controls.MaterialLabel lblTeslim;
        private System.Windows.Forms.TableLayoutPanel tlpTeslim;
        private MaterialSkin.Controls.MaterialTextBox2 txtPdfYolu;
        private MaterialSkin.Controls.MaterialButton btnDosyaSec;
        private MaterialSkin.Controls.MaterialMultiLineTextBox2 txtTeslimAciklamasi;
        private MaterialSkin.Controls.MaterialButton btnOdevYukle;
        private System.Windows.Forms.OpenFileDialog ofdPdf;
        private MaterialSkin.Controls.MaterialButton btnTeslimAc;
        private MaterialSkin.Controls.MaterialButton btnDil;
    }
}
