using Entity_Framework.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Entity_Framework
{
    public partial class RoleForm : Form
    {
        private RestaurantContext _dbContext;

        public RoleForm()
        {
            InitializeComponent();
        }

        private void RoleForm_Load(object sender, EventArgs e)
        {
            SetupListView();
            // Khởi tạo DbContext khi form load
            _dbContext = new RestaurantContext();

            // Gọi hàm hiển thị danh sách role
            ShowRolesOnListView(GetRoles());
        }

        private void SetupListView()
        {
            lvRole.View = View.Details;        
            lvRole.FullRowSelect = true;       
            lvRole.GridLines = true;          
            lvRole.Columns.Clear();          

            lvRole.Columns.Add("ID", 50, HorizontalAlignment.Left);
            lvRole.Columns.Add("Role Name", 150, HorizontalAlignment.Left);
            lvRole.Columns.Add("Path", 150, HorizontalAlignment.Left);
            lvRole.Columns.Add("Notes", 200, HorizontalAlignment.Left);
        }

        private void ShowRolesOnListView(List<Role> roles)
        {
            lvRole.Items.Clear();

            foreach (var role in roles)
            {
                var item = lvRole.Items.Add(role.ID.ToString());
                item.SubItems.Add(role.RoleName ?? "");
                item.SubItems.Add(role.Path ?? "");
                item.SubItems.Add(role.Notes ?? "");
            }
        }

        private List<Role> GetRoles()
        {
            using (var db = new RestaurantContext())
            {
                return db.Roles.OrderBy(x => x.ID).ToList();
            }
        }



        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Giải phóng tài nguyên DbContext
            _dbContext?.Dispose();
            base.OnFormClosed(e);
        }

        private void lvRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(lvRole.SelectedItems.Count > 0)
            {
                var selectedItem = lvRole.SelectedItems[0];
                txtRoleId.Text = selectedItem.SubItems[0].Text;
                txtRoleName.Text = selectedItem.SubItems[1].Text;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var f = new UpdateRoleForm();
            f.ShowDialog();
            ShowRolesOnListView(GetRoles());
        }

        private void btnViewUsers_Click(object sender, EventArgs e)
        {
            if (lvRole.SelectedItems.Count > 0)
            {
                int id = int.Parse(lvRole.SelectedItems[0].Text);
                var f = new RoleAccountForm(id);
                f.ShowDialog();
                return;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            _dbContext?.Dispose();
            txtRoleId.Clear();
            txtRoleName.Clear();
        }

        private void lvRole_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lvRole.SelectedItems.Count == 0)
            {
                return;
            }

            int id = int.Parse(lvRole.SelectedItems[0].Text);
            var f = new UpdateRoleForm(id);
            f.ShowDialog();
        }
    }
}
