using Entity_Framework.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace Entity_Framework
{
    public partial class UpdateAccountForm : Form
    {
        private readonly RestaurantContext _db;
        private readonly string _accountName; // null => add

        public UpdateAccountForm(string accountName = null)
        {
            InitializeComponent();
            _db = new RestaurantContext();
            _accountName = accountName;
        }

        private void UpdateAccountForm_Load(object sender, EventArgs e)
        {
            LoadRoles();

            if (!string.IsNullOrEmpty(_accountName))
            {
                LoadAccountData();
                txtAccountName.ReadOnly = true;
            }
            else
            {
                // default
                txtPassword.Text = "123456";
            }
        }

        private void LoadRoles()
        {
            clbRoles.Items.Clear();
            var roles = _db.Roles.OrderBy(r => r.RoleName).ToList();
            foreach (var r in roles)
                clbRoles.Items.Add(new RoleItem(r.ID, r.RoleName));
        }

        private void LoadAccountData()
        {
            var acc = _db.Accounts.Include(a => a.RoleAccounts.Select(ra => ra.Role)).FirstOrDefault(a => a.AccountName == _accountName);
            if (acc == null) return;

            txtAccountName.Text = acc.AccountName;
            txtPassword.Text = acc.Password;
            txtFullName.Text = acc.FullName;
            txtEmail.Text = acc.Email;
            txtPhone.Text = acc.Phone;

            // check roles that are active
            var activeRoleIds = acc.RoleAccounts?.Where(ra => ra.Actived).Select(ra => ra.RoleID).ToHashSet() ?? new System.Collections.Generic.HashSet<int>();
            for (int i = 0; i < clbRoles.Items.Count; i++)
            {
                var ri = clbRoles.Items[i] as RoleItem;
                if (ri != null && activeRoleIds.Contains(ri.Id))
                    clbRoles.SetItemChecked(i, true);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string accName = txtAccountName.Text.Trim();
            if (string.IsNullOrEmpty(accName))
            {
                MessageBox.Show("AccountName không được để trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Password không được để trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(_accountName))
            {
                // Add new
                if (_db.Accounts.Any(a => a.AccountName == accName))
                {
                    MessageBox.Show("AccountName đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var acc = new Account
                {
                    AccountName = accName,
                    Password = txtPassword.Text,
                    FullName = txtFullName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    DateCreated = DateTime.Now
                };
                _db.Accounts.Add(acc);
                _db.SaveChanges();

                // add roleaccounts
                AddOrUpdateRoleAccounts(acc.AccountName);

                MessageBox.Show("Đã thêm tài khoản.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                // Update existing
                var acc = _db.Accounts.Include(a => a.RoleAccounts).FirstOrDefault(a => a.AccountName == _accountName);
                if (acc == null)
                {
                    MessageBox.Show("Không tìm thấy tài khoản.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                acc.Password = txtPassword.Text;
                acc.FullName = txtFullName.Text;
                acc.Email = txtEmail.Text;
                acc.Phone = txtPhone.Text;
                _db.SaveChanges();

                // update roleaccounts: set Actived based on checked boxes
                AddOrUpdateRoleAccounts(acc.AccountName);

                MessageBox.Show("Đã cập nhật tài khoản.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void AddOrUpdateRoleAccounts(string accountName)
        {
            // load existing roleaccounts for this account
            var existing = _db.RoleAccounts.Where(ra => ra.AccountName == accountName).ToList();

            // build set of checked role ids
            var checkedIds = clbRoles.CheckedItems.Cast<RoleItem>().Select(r => r.Id).ToHashSet();

            // for each existing: if in checked -> Actived=1 else Actived=0
            foreach (var ra in existing)
            {
                if (checkedIds.Contains(ra.RoleID))
                    ra.Actived = true;
                else
                    ra.Actived = false;
            }

            // for each checked id that is not existing, add new RoleAccount (Actived=1)
            var existingIds = existing.Select(r => r.RoleID).ToHashSet();
            var toAdd = checkedIds.Except(existingIds);
            foreach (var id in toAdd)
            {
                var newRa = new RoleAccount
                {
                    AccountName = accountName,
                    RoleID = id,
                    Actived = true
                };
                _db.RoleAccounts.Add(newRa);
            }

            _db.SaveChanges();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _db?.Dispose();
        }

        // Helper class for displaying roles in CheckedListBox
        private class RoleItem
        {
            public int Id { get; }
            public string Name { get; }

            public RoleItem(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public override string ToString() => Name;
        }
    }
}
