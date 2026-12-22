namespace HomeworkTracker
{
    partial class FormOgretmen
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
            this.secSekmeler = new MaterialSkin.Controls.MaterialTabSelector();
            this.tabOgretmen = new MaterialSkin.Controls.MaterialTabControl();
            this.tabOdevler = new System.Windows.Forms.TabPage();
            this.tlpOdevler = new System.Windows.Forms.TableLayoutPanel();
            this.kartOdevListesi = new MaterialSkin.Controls.MaterialCard();
            this.dgvOdevler = new System.Windows.Forms.DataGridView();
            this.lblOdevListesi = new MaterialSkin.Controls.MaterialLabel();
            this.kartOdevDetay = new MaterialSkin.Controls.MaterialCard();
            this.tlpOdevDetay = new System.Windows.Forms.TableLayoutPanel();
            this.txtOdevBaslik = new MaterialSkin.Controls.MaterialTextBox2();
            this.lblBaslangic = new MaterialSkin.Controls.MaterialLabel();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.txtOdevAciklama = new MaterialSkin.Controls.MaterialMultiLineTextBox2();
            this.lblBitis = new MaterialSkin.Controls.MaterialLabel();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.tlpOdevButon = new System.Windows.Forms.TableLayoutPanel();
            this.btnOdevEkle = new MaterialSkin.Controls.MaterialButton();
            this.btnOdevGuncelle = new MaterialSkin.Controls.MaterialButton();
            this.btnOdevSil = new MaterialSkin.Controls.MaterialButton();
            this.btnTemizle = new MaterialSkin.Controls.MaterialButton();
            this.lblOdevDetay = new MaterialSkin.Controls.MaterialLabel();
            this.tabTeslimler = new System.Windows.Forms.TabPage();
            this.tlpTeslimler = new System.Windows.Forms.TableLayoutPanel();
            this.kartTeslimListesi = new MaterialSkin.Controls.MaterialCard();
            this.dgvTeslimler = new System.Windows.Forms.DataGridView();
            this.lblTeslimListesi = new MaterialSkin.Controls.MaterialLabel();
            this.kartTeslimDetay = new MaterialSkin.Controls.MaterialCard();
            this.tlpTeslimDetay = new System.Windows.Forms.TableLayoutPanel();
            this.txtTeslimDetayAciklama = new MaterialSkin.Controls.MaterialMultiLineTextBox2();
            this.btnPdfAc = new MaterialSkin.Controls.MaterialButton();
            this.btnPdfIndir = new MaterialSkin.Controls.MaterialButton();
            this.lblPuan = new MaterialSkin.Controls.MaterialLabel();
            this.nudPuan = new System.Windows.Forms.NumericUpDown();
            this.btnPuanKaydet = new MaterialSkin.Controls.MaterialButton();
            this.lblTeslimDetay = new MaterialSkin.Controls.MaterialLabel();
            this.chkPuansiz = new MaterialSkin.Controls.MaterialCheckbox();
            this.btnEtmeyenler = new MaterialSkin.Controls.MaterialButton();
            this.btnOgrenciler = new MaterialSkin.Controls.MaterialButton();
            this.tlpAna.SuspendLayout();
            this.tlpUst.SuspendLayout();
            this.tabOgretmen.SuspendLayout();
            this.tabOdevler.SuspendLayout();
            this.tlpOdevler.SuspendLayout();
            this.kartOdevListesi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdevler)).BeginInit();
            this.kartOdevDetay.SuspendLayout();
            this.tlpOdevDetay.SuspendLayout();
            this.tlpOdevButon.SuspendLayout();
            this.tabTeslimler.SuspendLayout();
            this.tlpTeslimler.SuspendLayout();
            this.kartTeslimListesi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTeslimler)).BeginInit();
            this.kartTeslimDetay.SuspendLayout();
            this.tlpTeslimDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPuan)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpAna
            // 
            this.tlpAna.ColumnCount = 1;
            this.tlpAna.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAna.Controls.Add(this.tlpUst, 0, 0);
            this.tlpAna.Controls.Add(this.secSekmeler, 0, 1);
            this.tlpAna.Controls.Add(this.tabOgretmen, 0, 2);
            this.tlpAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAna.Location = new System.Drawing.Point(3, 64);
            this.tlpAna.Name = "tlpAna";
            this.tlpAna.RowCount = 3;
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAna.Size = new System.Drawing.Size(994, 673);
            this.tlpAna.TabIndex = 0;
            // 
            // tlpUst
            // 
            this.tlpUst.ColumnCount = 4;
            this.tlpUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tlpUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpUst.Controls.Add(this.btnDil, 1, 0);
            this.tlpUst.Controls.Add(this.lblHosgeldin, 0, 0);
            this.tlpUst.Controls.Add(this.btnCikis, 3, 0);
            this.tlpUst.Controls.Add(this.btnOgrenciler, 2, 0);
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
            this.lblHosgeldin.Size = new System.Drawing.Size(684, 50);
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
            // secSekmeler
            // 
            this.secSekmeler.BaseTabControl = this.tabOgretmen;
            this.secSekmeler.CharacterCasing = MaterialSkin.Controls.MaterialTabSelector.CustomCharacterCasing.Normal;
            this.secSekmeler.Depth = 0;
            this.secSekmeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.secSekmeler.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.secSekmeler.Location = new System.Drawing.Point(0, 56);
            this.secSekmeler.Margin = new System.Windows.Forms.Padding(0);
            this.secSekmeler.MouseState = MaterialSkin.MouseState.HOVER;
            this.secSekmeler.Name = "secSekmeler";
            this.secSekmeler.Size = new System.Drawing.Size(994, 48);
            this.secSekmeler.TabIndex = 1;
            // 
            // tabOgretmen
            // 
            this.tabOgretmen.Controls.Add(this.tabOdevler);
            this.tabOgretmen.Controls.Add(this.tabTeslimler);
            this.tabOgretmen.Depth = 0;
            this.tabOgretmen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabOgretmen.Location = new System.Drawing.Point(0, 104);
            this.tabOgretmen.Margin = new System.Windows.Forms.Padding(0);
            this.tabOgretmen.MouseState = MaterialSkin.MouseState.HOVER;
            this.tabOgretmen.Multiline = true;
            this.tabOgretmen.Name = "tabOgretmen";
            this.tabOgretmen.SelectedIndex = 0;
            this.tabOgretmen.Size = new System.Drawing.Size(994, 569);
            this.tabOgretmen.TabIndex = 2;
            // 
            // tabOdevler
            // 
            this.tabOdevler.Controls.Add(this.tlpOdevler);
            this.tabOdevler.Location = new System.Drawing.Point(4, 25);
            this.tabOdevler.Name = "tabOdevler";
            this.tabOdevler.Size = new System.Drawing.Size(986, 540);
            this.tabOdevler.TabIndex = 0;
            this.tabOdevler.Text = "Ödevler";
            // 
            // tlpOdevler
            // 
            this.tlpOdevler.ColumnCount = 1;
            this.tlpOdevler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOdevler.Controls.Add(this.kartOdevListesi, 0, 0);
            this.tlpOdevler.Controls.Add(this.kartOdevDetay, 0, 1);
            this.tlpOdevler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOdevler.Location = new System.Drawing.Point(0, 0);
            this.tlpOdevler.Name = "tlpOdevler";
            this.tlpOdevler.RowCount = 2;
            this.tlpOdevler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOdevler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 276F));
            this.tlpOdevler.Size = new System.Drawing.Size(986, 540);
            this.tlpOdevler.TabIndex = 0;
            // 
            // kartOdevListesi
            // 
            this.kartOdevListesi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.kartOdevListesi.Controls.Add(this.btnEtmeyenler);
            this.kartOdevListesi.Controls.Add(this.dgvOdevler);
            this.kartOdevListesi.Controls.Add(this.lblOdevListesi);
            this.kartOdevListesi.Depth = 0;
            this.kartOdevListesi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kartOdevListesi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.kartOdevListesi.Location = new System.Drawing.Point(8, 8);
            this.kartOdevListesi.Margin = new System.Windows.Forms.Padding(8);
            this.kartOdevListesi.MouseState = MaterialSkin.MouseState.HOVER;
            this.kartOdevListesi.Name = "kartOdevListesi";
            this.kartOdevListesi.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.kartOdevListesi.Size = new System.Drawing.Size(970, 248);
            this.kartOdevListesi.TabIndex = 0;
            // 
            // dgvOdevler
            // 
            this.dgvOdevler.AllowUserToAddRows = false;
            this.dgvOdevler.AllowUserToDeleteRows = false;
            this.dgvOdevler.AllowUserToResizeRows = false;
            this.dgvOdevler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOdevler.BackgroundColor = System.Drawing.Color.White;
            this.dgvOdevler.ColumnHeadersHeight = 29;
            this.dgvOdevler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOdevler.Location = new System.Drawing.Point(16, 44);
            this.dgvOdevler.MultiSelect = false;
            this.dgvOdevler.Name = "dgvOdevler";
            this.dgvOdevler.ReadOnly = true;
            this.dgvOdevler.RowHeadersVisible = false;
            this.dgvOdevler.RowHeadersWidth = 51;
            this.dgvOdevler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOdevler.Size = new System.Drawing.Size(938, 192);
            this.dgvOdevler.TabIndex = 1;
            // 
            // lblOdevListesi
            // 
            this.lblOdevListesi.Depth = 0;
            this.lblOdevListesi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOdevListesi.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblOdevListesi.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblOdevListesi.Location = new System.Drawing.Point(16, 12);
            this.lblOdevListesi.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblOdevListesi.Name = "lblOdevListesi";
            this.lblOdevListesi.Size = new System.Drawing.Size(938, 32);
            this.lblOdevListesi.TabIndex = 0;
            this.lblOdevListesi.Text = "Ödev Listesi";
            // 
            // kartOdevDetay
            // 
            this.kartOdevDetay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.kartOdevDetay.Controls.Add(this.tlpOdevDetay);
            this.kartOdevDetay.Controls.Add(this.lblOdevDetay);
            this.kartOdevDetay.Depth = 0;
            this.kartOdevDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kartOdevDetay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.kartOdevDetay.Location = new System.Drawing.Point(8, 272);
            this.kartOdevDetay.Margin = new System.Windows.Forms.Padding(8);
            this.kartOdevDetay.MouseState = MaterialSkin.MouseState.HOVER;
            this.kartOdevDetay.Name = "kartOdevDetay";
            this.kartOdevDetay.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.kartOdevDetay.Size = new System.Drawing.Size(970, 260);
            this.kartOdevDetay.TabIndex = 1;
            // 
            // tlpOdevDetay
            // 
            this.tlpOdevDetay.ColumnCount = 3;
            this.tlpOdevDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOdevDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpOdevDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.tlpOdevDetay.Controls.Add(this.txtOdevBaslik, 0, 0);
            this.tlpOdevDetay.Controls.Add(this.lblBaslangic, 1, 0);
            this.tlpOdevDetay.Controls.Add(this.dtpBaslangic, 2, 0);
            this.tlpOdevDetay.Controls.Add(this.txtOdevAciklama, 0, 1);
            this.tlpOdevDetay.Controls.Add(this.lblBitis, 1, 1);
            this.tlpOdevDetay.Controls.Add(this.dtpBitis, 2, 1);
            this.tlpOdevDetay.Controls.Add(this.tlpOdevButon, 0, 2);
            this.tlpOdevDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOdevDetay.Location = new System.Drawing.Point(16, 44);
            this.tlpOdevDetay.Name = "tlpOdevDetay";
            this.tlpOdevDetay.RowCount = 3;
            this.tlpOdevDetay.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tlpOdevDetay.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOdevDetay.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tlpOdevDetay.Size = new System.Drawing.Size(938, 204);
            this.tlpOdevDetay.TabIndex = 1;
            // 
            // txtOdevBaslik
            // 
            this.txtOdevBaslik.AnimateReadOnly = false;
            this.txtOdevBaslik.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtOdevBaslik.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtOdevBaslik.Depth = 0;
            this.txtOdevBaslik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOdevBaslik.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtOdevBaslik.HideSelection = true;
            this.txtOdevBaslik.Hint = "Başlık";
            this.txtOdevBaslik.LeadingIcon = null;
            this.txtOdevBaslik.Location = new System.Drawing.Point(0, 3);
            this.txtOdevBaslik.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtOdevBaslik.MaxLength = 32767;
            this.txtOdevBaslik.MouseState = MaterialSkin.MouseState.OUT;
            this.txtOdevBaslik.Name = "txtOdevBaslik";
            this.txtOdevBaslik.PasswordChar = '\0';
            this.txtOdevBaslik.PrefixSuffixText = null;
            this.txtOdevBaslik.ReadOnly = false;
            this.txtOdevBaslik.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtOdevBaslik.SelectedText = "";
            this.txtOdevBaslik.SelectionLength = 0;
            this.txtOdevBaslik.SelectionStart = 0;
            this.txtOdevBaslik.ShortcutsEnabled = true;
            this.txtOdevBaslik.Size = new System.Drawing.Size(598, 48);
            this.txtOdevBaslik.TabIndex = 0;
            this.txtOdevBaslik.TabStop = false;
            this.txtOdevBaslik.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtOdevBaslik.TrailingIcon = null;
            this.txtOdevBaslik.UseSystemPasswordChar = false;
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.Depth = 0;
            this.lblBaslangic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBaslangic.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBaslangic.Location = new System.Drawing.Point(610, 0);
            this.lblBaslangic.Margin = new System.Windows.Forms.Padding(12, 0, 3, 0);
            this.lblBaslangic.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(95, 56);
            this.lblBaslangic.TabIndex = 5;
            this.lblBaslangic.Text = "Başlangıç";
            this.lblBaslangic.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpBaslangic.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpBaslangic.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBaslangic.Location = new System.Drawing.Point(711, 12);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(224, 32);
            this.dtpBaslangic.TabIndex = 2;
            // 
            // txtOdevAciklama
            // 
            this.txtOdevAciklama.AnimateReadOnly = false;
            this.txtOdevAciklama.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtOdevAciklama.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtOdevAciklama.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtOdevAciklama.Depth = 0;
            this.txtOdevAciklama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOdevAciklama.HideSelection = true;
            this.txtOdevAciklama.Hint = "Açıklama";
            this.txtOdevAciklama.Location = new System.Drawing.Point(0, 59);
            this.txtOdevAciklama.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtOdevAciklama.MaxLength = 32767;
            this.txtOdevAciklama.MouseState = MaterialSkin.MouseState.OUT;
            this.txtOdevAciklama.Name = "txtOdevAciklama";
            this.txtOdevAciklama.PasswordChar = '\0';
            this.txtOdevAciklama.ReadOnly = false;
            this.txtOdevAciklama.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOdevAciklama.SelectedText = "";
            this.txtOdevAciklama.SelectionLength = 0;
            this.txtOdevAciklama.SelectionStart = 0;
            this.txtOdevAciklama.ShortcutsEnabled = true;
            this.txtOdevAciklama.Size = new System.Drawing.Size(598, 90);
            this.txtOdevAciklama.TabIndex = 1;
            this.txtOdevAciklama.TabStop = false;
            this.txtOdevAciklama.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtOdevAciklama.UseSystemPasswordChar = false;
            // 
            // lblBitis
            // 
            this.lblBitis.Depth = 0;
            this.lblBitis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBitis.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBitis.Location = new System.Drawing.Point(610, 56);
            this.lblBitis.Margin = new System.Windows.Forms.Padding(12, 0, 3, 0);
            this.lblBitis.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(95, 96);
            this.lblBitis.TabIndex = 6;
            this.lblBitis.Text = "Son Teslim";
            this.lblBitis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpBitis
            // 
            this.dtpBitis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpBitis.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpBitis.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBitis.Location = new System.Drawing.Point(711, 88);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(224, 32);
            this.dtpBitis.TabIndex = 3;
            // 
            // tlpOdevButon
            // 
            this.tlpOdevButon.ColumnCount = 4;
            this.tlpOdevDetay.SetColumnSpan(this.tlpOdevButon, 3);
            this.tlpOdevButon.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpOdevButon.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpOdevButon.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpOdevButon.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpOdevButon.Controls.Add(this.btnOdevEkle, 0, 0);
            this.tlpOdevButon.Controls.Add(this.btnOdevGuncelle, 1, 0);
            this.tlpOdevButon.Controls.Add(this.btnOdevSil, 2, 0);
            this.tlpOdevButon.Controls.Add(this.btnTemizle, 3, 0);
            this.tlpOdevButon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOdevButon.Location = new System.Drawing.Point(0, 152);
            this.tlpOdevButon.Margin = new System.Windows.Forms.Padding(0);
            this.tlpOdevButon.Name = "tlpOdevButon";
            this.tlpOdevButon.RowCount = 1;
            this.tlpOdevButon.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOdevButon.Size = new System.Drawing.Size(938, 52);
            this.tlpOdevButon.TabIndex = 4;
            // 
            // btnOdevEkle
            // 
            this.btnOdevEkle.AutoSize = false;
            this.btnOdevEkle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOdevEkle.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnOdevEkle.Depth = 0;
            this.btnOdevEkle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOdevEkle.HighEmphasis = true;
            this.btnOdevEkle.Icon = null;
            this.btnOdevEkle.Location = new System.Drawing.Point(0, 6);
            this.btnOdevEkle.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.btnOdevEkle.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnOdevEkle.Name = "btnOdevEkle";
            this.btnOdevEkle.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnOdevEkle.Size = new System.Drawing.Size(234, 46);
            this.btnOdevEkle.TabIndex = 0;
            this.btnOdevEkle.Text = "Ödev Oluştur";
            this.btnOdevEkle.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnOdevEkle.UseAccentColor = false;
            this.btnOdevEkle.UseVisualStyleBackColor = true;
            // 
            // btnOdevGuncelle
            // 
            this.btnOdevGuncelle.AutoSize = false;
            this.btnOdevGuncelle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOdevGuncelle.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnOdevGuncelle.Depth = 0;
            this.btnOdevGuncelle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOdevGuncelle.Enabled = false;
            this.btnOdevGuncelle.HighEmphasis = true;
            this.btnOdevGuncelle.Icon = null;
            this.btnOdevGuncelle.Location = new System.Drawing.Point(242, 6);
            this.btnOdevGuncelle.Margin = new System.Windows.Forms.Padding(8, 6, 0, 0);
            this.btnOdevGuncelle.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnOdevGuncelle.Name = "btnOdevGuncelle";
            this.btnOdevGuncelle.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnOdevGuncelle.Size = new System.Drawing.Size(226, 46);
            this.btnOdevGuncelle.TabIndex = 1;
            this.btnOdevGuncelle.Text = "Güncelle";
            this.btnOdevGuncelle.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnOdevGuncelle.UseAccentColor = false;
            this.btnOdevGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnOdevSil
            // 
            this.btnOdevSil.AutoSize = false;
            this.btnOdevSil.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOdevSil.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnOdevSil.Depth = 0;
            this.btnOdevSil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOdevSil.Enabled = false;
            this.btnOdevSil.HighEmphasis = true;
            this.btnOdevSil.Icon = null;
            this.btnOdevSil.Location = new System.Drawing.Point(476, 6);
            this.btnOdevSil.Margin = new System.Windows.Forms.Padding(8, 6, 0, 0);
            this.btnOdevSil.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnOdevSil.Name = "btnOdevSil";
            this.btnOdevSil.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnOdevSil.Size = new System.Drawing.Size(226, 46);
            this.btnOdevSil.TabIndex = 2;
            this.btnOdevSil.Text = "Sil";
            this.btnOdevSil.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnOdevSil.UseAccentColor = false;
            this.btnOdevSil.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            this.btnTemizle.AutoSize = false;
            this.btnTemizle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnTemizle.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnTemizle.Depth = 0;
            this.btnTemizle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTemizle.HighEmphasis = true;
            this.btnTemizle.Icon = null;
            this.btnTemizle.Location = new System.Drawing.Point(710, 6);
            this.btnTemizle.Margin = new System.Windows.Forms.Padding(8, 6, 0, 0);
            this.btnTemizle.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnTemizle.Size = new System.Drawing.Size(228, 46);
            this.btnTemizle.TabIndex = 3;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btnTemizle.UseAccentColor = false;
            this.btnTemizle.UseVisualStyleBackColor = true;
            // 
            // lblOdevDetay
            // 
            this.lblOdevDetay.Depth = 0;
            this.lblOdevDetay.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOdevDetay.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblOdevDetay.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblOdevDetay.Location = new System.Drawing.Point(16, 12);
            this.lblOdevDetay.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblOdevDetay.Name = "lblOdevDetay";
            this.lblOdevDetay.Size = new System.Drawing.Size(938, 32);
            this.lblOdevDetay.TabIndex = 0;
            this.lblOdevDetay.Text = "Ödev Bilgileri";
            // 
            // tabTeslimler
            // 
            this.tabTeslimler.Controls.Add(this.tlpTeslimler);
            this.tabTeslimler.Location = new System.Drawing.Point(4, 25);
            this.tabTeslimler.Name = "tabTeslimler";
            this.tabTeslimler.Size = new System.Drawing.Size(986, 540);
            this.tabTeslimler.TabIndex = 1;
            this.tabTeslimler.Text = "Teslimler";
            // 
            // tlpTeslimler
            // 
            this.tlpTeslimler.ColumnCount = 1;
            this.tlpTeslimler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTeslimler.Controls.Add(this.kartTeslimListesi, 0, 0);
            this.tlpTeslimler.Controls.Add(this.kartTeslimDetay, 0, 1);
            this.tlpTeslimler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTeslimler.Location = new System.Drawing.Point(0, 0);
            this.tlpTeslimler.Name = "tlpTeslimler";
            this.tlpTeslimler.RowCount = 2;
            this.tlpTeslimler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTeslimler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.tlpTeslimler.Size = new System.Drawing.Size(986, 540);
            this.tlpTeslimler.TabIndex = 0;
            // 
            // kartTeslimListesi
            // 
            this.kartTeslimListesi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.kartTeslimListesi.Controls.Add(this.chkPuansiz);
            this.kartTeslimListesi.Controls.Add(this.dgvTeslimler);
            this.kartTeslimListesi.Controls.Add(this.lblTeslimListesi);
            this.kartTeslimListesi.Depth = 0;
            this.kartTeslimListesi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kartTeslimListesi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.kartTeslimListesi.Location = new System.Drawing.Point(8, 8);
            this.kartTeslimListesi.Margin = new System.Windows.Forms.Padding(8);
            this.kartTeslimListesi.MouseState = MaterialSkin.MouseState.HOVER;
            this.kartTeslimListesi.Name = "kartTeslimListesi";
            this.kartTeslimListesi.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.kartTeslimListesi.Size = new System.Drawing.Size(970, 294);
            this.kartTeslimListesi.TabIndex = 0;
            // 
            // dgvTeslimler
            // 
            this.dgvTeslimler.AllowUserToAddRows = false;
            this.dgvTeslimler.AllowUserToDeleteRows = false;
            this.dgvTeslimler.AllowUserToResizeRows = false;
            this.dgvTeslimler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTeslimler.BackgroundColor = System.Drawing.Color.White;
            this.dgvTeslimler.ColumnHeadersHeight = 29;
            this.dgvTeslimler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTeslimler.Location = new System.Drawing.Point(16, 44);
            this.dgvTeslimler.MultiSelect = false;
            this.dgvTeslimler.Name = "dgvTeslimler";
            this.dgvTeslimler.ReadOnly = true;
            this.dgvTeslimler.RowHeadersVisible = false;
            this.dgvTeslimler.RowHeadersWidth = 51;
            this.dgvTeslimler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTeslimler.Size = new System.Drawing.Size(938, 238);
            this.dgvTeslimler.TabIndex = 1;
            // 
            // lblTeslimListesi
            // 
            this.lblTeslimListesi.Depth = 0;
            this.lblTeslimListesi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTeslimListesi.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTeslimListesi.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblTeslimListesi.Location = new System.Drawing.Point(16, 12);
            this.lblTeslimListesi.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTeslimListesi.Name = "lblTeslimListesi";
            this.lblTeslimListesi.Size = new System.Drawing.Size(938, 32);
            this.lblTeslimListesi.TabIndex = 0;
            this.lblTeslimListesi.Text = "Öğrenci Teslimleri";
            // 
            // kartTeslimDetay
            // 
            this.kartTeslimDetay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.kartTeslimDetay.Controls.Add(this.tlpTeslimDetay);
            this.kartTeslimDetay.Controls.Add(this.lblTeslimDetay);
            this.kartTeslimDetay.Depth = 0;
            this.kartTeslimDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kartTeslimDetay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.kartTeslimDetay.Location = new System.Drawing.Point(8, 318);
            this.kartTeslimDetay.Margin = new System.Windows.Forms.Padding(8);
            this.kartTeslimDetay.MouseState = MaterialSkin.MouseState.HOVER;
            this.kartTeslimDetay.Name = "kartTeslimDetay";
            this.kartTeslimDetay.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.kartTeslimDetay.Size = new System.Drawing.Size(970, 214);
            this.kartTeslimDetay.TabIndex = 1;
            // 
            // tlpTeslimDetay
            // 
            this.tlpTeslimDetay.ColumnCount = 6;
            this.tlpTeslimDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpTeslimDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpTeslimDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTeslimDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpTeslimDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlpTeslimDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tlpTeslimDetay.Controls.Add(this.txtTeslimDetayAciklama, 0, 0);
            this.tlpTeslimDetay.Controls.Add(this.btnPdfAc, 0, 1);
            this.tlpTeslimDetay.Controls.Add(this.btnPdfIndir, 1, 1);
            this.tlpTeslimDetay.Controls.Add(this.lblPuan, 3, 1);
            this.tlpTeslimDetay.Controls.Add(this.nudPuan, 4, 1);
            this.tlpTeslimDetay.Controls.Add(this.btnPuanKaydet, 5, 1);
            this.tlpTeslimDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTeslimDetay.Location = new System.Drawing.Point(16, 44);
            this.tlpTeslimDetay.Name = "tlpTeslimDetay";
            this.tlpTeslimDetay.RowCount = 2;
            this.tlpTeslimDetay.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTeslimDetay.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tlpTeslimDetay.Size = new System.Drawing.Size(938, 158);
            this.tlpTeslimDetay.TabIndex = 1;
            // 
            // txtTeslimDetayAciklama
            // 
            this.txtTeslimDetayAciklama.AnimateReadOnly = false;
            this.txtTeslimDetayAciklama.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtTeslimDetayAciklama.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.tlpTeslimDetay.SetColumnSpan(this.txtTeslimDetayAciklama, 6);
            this.txtTeslimDetayAciklama.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTeslimDetayAciklama.Depth = 0;
            this.txtTeslimDetayAciklama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTeslimDetayAciklama.HideSelection = true;
            this.txtTeslimDetayAciklama.Hint = "Öğrencinin Açıklaması";
            this.txtTeslimDetayAciklama.Location = new System.Drawing.Point(0, 3);
            this.txtTeslimDetayAciklama.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.txtTeslimDetayAciklama.MaxLength = 32767;
            this.txtTeslimDetayAciklama.MouseState = MaterialSkin.MouseState.OUT;
            this.txtTeslimDetayAciklama.Name = "txtTeslimDetayAciklama";
            this.txtTeslimDetayAciklama.PasswordChar = '\0';
            this.txtTeslimDetayAciklama.ReadOnly = true;
            this.txtTeslimDetayAciklama.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTeslimDetayAciklama.SelectedText = "";
            this.txtTeslimDetayAciklama.SelectionLength = 0;
            this.txtTeslimDetayAciklama.SelectionStart = 0;
            this.txtTeslimDetayAciklama.ShortcutsEnabled = true;
            this.txtTeslimDetayAciklama.Size = new System.Drawing.Size(938, 100);
            this.txtTeslimDetayAciklama.TabIndex = 0;
            this.txtTeslimDetayAciklama.TabStop = false;
            this.txtTeslimDetayAciklama.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtTeslimDetayAciklama.UseSystemPasswordChar = false;
            // 
            // btnPdfAc
            // 
            this.btnPdfAc.AutoSize = false;
            this.btnPdfAc.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPdfAc.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnPdfAc.Depth = 0;
            this.btnPdfAc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPdfAc.Enabled = false;
            this.btnPdfAc.HighEmphasis = true;
            this.btnPdfAc.Icon = null;
            this.btnPdfAc.Location = new System.Drawing.Point(0, 112);
            this.btnPdfAc.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.btnPdfAc.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnPdfAc.Name = "btnPdfAc";
            this.btnPdfAc.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnPdfAc.Size = new System.Drawing.Size(160, 46);
            this.btnPdfAc.TabIndex = 1;
            this.btnPdfAc.Text = "PDF Aç";
            this.btnPdfAc.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnPdfAc.UseAccentColor = false;
            this.btnPdfAc.UseVisualStyleBackColor = true;
            // 
            // btnPdfIndir
            // 
            this.btnPdfIndir.AutoSize = false;
            this.btnPdfIndir.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPdfIndir.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnPdfIndir.Depth = 0;
            this.btnPdfIndir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPdfIndir.Enabled = false;
            this.btnPdfIndir.HighEmphasis = true;
            this.btnPdfIndir.Icon = null;
            this.btnPdfIndir.Location = new System.Drawing.Point(168, 112);
            this.btnPdfIndir.Margin = new System.Windows.Forms.Padding(8, 6, 0, 0);
            this.btnPdfIndir.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnPdfIndir.Name = "btnPdfIndir";
            this.btnPdfIndir.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnPdfIndir.Size = new System.Drawing.Size(152, 46);
            this.btnPdfIndir.TabIndex = 2;
            this.btnPdfIndir.Text = "PDF İndir";
            this.btnPdfIndir.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnPdfIndir.UseAccentColor = false;
            this.btnPdfIndir.UseVisualStyleBackColor = true;
            // 
            // lblPuan
            // 
            this.lblPuan.Depth = 0;
            this.lblPuan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPuan.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPuan.Location = new System.Drawing.Point(551, 106);
            this.lblPuan.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(114, 52);
            this.lblPuan.TabIndex = 5;
            this.lblPuan.Text = "Puan (0-100)";
            this.lblPuan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudPuan
            // 
            this.nudPuan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudPuan.Enabled = false;
            this.nudPuan.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.nudPuan.Location = new System.Drawing.Point(671, 115);
            this.nudPuan.Name = "nudPuan";
            this.nudPuan.Size = new System.Drawing.Size(84, 34);
            this.nudPuan.TabIndex = 3;
            this.nudPuan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnPuanKaydet
            // 
            this.btnPuanKaydet.AutoSize = false;
            this.btnPuanKaydet.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPuanKaydet.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnPuanKaydet.Depth = 0;
            this.btnPuanKaydet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPuanKaydet.Enabled = false;
            this.btnPuanKaydet.HighEmphasis = true;
            this.btnPuanKaydet.Icon = null;
            this.btnPuanKaydet.Location = new System.Drawing.Point(766, 112);
            this.btnPuanKaydet.Margin = new System.Windows.Forms.Padding(8, 6, 0, 0);
            this.btnPuanKaydet.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnPuanKaydet.Name = "btnPuanKaydet";
            this.btnPuanKaydet.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnPuanKaydet.Size = new System.Drawing.Size(172, 46);
            this.btnPuanKaydet.TabIndex = 4;
            this.btnPuanKaydet.Text = "Puanı Kaydet";
            this.btnPuanKaydet.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnPuanKaydet.UseAccentColor = false;
            this.btnPuanKaydet.UseVisualStyleBackColor = true;
            // 
            // lblTeslimDetay
            // 
            this.lblTeslimDetay.Depth = 0;
            this.lblTeslimDetay.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTeslimDetay.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTeslimDetay.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblTeslimDetay.Location = new System.Drawing.Point(16, 12);
            this.lblTeslimDetay.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTeslimDetay.Name = "lblTeslimDetay";
            this.lblTeslimDetay.Size = new System.Drawing.Size(938, 32);
            this.lblTeslimDetay.TabIndex = 0;
            this.lblTeslimDetay.Text = "Teslim Detayı ve Puanlama";
            // 
            // chkPuansiz
            // 
            this.chkPuansiz.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkPuansiz.AutoSize = true;
            this.chkPuansiz.Depth = 0;
            this.chkPuansiz.Location = new System.Drawing.Point(734, 4);
            this.chkPuansiz.Margin = new System.Windows.Forms.Padding(0);
            this.chkPuansiz.MouseLocation = new System.Drawing.Point(-1, -1);
            this.chkPuansiz.MouseState = MaterialSkin.MouseState.HOVER;
            this.chkPuansiz.Name = "chkPuansiz";
            this.chkPuansiz.ReadOnly = false;
            this.chkPuansiz.Ripple = true;
            this.chkPuansiz.Size = new System.Drawing.Size(220, 37);
            this.chkPuansiz.TabIndex = 2;
            this.chkPuansiz.Text = "\tSadece puanlanmayanlar";
            this.chkPuansiz.UseVisualStyleBackColor = true;
            this.chkPuansiz.CheckedChanged += new System.EventHandler(this.HandleUngradedFilterChanged);
            // 
            // btnEtmeyenler
            // 
            this.btnEtmeyenler.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEtmeyenler.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEtmeyenler.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEtmeyenler.Depth = 0;
            this.btnEtmeyenler.HighEmphasis = true;
            this.btnEtmeyenler.Icon = null;
            this.btnEtmeyenler.Location = new System.Drawing.Point(785, 4);
            this.btnEtmeyenler.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEtmeyenler.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEtmeyenler.Name = "btnEtmeyenler";
            this.btnEtmeyenler.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEtmeyenler.Size = new System.Drawing.Size(169, 36);
            this.btnEtmeyenler.TabIndex = 2;
            this.btnEtmeyenler.Text = "Teslim Etmeyenler";
            this.btnEtmeyenler.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnEtmeyenler.UseAccentColor = false;
            this.btnEtmeyenler.UseVisualStyleBackColor = true;
            this.btnEtmeyenler.Click += new System.EventHandler(this.HandleShowMissingSubmissionsClick);
            // 
            // btnOgrenciler
            // 
            this.btnOgrenciler.AutoSize = false;
            this.btnOgrenciler.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOgrenciler.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnOgrenciler.Depth = 0;
            this.btnOgrenciler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOgrenciler.HighEmphasis = true;
            this.btnOgrenciler.Icon = null;
            this.btnOgrenciler.Location = new System.Drawing.Point(694, 6);
            this.btnOgrenciler.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnOgrenciler.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnOgrenciler.Name = "btnOgrenciler";
            this.btnOgrenciler.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnOgrenciler.Size = new System.Drawing.Size(142, 38);
            this.btnOgrenciler.TabIndex = 2;
            this.btnOgrenciler.Text = "Öğrenciler";
            this.btnOgrenciler.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnOgrenciler.UseAccentColor = false;
            this.btnOgrenciler.UseVisualStyleBackColor = true;
            this.btnOgrenciler.Click += new System.EventHandler(this.HandleOpenStudentsClick);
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
            // FormOgretmen
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1000, 740);
            this.Controls.Add(this.tlpAna);
            this.MinimumSize = new System.Drawing.Size(900, 660);
            this.Name = "FormOgretmen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ödev Takip - Öğretmen";
            this.tlpAna.ResumeLayout(false);
            this.tlpUst.ResumeLayout(false);
            this.tabOgretmen.ResumeLayout(false);
            this.tabOdevler.ResumeLayout(false);
            this.tlpOdevler.ResumeLayout(false);
            this.kartOdevListesi.ResumeLayout(false);
            this.kartOdevListesi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdevler)).EndInit();
            this.kartOdevDetay.ResumeLayout(false);
            this.tlpOdevDetay.ResumeLayout(false);
            this.tlpOdevButon.ResumeLayout(false);
            this.tabTeslimler.ResumeLayout(false);
            this.tlpTeslimler.ResumeLayout(false);
            this.kartTeslimListesi.ResumeLayout(false);
            this.kartTeslimListesi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTeslimler)).EndInit();
            this.kartTeslimDetay.ResumeLayout(false);
            this.tlpTeslimDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudPuan)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpAna;
        private System.Windows.Forms.TableLayoutPanel tlpUst;
        private MaterialSkin.Controls.MaterialLabel lblHosgeldin;
        private MaterialSkin.Controls.MaterialButton btnCikis;
        private MaterialSkin.Controls.MaterialTabSelector secSekmeler;
        private MaterialSkin.Controls.MaterialTabControl tabOgretmen;
        private System.Windows.Forms.TabPage tabOdevler;
        private System.Windows.Forms.TableLayoutPanel tlpOdevler;
        private MaterialSkin.Controls.MaterialCard kartOdevListesi;
        private MaterialSkin.Controls.MaterialLabel lblOdevListesi;
        private System.Windows.Forms.DataGridView dgvOdevler;
        private MaterialSkin.Controls.MaterialCard kartOdevDetay;
        private MaterialSkin.Controls.MaterialLabel lblOdevDetay;
        private System.Windows.Forms.TableLayoutPanel tlpOdevDetay;
        private MaterialSkin.Controls.MaterialTextBox2 txtOdevBaslik;
        private MaterialSkin.Controls.MaterialMultiLineTextBox2 txtOdevAciklama;
        private MaterialSkin.Controls.MaterialLabel lblBaslangic;
        private MaterialSkin.Controls.MaterialLabel lblBitis;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.TableLayoutPanel tlpOdevButon;
        private MaterialSkin.Controls.MaterialButton btnOdevEkle;
        private MaterialSkin.Controls.MaterialButton btnOdevGuncelle;
        private MaterialSkin.Controls.MaterialButton btnOdevSil;
        private MaterialSkin.Controls.MaterialButton btnTemizle;
        private System.Windows.Forms.TabPage tabTeslimler;
        private System.Windows.Forms.TableLayoutPanel tlpTeslimler;
        private MaterialSkin.Controls.MaterialCard kartTeslimListesi;
        private MaterialSkin.Controls.MaterialLabel lblTeslimListesi;
        private System.Windows.Forms.DataGridView dgvTeslimler;
        private MaterialSkin.Controls.MaterialCard kartTeslimDetay;
        private MaterialSkin.Controls.MaterialLabel lblTeslimDetay;
        private System.Windows.Forms.TableLayoutPanel tlpTeslimDetay;
        private MaterialSkin.Controls.MaterialMultiLineTextBox2 txtTeslimDetayAciklama;
        private MaterialSkin.Controls.MaterialButton btnPdfAc;
        private MaterialSkin.Controls.MaterialButton btnPdfIndir;
        private MaterialSkin.Controls.MaterialLabel lblPuan;
        private System.Windows.Forms.NumericUpDown nudPuan;
        private MaterialSkin.Controls.MaterialButton btnPuanKaydet;
        private MaterialSkin.Controls.MaterialCheckbox chkPuansiz;
        private MaterialSkin.Controls.MaterialButton btnEtmeyenler;
        private MaterialSkin.Controls.MaterialButton btnOgrenciler;
        private MaterialSkin.Controls.MaterialButton btnDil;
    }
}
