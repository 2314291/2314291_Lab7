namespace Entity_Framework
{
    partial class UpdateAccountForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblAccountName;
        private System.Windows.Forms.TextBox txtAccountName;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblRoles;
        private System.Windows.Forms.CheckedListBox clbRoles;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblAccountName = new System.Windows.Forms.Label();
            this.txtAccountName = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblRoles = new System.Windows.Forms.Label();
            this.clbRoles = new System.Windows.Forms.CheckedListBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            // 
            // Labels and controls positions
            // 
            this.lblAccountName.Text = "Account Name:";
            this.lblAccountName.Location = new System.Drawing.Point(12, 15);

            this.txtAccountName.Location = new System.Drawing.Point(120, 12);
            this.txtAccountName.Size = new System.Drawing.Size(300, 22);

            this.lblPassword.Text = "Password:";
            this.lblPassword.Location = new System.Drawing.Point(12, 50);

            this.txtPassword.Location = new System.Drawing.Point(120, 47);
            this.txtPassword.Size = new System.Drawing.Size(300, 22);

            this.lblFullName.Text = "Full Name:";
            this.lblFullName.Location = new System.Drawing.Point(12, 85);

            this.txtFullName.Location = new System.Drawing.Point(120, 82);
            this.txtFullName.Size = new System.Drawing.Size(300, 22);

            this.lblEmail.Text = "Email:";
            this.lblEmail.Location = new System.Drawing.Point(12, 120);

            this.txtEmail.Location = new System.Drawing.Point(120, 117);
            this.txtEmail.Size = new System.Drawing.Size(300, 22);

            this.lblPhone.Text = "Phone:";
            this.lblPhone.Location = new System.Drawing.Point(12, 155);

            this.txtPhone.Location = new System.Drawing.Point(120, 152);
            this.txtPhone.Size = new System.Drawing.Size(300, 22);

            this.lblRoles.Text = "Roles:";
            this.lblRoles.Location = new System.Drawing.Point(12, 190);

            this.clbRoles.Location = new System.Drawing.Point(120, 187);
            this.clbRoles.Size = new System.Drawing.Size(300, 140);

            this.btnSave.Text = "Lưu";
            this.btnSave.Location = new System.Drawing.Point(120, 340);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Text = "Hủy";
            this.btnCancel.Location = new System.Drawing.Point(240, 340);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // 
            // Form
            // 
            this.ClientSize = new System.Drawing.Size(450, 390);
            this.Controls.Add(this.lblAccountName);
            this.Controls.Add(this.txtAccountName);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblRoles);
            this.Controls.Add(this.clbRoles);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "UpdateAccountForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm / Sửa tài khoản";
            this.Load += new System.EventHandler(this.UpdateAccountForm_Load);
        }
    }
}
