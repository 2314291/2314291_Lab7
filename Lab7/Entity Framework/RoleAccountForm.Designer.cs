namespace Entity_Framework
{
    partial class RoleAccountForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtRole = new System.Windows.Forms.TextBox();
            this.lvRoleAccount = new System.Windows.Forms.ListView();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Role";
            // 
            // txtRole
            // 
            this.txtRole.Location = new System.Drawing.Point(83, 13);
            this.txtRole.Name = "txtRole";
            this.txtRole.ReadOnly = true;
            this.txtRole.Size = new System.Drawing.Size(162, 22);
            this.txtRole.TabIndex = 1;
            // 
            // lvRoleAccount
            // 
            this.lvRoleAccount.FullRowSelect = true;
            this.lvRoleAccount.GridLines = true;
            this.lvRoleAccount.HideSelection = false;
            this.lvRoleAccount.Location = new System.Drawing.Point(16, 41);
            this.lvRoleAccount.MultiSelect = false;
            this.lvRoleAccount.Name = "lvRoleAccount";
            this.lvRoleAccount.Size = new System.Drawing.Size(772, 235);
            this.lvRoleAccount.TabIndex = 2;
            this.lvRoleAccount.UseCompatibleStateImageBehavior = false;
            this.lvRoleAccount.View = System.Windows.Forms.View.Details;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(701, 283);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(86, 39);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Thoát";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // RoleAccountForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 334);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lvRoleAccount);
            this.Controls.Add(this.txtRole);
            this.Controls.Add(this.label1);
            this.Name = "RoleAccountForm";
            this.Text = "RoleAccount";
            this.Load += new System.EventHandler(this.RoleAccountForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRole;
        private System.Windows.Forms.ListView lvRoleAccount;
        private System.Windows.Forms.Button btnExit;
    }
}