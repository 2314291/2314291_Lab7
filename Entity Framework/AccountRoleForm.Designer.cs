namespace Entity_Framework
{
    partial class AccountRoleForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblAccount;
        private System.Windows.Forms.ListView lvRoles;
        private System.Windows.Forms.ColumnHeader colRoleId;
        private System.Windows.Forms.ColumnHeader colRoleName;
        private System.Windows.Forms.ColumnHeader colPath;
        private System.Windows.Forms.ColumnHeader colNotes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblAccount = new System.Windows.Forms.Label();
            this.lvRoles = new System.Windows.Forms.ListView();
            this.colRoleId = new System.Windows.Forms.ColumnHeader();
            this.colRoleName = new System.Windows.Forms.ColumnHeader();
            this.colPath = new System.Windows.Forms.ColumnHeader();
            this.colNotes = new System.Windows.Forms.ColumnHeader();

            // lblAccount
            this.lblAccount.AutoSize = true;
            this.lblAccount.Location = new System.Drawing.Point(12, 9);
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.Size = new System.Drawing.Size(140, 13);
            this.lblAccount.Text = "Roles of: (account name)";

            // lvRoles
            this.lvRoles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colRoleId,
                this.colRoleName,
                this.colPath,
                this.colNotes});
            this.lvRoles.FullRowSelect = true;
            this.lvRoles.GridLines = true;
            this.lvRoles.Location = new System.Drawing.Point(12, 35);
            this.lvRoles.Name = "lvRoles";
            this.lvRoles.Size = new System.Drawing.Size(560, 300);
            this.lvRoles.UseCompatibleStateImageBehavior = false;
            this.lvRoles.View = System.Windows.Forms.View.Details;

            this.colRoleId.Text = "ID";
            this.colRoleId.Width = 50;
            this.colRoleName.Text = "RoleName";
            this.colRoleName.Width = 200;
            this.colPath.Text = "Path";
            this.colPath.Width = 150;
            this.colNotes.Text = "Notes";
            this.colNotes.Width = 200;

            // Form
            this.ClientSize = new System.Drawing.Size(590, 350);
            this.Controls.Add(this.lblAccount);
            this.Controls.Add(this.lvRoles);
            this.Name = "AccountRoleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh sách vai trò";
            this.Load += new System.EventHandler(this.AccountRoleForm_Load);
        }
    }
}
