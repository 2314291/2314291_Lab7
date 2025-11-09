using Entity_Framework.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace Entity_Framework
{
    public partial class AccountForm : Form
    {
        private RestaurantContext _db;

        public AccountForm()
        {
            InitializeComponent();
            _db = new RestaurantContext();
        }

        private void AccountForm_Load(object sender, EventArgs e)
        {
            LoadRoleFilter();
            LoadAccounts();
        }

        private void LoadRoleFilter()
        {
            cboRoleFilter.Items.Clear();
            cboRoleFilter.Items.Add("Tất cả");
            var roles = _db.Roles.OrderBy(r => r.RoleName).ToList();
            foreach (var r in roles)
            {
                cboRoleFilter.Items.Add(r.RoleName);
            }
            cboRoleFilter.SelectedIndex = 0;
        }

        private void LoadAccounts(string keyword = "", string roleName = "Tất cả")
        {
            // Eager load RoleAccounts & Role
            var accounts = _db.Accounts
                .Include(a => a.RoleAccounts.Select(ra => ra.Role))
                .ToList();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.ToLower();
                accounts = accounts.Where(a =>
                    ((a.FullName ?? "").ToLower().Contains(kw)) ||
                    ((a.AccountName ?? "").ToLower().Contains(kw))).ToList();
            }

            if (!string.IsNullOrWhiteSpace(roleName) && roleName != "Tất cả")
            {
                accounts = accounts.Where(a => a.RoleAccounts.Any(ra => ra.Role != null && ra.Role.RoleName == roleName && ra.Actived)).ToList();
            }

            ShowAccountsOnListView(accounts);
        }

        private void ShowAccountsOnListView(System.Collections.Generic.List<Account> accounts)
        {
            lvAccount.Items.Clear();

            foreach (var a in accounts)
            {
                var item = new ListViewItem(a.AccountName);
                item.SubItems.Add(a.Password ?? "");
                item.SubItems.Add(a.FullName ?? "");
                item.SubItems.Add(a.Email ?? "");
                item.SubItems.Add(a.Phone ?? "");
                // roles: join active roles
                var roles = a.RoleAccounts?.Where(ra => ra.Actived && ra.Role != null).Select(ra => ra.Role.RoleName).ToArray();
                item.SubItems.Add(roles != null ? string.Join(", ", roles) : "");
                lvAccount.Items.Add(item);
            }

            lblCount.Text = $"Số lượng tài khoản: {accounts.Count}";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadAccounts(txtSearch.Text.Trim(), cboRoleFilter.SelectedItem?.ToString() ?? "Tất cả");
        }

        private void cboRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAccounts(txtSearch.Text.Trim(), cboRoleFilter.SelectedItem?.ToString() ?? "Tất cả");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var f = new UpdateAccountForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                    LoadAccounts();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lvAccount.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string accountName = lvAccount.SelectedItems[0].Text;
            using (var f = new UpdateAccountForm(accountName))
            {
                if (f.ShowDialog() == DialogResult.OK)
                    LoadAccounts();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cboRoleFilter.SelectedIndex = 0;
            LoadAccounts();
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (lvAccount.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần reset mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string accountName = lvAccount.SelectedItems[0].Text;
            var acc = _db.Accounts.Find(accountName);
            if (acc == null)
            {
                MessageBox.Show("Không tìm thấy tài khoản.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            acc.Password = "123456";
            try
            {
                _db.SaveChanges();
                MessageBox.Show($"Đã reset mật khẩu cho '{accountName}' thành '123456'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi reset mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Context menu: View Roles
        private void mnuViewRoles_Click(object sender, EventArgs e)
        {
            if (lvAccount.SelectedItems.Count == 0) return;
            string accountName = lvAccount.SelectedItems[0].Text;
            using (var f = new AccountRoleForm(accountName))
            {
                f.ShowDialog();
            }
        }

        private void mnuDelete_Click(object sender, EventArgs e)
        {
            if (lvAccount.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string accountName = lvAccount.SelectedItems[0].Text;
            var acc = _db.Accounts.Include(a => a.RoleAccounts).FirstOrDefault(a => a.AccountName == accountName);
            if (acc == null)
            {
                MessageBox.Show("Không tìm thấy tài khoản.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn vô hiệu hóa tài khoản '{accountName}'? (Password sẽ = NULL, tất cả RoleAccount.Actived -> 0)",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                acc.Password = null;
                if (acc.RoleAccounts != null)
                {
                    foreach (var ra in acc.RoleAccounts)
                        ra.Actived = false;
                }
                try
                {
                    _db.SaveChanges();
                    MessageBox.Show("Đã vô hiệu hóa tài khoản (Password=null, RoleAccount.Actived=0).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAccounts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi vô hiệu hóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lvAccount_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var item = lvAccount.HitTest(e.Location).Item;
                if (item != null)
                {
                    item.Selected = true;
                    ctxMenuAccount.Show(Cursor.Position);
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _db?.Dispose();
        }
    }
}
