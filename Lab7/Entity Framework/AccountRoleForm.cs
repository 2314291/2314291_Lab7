using Entity_Framework.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace Entity_Framework
{
    public partial class AccountRoleForm : Form
    {
        private readonly string _accountName;
        private readonly RestaurantContext _db;

        public AccountRoleForm(string accountName)
        {
            InitializeComponent();
            _accountName = accountName;
            _db = new RestaurantContext();
        }

        private void AccountRoleForm_Load(object sender, EventArgs e)
        {
            lblAccount.Text = $"Roles of: {_accountName}";
            LoadRoles();
        }

        private void LoadRoles()
        {
            lvRoles.Items.Clear();
            var list = _db.RoleAccounts
                .Include(ra => ra.Role)
                .Where(ra => ra.AccountName == _accountName && ra.Actived)
                .Select(ra => ra.Role)
                .Where(r => r != null)
                .ToList();

            foreach (var r in list)
            {
                var item = new ListViewItem(r.ID.ToString());
                item.SubItems.Add(r.RoleName);
                item.SubItems.Add(r.Path ?? "");
                item.SubItems.Add(r.Notes ?? "");
                lvRoles.Items.Add(item);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _db?.Dispose();
        }
    }
}
