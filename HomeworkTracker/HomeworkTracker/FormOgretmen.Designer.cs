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
            this.tlpOdevler = new System.Windows.Forms.TableLayoutPanel();
            this.grpOdevListesi = new System.Windows.Forms.GroupBox();
            this.grpOdevDuzenle = new System.Windows.Forms.GroupBox();
            this.dgvOdevler = new System.Windows.Forms.DataGridView();
            this.tabOgretmen = new System.Windows.Forms.TabControl();
            this.tabOdevler = new System.Windows.Forms.TabPage();
            this.tabTeslimler = new System.Windows.Forms.TabPage();
            this.tlpOdevDetay = new System.Windows.Forms.TableLayoutPanel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.txtOdevBaslik = new System.Windows.Forms.TextBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtOdevAciklama = new System.Windows.Forms.TextBox();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.lblBitis = new System.Windows.Forms.Label();
            this.btnOdevEkle = new System.Windows.Forms.Button();
            this.btnOdevGuncelle = new System.Windows.Forms.Button();
            this.btnOdevSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.tlpOdevler.SuspendLayout();
            this.grpOdevListesi.SuspendLayout();
            this.grpOdevDuzenle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdevler)).BeginInit();
            this.tabOgretmen.SuspendLayout();
            this.tabOdevler.SuspendLayout();
            this.tlpOdevDetay.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpOdevler
            // 
            this.tlpOdevler.ColumnCount = 1;
            this.tlpOdevler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOdevler.Controls.Add(this.grpOdevListesi, 0, 0);
            this.tlpOdevler.Controls.Add(this.grpOdevDuzenle, 0, 1);
            this.tlpOdevler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOdevler.Location = new System.Drawing.Point(3, 3);
            this.tlpOdevler.Name = "tlpOdevler";
            this.tlpOdevler.RowCount = 2;
            this.tlpOdevler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpOdevler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpOdevler.Size = new System.Drawing.Size(1068, 638);
            this.tlpOdevler.TabIndex = 0;
            // 
            // grpOdevListesi
            // 
            this.grpOdevListesi.Controls.Add(this.dgvOdevler);
            this.grpOdevListesi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpOdevListesi.Location = new System.Drawing.Point(3, 3);
            this.grpOdevListesi.Name = "grpOdevListesi";
            this.grpOdevListesi.Size = new System.Drawing.Size(1062, 344);
            this.grpOdevListesi.TabIndex = 0;
            this.grpOdevListesi.TabStop = false;
            this.grpOdevListesi.Text = "Assignment List";
            // 
            // grpOdevDuzenle
            // 
            this.grpOdevDuzenle.Controls.Add(this.tlpOdevDetay);
            this.grpOdevDuzenle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpOdevDuzenle.Location = new System.Drawing.Point(3, 353);
            this.grpOdevDuzenle.Name = "grpOdevDuzenle";
            this.grpOdevDuzenle.Size = new System.Drawing.Size(1062, 282);
            this.grpOdevDuzenle.TabIndex = 1;
            this.grpOdevDuzenle.TabStop = false;
            this.grpOdevDuzenle.Text = "Assignment Details";
            // 
            // dgvOdevler
            // 
            this.dgvOdevler.AllowUserToAddRows = false;
            this.dgvOdevler.AllowUserToDeleteRows = false;
            this.dgvOdevler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOdevler.BackgroundColor = System.Drawing.Color.White;
            this.dgvOdevler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOdevler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOdevler.Location = new System.Drawing.Point(3, 18);
            this.dgvOdevler.MultiSelect = false;
            this.dgvOdevler.Name = "dgvOdevler";
            this.dgvOdevler.ReadOnly = true;
            this.dgvOdevler.RowHeadersVisible = false;
            this.dgvOdevler.RowHeadersWidth = 51;
            this.dgvOdevler.RowTemplate.Height = 24;
            this.dgvOdevler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOdevler.Size = new System.Drawing.Size(1056, 323);
            this.dgvOdevler.TabIndex = 1;
            // 
            // tabOgretmen
            // 
            this.tabOgretmen.Controls.Add(this.tabOdevler);
            this.tabOgretmen.Controls.Add(this.tabTeslimler);
            this.tabOgretmen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabOgretmen.Location = new System.Drawing.Point(0, 0);
            this.tabOgretmen.Name = "tabOgretmen";
            this.tabOgretmen.SelectedIndex = 0;
            this.tabOgretmen.Size = new System.Drawing.Size(1082, 673);
            this.tabOgretmen.TabIndex = 1;
            // 
            // tabOdevler
            // 
            this.tabOdevler.Controls.Add(this.tlpOdevler);
            this.tabOdevler.Location = new System.Drawing.Point(4, 25);
            this.tabOdevler.Name = "tabOdevler";
            this.tabOdevler.Padding = new System.Windows.Forms.Padding(3);
            this.tabOdevler.Size = new System.Drawing.Size(1074, 644);
            this.tabOdevler.TabIndex = 0;
            this.tabOdevler.Text = "Assignments";
            this.tabOdevler.UseVisualStyleBackColor = true;
            // 
            // tabTeslimler
            // 
            this.tabTeslimler.Location = new System.Drawing.Point(4, 25);
            this.tabTeslimler.Name = "tabTeslimler";
            this.tabTeslimler.Padding = new System.Windows.Forms.Padding(3);
            this.tabTeslimler.Size = new System.Drawing.Size(792, 421);
            this.tabTeslimler.TabIndex = 1;
            this.tabTeslimler.Text = "Student Submissions";
            this.tabTeslimler.UseVisualStyleBackColor = true;
            // 
            // tlpOdevDetay
            // 
            this.tlpOdevDetay.ColumnCount = 4;
            this.tlpOdevDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlpOdevDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpOdevDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlpOdevDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpOdevDetay.Controls.Add(this.lblBaslik, 0, 0);
            this.tlpOdevDetay.Controls.Add(this.txtOdevBaslik, 1, 0);
            this.tlpOdevDetay.Controls.Add(this.lblAciklama, 0, 1);
            this.tlpOdevDetay.Controls.Add(this.txtOdevAciklama, 1, 1);
            this.tlpOdevDetay.Controls.Add(this.lblBaslangic, 0, 2);
            this.tlpOdevDetay.Controls.Add(this.dtpBaslangic, 1, 2);
            this.tlpOdevDetay.Controls.Add(this.dtpBitis, 3, 2);
            this.tlpOdevDetay.Controls.Add(this.lblBitis, 2, 2);
            this.tlpOdevDetay.Controls.Add(this.btnOdevEkle, 0, 3);
            this.tlpOdevDetay.Controls.Add(this.btnOdevGuncelle, 1, 3);
            this.tlpOdevDetay.Controls.Add(this.btnOdevSil, 2, 3);
            this.tlpOdevDetay.Controls.Add(this.btnTemizle, 3, 3);
            this.tlpOdevDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOdevDetay.Location = new System.Drawing.Point(3, 18);
            this.tlpOdevDetay.Name = "tlpOdevDetay";
            this.tlpOdevDetay.RowCount = 4;
            this.tlpOdevDetay.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpOdevDetay.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOdevDetay.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpOdevDetay.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpOdevDetay.Size = new System.Drawing.Size(1056, 261);
            this.tlpOdevDetay.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBaslik.Location = new System.Drawing.Point(3, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(184, 35);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Title:";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtOdevBaslik
            // 
            this.tlpOdevDetay.SetColumnSpan(this.txtOdevBaslik, 3);
            this.txtOdevBaslik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOdevBaslik.Location = new System.Drawing.Point(193, 3);
            this.txtOdevBaslik.Name = "txtOdevBaslik";
            this.txtOdevBaslik.Size = new System.Drawing.Size(860, 22);
            this.txtOdevBaslik.TabIndex = 1;
            // 
            // lblAciklama
            // 
            this.lblAciklama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAciklama.Location = new System.Drawing.Point(3, 35);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(184, 151);
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Text = "Description:";
            this.lblAciklama.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtOdevAciklama
            // 
            this.tlpOdevDetay.SetColumnSpan(this.txtOdevAciklama, 3);
            this.txtOdevAciklama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOdevAciklama.Location = new System.Drawing.Point(193, 38);
            this.txtOdevAciklama.Multiline = true;
            this.txtOdevAciklama.Name = "txtOdevAciklama";
            this.txtOdevAciklama.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOdevAciklama.Size = new System.Drawing.Size(860, 145);
            this.txtOdevAciklama.TabIndex = 3;
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBaslangic.Location = new System.Drawing.Point(3, 186);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(184, 35);
            this.lblBaslangic.TabIndex = 4;
            this.lblBaslangic.Text = "Start Date:";
            this.lblBaslangic.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpBaslangic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBaslangic.Location = new System.Drawing.Point(193, 189);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(331, 22);
            this.dtpBaslangic.TabIndex = 5;
            // 
            // dtpBitis
            // 
            this.dtpBitis.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpBitis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBitis.Location = new System.Drawing.Point(720, 189);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(333, 22);
            this.dtpBitis.TabIndex = 6;
            // 
            // lblBitis
            // 
            this.lblBitis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBitis.Location = new System.Drawing.Point(530, 186);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(184, 35);
            this.lblBitis.TabIndex = 7;
            this.lblBitis.Text = "Due Date:";
            this.lblBitis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnOdevEkle
            // 
            this.btnOdevEkle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOdevEkle.Location = new System.Drawing.Point(3, 224);
            this.btnOdevEkle.Name = "btnOdevEkle";
            this.btnOdevEkle.Size = new System.Drawing.Size(184, 34);
            this.btnOdevEkle.TabIndex = 8;
            this.btnOdevEkle.Text = "Create Assignment";
            this.btnOdevEkle.UseVisualStyleBackColor = true;
            // 
            // btnOdevGuncelle
            // 
            this.btnOdevGuncelle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOdevGuncelle.Enabled = false;
            this.btnOdevGuncelle.Location = new System.Drawing.Point(193, 224);
            this.btnOdevGuncelle.Name = "btnOdevGuncelle";
            this.btnOdevGuncelle.Size = new System.Drawing.Size(331, 34);
            this.btnOdevGuncelle.TabIndex = 9;
            this.btnOdevGuncelle.Text = "Update Assignment";
            this.btnOdevGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnOdevSil
            // 
            this.btnOdevSil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOdevSil.Enabled = false;
            this.btnOdevSil.Location = new System.Drawing.Point(530, 224);
            this.btnOdevSil.Name = "btnOdevSil";
            this.btnOdevSil.Size = new System.Drawing.Size(184, 34);
            this.btnOdevSil.TabIndex = 10;
            this.btnOdevSil.Text = "Delete Assignment";
            this.btnOdevSil.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            this.btnTemizle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTemizle.Location = new System.Drawing.Point(720, 224);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(333, 34);
            this.btnTemizle.TabIndex = 11;
            this.btnTemizle.Text = "Clear";
            this.btnTemizle.UseVisualStyleBackColor = true;
            // 
            // FormOgretmen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1082, 673);
            this.Controls.Add(this.tabOgretmen);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "FormOgretmen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Teacher Dashboard";
            this.tlpOdevler.ResumeLayout(false);
            this.grpOdevListesi.ResumeLayout(false);
            this.grpOdevDuzenle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdevler)).EndInit();
            this.tabOgretmen.ResumeLayout(false);
            this.tabOdevler.ResumeLayout(false);
            this.tlpOdevDetay.ResumeLayout(false);
            this.tlpOdevDetay.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpOdevler;
        private System.Windows.Forms.GroupBox grpOdevListesi;
        private System.Windows.Forms.GroupBox grpOdevDuzenle;
        private System.Windows.Forms.DataGridView dgvOdevler;
        private System.Windows.Forms.TabControl tabOgretmen;
        private System.Windows.Forms.TabPage tabOdevler;
        private System.Windows.Forms.TabPage tabTeslimler;
        private System.Windows.Forms.TableLayoutPanel tlpOdevDetay;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TextBox txtOdevBaslik;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtOdevAciklama;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.Button btnOdevEkle;
        private System.Windows.Forms.Button btnOdevGuncelle;
        private System.Windows.Forms.Button btnOdevSil;
        private System.Windows.Forms.Button btnTemizle;
    }
}