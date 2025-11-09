using System;
using System.Linq;
using System.Windows.Forms;
using Entity_Framework.Models;

namespace Entity_Framework
{
    public partial class UpdateRoleForm : Form
    {
        private int _roleId;  // 0 = thêm mới, >0 = sửa
        private RestaurantContext _dbContext;

        public UpdateRoleForm(int roleId = 0)
        {
            InitializeComponent();
            _roleId = roleId;
            _dbContext = new RestaurantContext();
        }

        private void UpdateRoleForm_Load(object sender, EventArgs e)
        {
            if (_roleId > 0)
            {
                this.Text = "Cập nhật Role";
                LoadRoleData(); 
            }
            else
            {
                this.Text = "Thêm Role mới";
            }
        }

        private void LoadRoleData()
        {
            using (var db = new RestaurantContext())
            {
                var role = db.Roles.FirstOrDefault(r => r.ID == _roleId);
                if (role != null)
                {
                    txtID.Text = role.ID.ToString();
                    txtRoleName.Text = role.RoleName;
                    txtPath.Text = role.Path;
                    txtNotes.Text = role.Notes;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoleName.Text))
            {
                MessageBox.Show("Role Name không được để trống", "Thông báo");
                return;
            }

            if (_roleId > 0)
            {
                // CẬP NHẬT ROLE CŨ
                var role = _dbContext.Roles.FirstOrDefault(r => r.ID == _roleId);
                if (role != null)
                {
                    role.RoleName = txtRoleName.Text.Trim();
                    role.Path = txtPath.Text.Trim();
                    role.Notes = txtNotes.Text.Trim();

                    _dbContext.SaveChanges();
                    MessageBox.Show("Cập nhật thành công!", "Thông báo");
                }
            }
            else
            {
                // THÊM ROLE MỚI
                var newRole = new Role
                {
                    RoleName = txtRoleName.Text.Trim(),
                    Path = txtPath.Text.Trim(),
                    Notes = txtNotes.Text.Trim()
                };

                _dbContext.Roles.Add(newRole);
                _dbContext.SaveChanges();
                MessageBox.Show("Thêm mới thành công!", "Thông báo");
            }

            this.Close();
        }

        private void btnExits_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
