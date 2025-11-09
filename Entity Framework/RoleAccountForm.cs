using Entity_Framework.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace Entity_Framework
{
    public partial class RoleAccountForm : Form
    {
        private int _id; // RoleID
        private RestaurantContext _dbContext;

        public RoleAccountForm(int id)
        {
            InitializeComponent();
            _id = id;
            _dbContext = new RestaurantContext();
        }

        private void RoleAccountForm_Load(object sender, EventArgs e)
        {
            lvSetUpColumns();
            LoadAccountsForRole();
        }

        private void lvSetUpColumns()
        {
            lvRoleAccount.Columns.Clear();
            this.lvRoleAccount.Columns.Add("Account Name", 120);
            this.lvRoleAccount.Columns.Add("Full Name", 150);
            this.lvRoleAccount.Columns.Add("Email", 200);
            this.lvRoleAccount.Columns.Add("Phone", 120);
            this.lvRoleAccount.Columns.Add("Date Created", 130);
            this.lvRoleAccount.Columns.Add("Actived", 80);
            this.lvRoleAccount.Columns.Add("Notes", 200);

        }

        private void LoadAccountsForRole()
        {
            lvRoleAccount.Items.Clear();

            using (var db = new RestaurantContext())
            {
                var list = db.RoleAccounts
                    .Include(r => r.Account)
                    .Include(r => r.Role)
                    .Where(r => r.RoleID == _id)
                    .ToList();

                if (list.Count == 0)
                {
                    MessageBox.Show("Không có tài khoản nào thuộc role này.", "Thông báo");
                    return;
                }

                foreach (var ra in list)
                {
                    var acc = ra.Account;

                    var item = lvRoleAccount.Items.Add(acc.AccountName);
                    item.SubItems.Add(acc.FullName ?? "");
                    item.SubItems.Add(acc.Email ?? "");
                    item.SubItems.Add(acc.Phone ?? ""); 
                    item.SubItems.Add(acc.DateCreated?.ToString("dd/MM/yyyy HH:mm") ?? "");
                    item.SubItems.Add(ra.Actived ? "Yes" : "No");
                    item.SubItems.Add(ra.Notes ?? "");
                }
            }
        }


        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _dbContext.Dispose();
        }

    }
}
