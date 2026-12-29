using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace HomeworkTracker
{
    partial class StudentManagementForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cardStudents = new MaterialCard();
            this.lblTitle = new MaterialLabel();
            this.lblSummary = new MaterialLabel();
            this.btnLanguage = new MaterialButton();
            this.txtSearch = new MaterialTextBox2();
            this.dgvStudents = new DataGridView();
            this.colStudentNumber = new DataGridViewTextBoxColumn();
            this.colFullName = new DataGridViewTextBoxColumn();
            this.colUsername = new DataGridViewTextBoxColumn();
            this.colClassCount = new DataGridViewTextBoxColumn();
            this.colStatus = new DataGridViewTextBoxColumn();
            this.cardStudents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();
            //
            // cardStudents
            //
            this.cardStudents.BackColor = Color.White;
            this.cardStudents.Location = new Point(16, 80);
            this.cardStudents.Name = "cardStudents";
            this.cardStudents.Size = new Size(728, 444);
            this.cardStudents.TabIndex = 0;
            this.cardStudents.Controls.Add(this.lblTitle);
            this.cardStudents.Controls.Add(this.lblSummary);
            this.cardStudents.Controls.Add(this.btnLanguage);
            this.cardStudents.Controls.Add(this.txtSearch);
            this.cardStudents.Controls.Add(this.dgvStudents);
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = false;
            this.lblTitle.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblTitle.Location = new Point(16, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(596, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Students Enrolled in My Classes";
            //
            // lblSummary
            //
            this.lblSummary.AutoSize = false;
            this.lblSummary.FontType = MaterialSkin.MaterialSkinManager.fontType.Body2;
            this.lblSummary.Location = new Point(16, 52);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new Size(270, 28);
            this.lblSummary.TabIndex = 1;
            this.lblSummary.Text = "Total students: 0";
            //
            // btnLanguage
            //
            this.btnLanguage.AutoSize = false;
            this.btnLanguage.Location = new Point(640, 12);
            this.btnLanguage.Name = "btnLanguage";
            this.btnLanguage.Size = new Size(72, 36);
            this.btnLanguage.TabIndex = 2;
            this.btnLanguage.Text = "EN";
            this.btnLanguage.Type = MaterialButton.MaterialButtonType.Outlined;
            this.btnLanguage.Click += new System.EventHandler(this.HandleLanguageButtonClick);
            //
            // txtSearch
            //
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Location = new Point(300, 50);
            this.txtSearch.Size = new Size(412, 48);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.MaxLength = 100;
            this.txtSearch.Hint = "Student no, name or username";
            this.txtSearch.TextChanged += new System.EventHandler(this.HandleSearchChanged);
            //
            // dgvStudents
            //
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.AllowUserToDeleteRows = false;
            this.dgvStudents.AllowUserToResizeRows = false;
            this.dgvStudents.AutoGenerateColumns = false;
            this.dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.BackgroundColor = Color.White;
            this.dgvStudents.BorderStyle = BorderStyle.None;
            this.dgvStudents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvStudents.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgvStudents.ColumnHeadersHeight = 36;
            this.dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvStudents.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                SelectionBackColor = Color.FromArgb(25, 118, 210),
                SelectionForeColor = Color.White
            };
            this.dgvStudents.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 10F),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.Black
            };
            this.dgvStudents.EnableHeadersVisualStyles = false;
            this.dgvStudents.GridColor = Color.Gainsboro;
            this.dgvStudents.Location = new Point(16, 106);
            this.dgvStudents.MultiSelect = false;
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.RowHeadersVisible = false;
            this.dgvStudents.RowTemplate.Height = 34;
            this.dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new Size(696, 322);
            this.dgvStudents.TabIndex = 4;
            this.dgvStudents.Columns.AddRange(new DataGridViewColumn[] {
                this.colStudentNumber, this.colFullName, this.colUsername, this.colClassCount, this.colStatus });
            this.dgvStudents.CellFormatting += new DataGridViewCellFormattingEventHandler(this.HandleStudentCellFormatting);
            //
            // colStudentNumber
            //
            this.colStudentNumber.Name = "colStudentNumber";
            this.colStudentNumber.DataPropertyName = "StudentNumber";
            this.colStudentNumber.HeaderText = "Student No.";
            this.colStudentNumber.FillWeight = 22F;
            this.colFullName.Name = "colFullName";
            this.colFullName.DataPropertyName = "FullName";
            this.colFullName.HeaderText = "Full Name";
            this.colFullName.FillWeight = 29F;
            //
            // colUsername
            //
            this.colUsername.Name = "colUsername";
            this.colUsername.DataPropertyName = "Username";
            this.colUsername.HeaderText = "Username";
            this.colUsername.FillWeight = 25F;
            //
            // colClassCount
            //
            this.colClassCount.Name = "colClassCount";
            this.colClassCount.DataPropertyName = "ClassCount";
            this.colClassCount.HeaderText = "Classes";
            this.colClassCount.FillWeight = 12F;
            //
            // colStatus
            //
            this.colStatus.Name = "colStatus";
            this.colStatus.DataPropertyName = "IsActive";
            this.colStatus.HeaderText = "Status";
            this.colStatus.FillWeight = 12F;
            //
            // StudentManagementForm
            //
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(760, 540);
            this.Controls.Add(this.cardStudents);
            this.MaximizeBox = false;
            this.Name = "StudentManagementForm";
            this.Sizable = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "My Students";
            this.cardStudents.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
        }

        private MaterialCard cardStudents;
        private MaterialLabel lblTitle;
        private MaterialLabel lblSummary;
        private MaterialButton btnLanguage;
        private MaterialTextBox2 txtSearch;
        private DataGridView dgvStudents;
        private DataGridViewTextBoxColumn colStudentNumber;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colUsername;
        private DataGridViewTextBoxColumn colClassCount;
        private DataGridViewTextBoxColumn colStatus;
    }
}
