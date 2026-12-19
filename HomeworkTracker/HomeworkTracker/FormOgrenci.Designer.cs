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
            this.tlpAna = new System.Windows.Forms.TableLayoutPanel();
            this.grpAktifOdevler = new System.Windows.Forms.GroupBox();
            this.grpSuresiDolanOdevler = new System.Windows.Forms.GroupBox();
            this.grpOdevTeslim = new System.Windows.Forms.GroupBox();
            this.dgvAktifOdevler = new System.Windows.Forms.DataGridView();
            this.dgvSuresiDolanOdevler = new System.Windows.Forms.DataGridView();
            this.tlpTeslim = new System.Windows.Forms.TableLayoutPanel();
            this.lblPdf = new System.Windows.Forms.Label();
            this.txtPdfYolu = new System.Windows.Forms.TextBox();
            this.btnDosyaSec = new System.Windows.Forms.Button();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtTeslimAciklamasi = new System.Windows.Forms.TextBox();
            this.btnOdevYukle = new System.Windows.Forms.Button();
            this.ofdPdf = new System.Windows.Forms.OpenFileDialog();
            this.tlpAna.SuspendLayout();
            this.grpAktifOdevler.SuspendLayout();
            this.grpSuresiDolanOdevler.SuspendLayout();
            this.grpOdevTeslim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAktifOdevler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuresiDolanOdevler)).BeginInit();
            this.tlpTeslim.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpAna
            // 
            this.tlpAna.ColumnCount = 1;
            this.tlpAna.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAna.Controls.Add(this.grpAktifOdevler, 0, 0);
            this.tlpAna.Controls.Add(this.grpSuresiDolanOdevler, 0, 1);
            this.tlpAna.Controls.Add(this.grpOdevTeslim, 0, 2);
            this.tlpAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAna.Location = new System.Drawing.Point(0, 0);
            this.tlpAna.Name = "tlpAna";
            this.tlpAna.RowCount = 3;
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpAna.Size = new System.Drawing.Size(1082, 673);
            this.tlpAna.TabIndex = 0;
            // 
            // grpAktifOdevler
            // 
            this.grpAktifOdevler.Controls.Add(this.dgvAktifOdevler);
            this.grpAktifOdevler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAktifOdevler.Location = new System.Drawing.Point(3, 3);
            this.grpAktifOdevler.Name = "grpAktifOdevler";
            this.grpAktifOdevler.Size = new System.Drawing.Size(1076, 229);
            this.grpAktifOdevler.TabIndex = 0;
            this.grpAktifOdevler.TabStop = false;
            this.grpAktifOdevler.Text = "Active Assignments";
            // 
            // grpSuresiDolanOdevler
            // 
            this.grpSuresiDolanOdevler.Controls.Add(this.dgvSuresiDolanOdevler);
            this.grpSuresiDolanOdevler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSuresiDolanOdevler.Location = new System.Drawing.Point(3, 238);
            this.grpSuresiDolanOdevler.Name = "grpSuresiDolanOdevler";
            this.grpSuresiDolanOdevler.Size = new System.Drawing.Size(1076, 229);
            this.grpSuresiDolanOdevler.TabIndex = 1;
            this.grpSuresiDolanOdevler.TabStop = false;
            this.grpSuresiDolanOdevler.Text = "Expired Assignments";
            // 
            // grpOdevTeslim
            // 
            this.grpOdevTeslim.Controls.Add(this.tlpTeslim);
            this.grpOdevTeslim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpOdevTeslim.Location = new System.Drawing.Point(3, 473);
            this.grpOdevTeslim.Name = "grpOdevTeslim";
            this.grpOdevTeslim.Size = new System.Drawing.Size(1076, 197);
            this.grpOdevTeslim.TabIndex = 2;
            this.grpOdevTeslim.TabStop = false;
            this.grpOdevTeslim.Text = "Assignment Submission";
            // 
            // dgvAktifOdevler
            // 
            this.dgvAktifOdevler.AllowUserToAddRows = false;
            this.dgvAktifOdevler.AllowUserToDeleteRows = false;
            this.dgvAktifOdevler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAktifOdevler.BackgroundColor = System.Drawing.Color.White;
            this.dgvAktifOdevler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAktifOdevler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAktifOdevler.Location = new System.Drawing.Point(3, 19);
            this.dgvAktifOdevler.MultiSelect = false;
            this.dgvAktifOdevler.Name = "dgvAktifOdevler";
            this.dgvAktifOdevler.ReadOnly = true;
            this.dgvAktifOdevler.RowHeadersVisible = false;
            this.dgvAktifOdevler.RowHeadersWidth = 51;
            this.dgvAktifOdevler.RowTemplate.Height = 24;
            this.dgvAktifOdevler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAktifOdevler.Size = new System.Drawing.Size(1070, 207);
            this.dgvAktifOdevler.TabIndex = 0;
            // 
            // dgvSuresiDolanOdevler
            // 
            this.dgvSuresiDolanOdevler.AllowUserToAddRows = false;
            this.dgvSuresiDolanOdevler.AllowUserToDeleteRows = false;
            this.dgvSuresiDolanOdevler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuresiDolanOdevler.BackgroundColor = System.Drawing.Color.White;
            this.dgvSuresiDolanOdevler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSuresiDolanOdevler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSuresiDolanOdevler.Location = new System.Drawing.Point(3, 19);
            this.dgvSuresiDolanOdevler.MultiSelect = false;
            this.dgvSuresiDolanOdevler.Name = "dgvSuresiDolanOdevler";
            this.dgvSuresiDolanOdevler.ReadOnly = true;
            this.dgvSuresiDolanOdevler.RowHeadersVisible = false;
            this.dgvSuresiDolanOdevler.RowHeadersWidth = 51;
            this.dgvSuresiDolanOdevler.RowTemplate.Height = 24;
            this.dgvSuresiDolanOdevler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuresiDolanOdevler.Size = new System.Drawing.Size(1070, 207);
            this.dgvSuresiDolanOdevler.TabIndex = 0;
            // 
            // tlpTeslim
            // 
            this.tlpTeslim.ColumnCount = 3;
            this.tlpTeslim.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpTeslim.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpTeslim.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpTeslim.Controls.Add(this.lblPdf, 0, 0);
            this.tlpTeslim.Controls.Add(this.txtPdfYolu, 1, 0);
            this.tlpTeslim.Controls.Add(this.btnDosyaSec, 2, 0);
            this.tlpTeslim.Controls.Add(this.lblAciklama, 0, 1);
            this.tlpTeslim.Controls.Add(this.txtTeslimAciklamasi, 1, 1);
            this.tlpTeslim.Controls.Add(this.btnOdevYukle, 2, 2);
            this.tlpTeslim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTeslim.Location = new System.Drawing.Point(3, 19);
            this.tlpTeslim.Name = "tlpTeslim";
            this.tlpTeslim.RowCount = 3;
            this.tlpTeslim.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpTeslim.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTeslim.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpTeslim.Size = new System.Drawing.Size(1070, 175);
            this.tlpTeslim.TabIndex = 0;
            // 
            // lblPdf
            // 
            this.lblPdf.AutoSize = true;
            this.lblPdf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPdf.Location = new System.Drawing.Point(3, 0);
            this.lblPdf.Name = "lblPdf";
            this.lblPdf.Size = new System.Drawing.Size(208, 35);
            this.lblPdf.TabIndex = 0;
            this.lblPdf.Text = "PDF File:";
            this.lblPdf.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            
            // 
            // txtPdfYolu
            // 
            this.txtPdfYolu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPdfYolu.Location = new System.Drawing.Point(217, 3);
            this.txtPdfYolu.Name = "txtPdfYolu";
            this.txtPdfYolu.ReadOnly = true;
            this.txtPdfYolu.Size = new System.Drawing.Size(636, 23);
            this.txtPdfYolu.TabIndex = 1;
            // 
            // btnDosyaSec
            // 
            this.btnDosyaSec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDosyaSec.Location = new System.Drawing.Point(859, 3);
            this.btnDosyaSec.Name = "btnDosyaSec";
            this.btnDosyaSec.Size = new System.Drawing.Size(208, 29);
            this.btnDosyaSec.TabIndex = 2;
            this.btnDosyaSec.Text = "Browse PDF";
            this.btnDosyaSec.UseVisualStyleBackColor = true;
            this.btnDosyaSec.Click += new System.EventHandler(this.btnDosyaSec_Click);
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAciklama.Location = new System.Drawing.Point(3, 35);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(208, 105);
            this.lblAciklama.TabIndex = 3;
            this.lblAciklama.Text = "Submission Description:";
            this.lblAciklama.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTeslimAciklamasi
            // 
            this.tlpTeslim.SetColumnSpan(this.txtTeslimAciklamasi, 2);
            this.txtTeslimAciklamasi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTeslimAciklamasi.Location = new System.Drawing.Point(217, 38);
            this.txtTeslimAciklamasi.Multiline = true;
            this.txtTeslimAciklamasi.Name = "txtTeslimAciklamasi";
            this.txtTeslimAciklamasi.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTeslimAciklamasi.Size = new System.Drawing.Size(850, 99);
            this.txtTeslimAciklamasi.TabIndex = 4;
            // 
            // btnOdevYukle
            // 
            this.btnOdevYukle.BackColor = System.Drawing.Color.SteelBlue;
            this.btnOdevYukle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOdevYukle.Enabled = false;
            this.btnOdevYukle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdevYukle.ForeColor = System.Drawing.Color.White;
            this.btnOdevYukle.Location = new System.Drawing.Point(859, 143);
            this.btnOdevYukle.Name = "btnOdevYukle";
            this.btnOdevYukle.Size = new System.Drawing.Size(208, 29);
            this.btnOdevYukle.TabIndex = 5;
            this.btnOdevYukle.Text = "Submit Assignment";
            this.btnOdevYukle.UseVisualStyleBackColor = false;
            // 
            // ofdPdf
            // 
            this.ofdPdf.FileName = "openFileDialog1";
            this.ofdPdf.Filter = "PDF Files (*.pdf)\\|*.pdf";
            this.ofdPdf.Title = "Select Assignment PDF";
            // 
            // FormOgrenci
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1082, 673);
            this.Controls.Add(this.tlpAna);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.MinimumSize = new System.Drawing.Size(900, 650);
            this.Name = "FormOgrenci";
            this.Text = "FormOgrenci";
            this.tlpAna.ResumeLayout(false);
            this.grpAktifOdevler.ResumeLayout(false);
            this.grpSuresiDolanOdevler.ResumeLayout(false);
            this.grpOdevTeslim.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAktifOdevler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuresiDolanOdevler)).EndInit();
            this.tlpTeslim.ResumeLayout(false);
            this.tlpTeslim.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpAna;
        private System.Windows.Forms.GroupBox grpAktifOdevler;
        private System.Windows.Forms.GroupBox grpSuresiDolanOdevler;
        private System.Windows.Forms.GroupBox grpOdevTeslim;
        private System.Windows.Forms.DataGridView dgvAktifOdevler;
        private System.Windows.Forms.DataGridView dgvSuresiDolanOdevler;
        private System.Windows.Forms.TableLayoutPanel tlpTeslim;
        private System.Windows.Forms.Label lblPdf;
        private System.Windows.Forms.TextBox txtPdfYolu;
        private System.Windows.Forms.Button btnDosyaSec;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtTeslimAciklamasi;
        private System.Windows.Forms.Button btnOdevYukle;
        private System.Windows.Forms.OpenFileDialog ofdPdf;
    }
}