namespace Entity_Framework
{
    partial class AccountForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListView lvAccount;
        private System.Windows.Forms.ColumnHeader colAccountName;
        private System.Windows.Forms.ColumnHeader colPassword;
        private System.Windows.Forms.ColumnHeader colFullName;
        private System.Windows.Forms.ColumnHeader colEmail;
        private System.Windows.Forms.ColumnHeader colPhone;
        private System.Windows.Forms.ColumnHeader colRoles;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboRoleFilter;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.ContextMenuStrip ctxMenuAccount;
        private System.Windows.Forms.ToolStripMenuItem mnuViewRoles;
        private System.Windows.Forms.ToolStripMenuItem mnuDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lvAccount = new System.Windows.Forms.ListView();
            this.colAccountName = new System.Windows.Forms.ColumnHeader();
            this.colPassword = new System.Windows.Forms.ColumnHeader();
            this.colFullName = new System.Windows.Forms.ColumnHeader();
            this.colEmail = new System.Windows.Forms.ColumnHeader();
            this.colPhone = new System.Windows.Forms.ColumnHeader();
            this.colRoles = new System.Windows.Forms.ColumnHeader();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboRoleFilter = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.ctxMenuAccount = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuViewRoles = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDelete = new System.Windows.Forms.ToolStripMenuItem();

            // 
            // lvAccount
            // 
            this.lvAccount.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colAccountName,
                this.colPassword,
                this.colFullName,
                this.colEmail,
                this.colPhone,
                this.colRoles});
            this.lvAccount.FullRowSelect = true;
            this.lvAccount.GridLines = true;
            this.lvAccount.HideSelection = false;
            this.lvAccount.Location = new System.Drawing.Point(12, 48);
            this.lvAccount.MultiSelect = false;
            this.lvAccount.Name = "lvAccount";
            this.lvAccount.Size = new System.Drawing.Size(760, 360);
            this.lvAccount.TabIndex = 0;
            this.lvAccount.UseCompatibleStateImageBehavior = false;
            this.lvAccount.View = System.Windows.Forms.View.Details;
            this.lvAccount.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lvAccount_MouseClick);

            // columns
            this.colAccountName.Text = "AccountName";
            this.colAccountName.Width = 120;
            this.colPassword.Text = "Password";
            this.colPassword.Width = 100;
            this.colFullName.Text = "FullName";
            this.colFullName.Width = 150;
            this.colEmail.Text = "Email";
            this.colEmail.Width = 150;
            this.colPhone.Text = "Phone";
            this.colPhone.Width = 100;
            this.colRoles.Text = "Roles";
            this.colRoles.Width = 180;

            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(12, 15);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(220, 22);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            // 
            // cboRoleFilter
            // 
            this.cboRoleFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRoleFilter.Location = new System.Drawing.Point(240, 14);
            this.cboRoleFilter.Name = "cboRoleFilter";
            this.cboRoleFilter.Size = new System.Drawing.Size(180, 24);
            this.cboRoleFilter.TabIndex = 2;
            this.cboRoleFilter.SelectedIndexChanged += new System.EventHandler(this.cboRoleFilter_SelectedIndexChanged);

            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(780, 48);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 30);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(780, 90);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 30);
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Text = "Sửa";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(780, 132);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // 
            // btnResetPassword
            // 
            this.btnResetPassword.Location = new System.Drawing.Point(780, 174);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(100, 30);
            this.btnResetPassword.TabIndex = 6;
            this.btnResetPassword.Text = "Reset Pass";
            this.btnResetPassword.UseVisualStyleBackColor = true;
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);

            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(12, 418);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(130, 13);
            this.lblCount.TabIndex = 7;
            this.lblCount.Text = "Số lượng tài khoản: 0";

            // 
            // ctxMenuAccount
            // 
            this.ctxMenuAccount.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuViewRoles,
                this.mnuDelete});
            this.ctxMenuAccount.Name = "ctxMenuAccount";
            this.ctxMenuAccount.Size = new System.Drawing.Size(181, 70);

            // 
            // mnuViewRoles
            // 
            this.mnuViewRoles.Name = "mnuViewRoles";
            this.mnuViewRoles.Size = new System.Drawing.Size(180, 22);
            this.mnuViewRoles.Text = "Xem vai trò";
            this.mnuViewRoles.Click += new System.EventHandler(this.mnuViewRoles_Click);

            // 
            // mnuDelete
            // 
            this.mnuDelete.Name = "mnuDelete";
            this.mnuDelete.Size = new System.Drawing.Size(180, 22);
            this.mnuDelete.Text = "Vô hiệu hóa tài khoản";
            this.mnuDelete.Click += new System.EventHandler(this.mnuDelete_Click);

            // 
            // AccountForm
            // 
            this.ClientSize = new System.Drawing.Size(900, 450);
            this.Controls.Add(this.lvAccount);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.cboRoleFilter);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnResetPassword);
            this.Controls.Add(this.lblCount);
            this.Name = "AccountForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý tài khoản";
            this.Load += new System.EventHandler(this.AccountForm_Load);
        }
    }
}
