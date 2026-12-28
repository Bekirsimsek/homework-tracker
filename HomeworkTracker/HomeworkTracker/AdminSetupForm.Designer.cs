using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace HomeworkTracker
{
    partial class AdminSetupForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cardSetup = new MaterialCard();
            this.lblExplanation = new MaterialLabel();
            this.txtFullName = new MaterialTextBox2();
            this.txtUsername = new MaterialTextBox2();
            this.txtPassword = new MaterialTextBox2();
            this.txtConfirm = new MaterialTextBox2();
            this.btnCreate = new MaterialButton();
            this.btnCancel = new MaterialButton();
            this.cardSetup.SuspendLayout();
            this.SuspendLayout();
            this.cardSetup.Name = "cardSetup";
            this.cardSetup.Location = new Point(12, 76);
            this.cardSetup.Size = new Size(426, 378);
            this.cardSetup.TabIndex = 0;
            this.cardSetup.BackColor = Color.White;
            this.Controls.Add(this.cardSetup);
            this.lblExplanation.Name = "lblExplanation";
            this.lblExplanation.Location = new Point(16, 12);
            this.lblExplanation.Size = new Size(394, 44);
            this.lblExplanation.TabIndex = 1;
            this.lblExplanation.AutoSize = false;
            this.lblExplanation.FontType = MaterialSkin.MaterialSkinManager.fontType.Subtitle1;
            this.lblExplanation.Text = "Create the first administrator account on this computer.";
            this.cardSetup.Controls.Add(this.lblExplanation);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Location = new Point(16, 62);
            this.txtFullName.Size = new Size(394, 48);
            this.txtFullName.TabIndex = 2;
            this.txtFullName.MaxLength = 100;
            this.txtFullName.Hint = "Full Name";
            this.cardSetup.Controls.Add(this.txtFullName);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Location = new Point(16, 122);
            this.txtUsername.Size = new Size(394, 48);
            this.txtUsername.TabIndex = 3;
            this.txtUsername.MaxLength = 100;
            this.txtUsername.Hint = "Username";
            this.cardSetup.Controls.Add(this.txtUsername);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Location = new Point(16, 182);
            this.txtPassword.Size = new Size(394, 48);
            this.txtPassword.TabIndex = 4;
            this.txtPassword.MaxLength = 100;
            this.txtPassword.Hint = "Password (min. 12 characters)";
            this.txtPassword.UseSystemPasswordChar = true;
            this.cardSetup.Controls.Add(this.txtPassword);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Location = new Point(16, 242);
            this.txtConfirm.Size = new Size(394, 48);
            this.txtConfirm.TabIndex = 5;
            this.txtConfirm.MaxLength = 100;
            this.txtConfirm.Hint = "Confirm password";
            this.txtConfirm.UseSystemPasswordChar = true;
            this.cardSetup.Controls.Add(this.txtConfirm);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Location = new Point(16, 312);
            this.btnCreate.Size = new Size(252, 46);
            this.btnCreate.TabIndex = 6;
            this.btnCreate.AutoSize = false;
            this.btnCreate.Type = MaterialButton.MaterialButtonType.Contained;
            this.btnCreate.Text = "Create administrator";
            this.btnCreate.Click += new System.EventHandler(this.HandleCreateClick);
            this.cardSetup.Controls.Add(this.btnCreate);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Location = new Point(280, 312);
            this.btnCancel.Size = new Size(130, 46);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.AutoSize = false;
            this.btnCancel.Type = MaterialButton.MaterialButtonType.Outlined;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.cardSetup.Controls.Add(this.btnCancel);
            this.AcceptButton = this.btnCreate;
            this.CancelButton = this.btnCancel;
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(450, 468);
            this.MaximizeBox = false;
            this.Name = "AdminSetupForm";
            this.Sizable = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Administrator Setup";
            this.cardSetup.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private MaterialCard cardSetup;
        private MaterialLabel lblExplanation;
        private MaterialTextBox2 txtFullName;
        private MaterialTextBox2 txtUsername;
        private MaterialTextBox2 txtPassword;
        private MaterialTextBox2 txtConfirm;
        private MaterialButton btnCreate;
        private MaterialButton btnCancel;
    }
}
