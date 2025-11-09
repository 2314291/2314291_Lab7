using Entity_Framework.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Entity_Framework
{
    public partial class FoodForm : Form
    {
        private RestaurantContext _dbContext;

        public FoodForm()
        {
            InitializeComponent();
            _dbContext = new RestaurantContext();
        }

        private void FoodForm_Load(object sender, EventArgs e)
        {
            LoadCategoriesToComboBox();
            LoadFoodList();
        }

        private void LoadCategoriesToComboBox()
        {
            var categories = _dbContext.Categories.OrderBy(c => c.Name).ToList();

            cbbCategoryFilter.DisplayMember = "Name";
            cbbCategoryFilter.ValueMember = "Id";
            cbbCategoryFilter.DataSource = categories;

            cbbCategoryFilter.SelectedIndex = -1;
        }

        private void LoadFoodList()
        {
            var foods = _dbContext.Foods
                .Select(f => new
                {
                    f.Id,
                    f.Name,
                    Category = f.Category.Name,
                    f.Unit,
                    f.Price,
                    f.Notes
                }).ToList();

            dgvFood.DataSource = foods;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            int? selectedCategoryId = cbbCategoryFilter.SelectedValue as int?;

            var query = _dbContext.Foods.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(f => f.Name.ToLower().Contains(keyword));

            if (selectedCategoryId != null)
                query = query.Where(f => f.FoodCategoryId == selectedCategoryId);

            var data = query.Select(f => new
            {
                f.Id,
                f.Name,
                Category = f.Category.Name,
                f.Unit,
                f.Price,
                f.Notes
            }).ToList();

            dgvFood.DataSource = data;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new UpdateFoodForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadFoodList();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvFood.CurrentRow != null)
            {
                int foodId = (int)dgvFood.CurrentRow.Cells["Id"].Value;
                using (var form = new UpdateFoodForm(foodId))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadFoodList();
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn món ăn cần sửa!", "Thông báo");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFood.SelectedRows.Count == 0)
            {
                MessageBox.Show("Hãy chọn ít nhất một món để xóa!", "Thông báo");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa các món đã chọn không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                foreach (DataGridViewRow row in dgvFood.SelectedRows)
                {
                    int id = (int)row.Cells["Id"].Value;
                    var food = _dbContext.Foods.Find(id);
                    if (food != null)
                        _dbContext.Foods.Remove(food);
                }
                _dbContext.SaveChanges();
                LoadFoodList();
            }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            string newName = Prompt.ShowDialog("Nhập tên nhóm món ăn mới:", "Thêm nhóm món ăn");

            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (_dbContext.Categories.Any(c => c.Name.ToLower() == newName.ToLower()))
                {
                    MessageBox.Show("Nhóm món này đã tồn tại!", "Thông báo");
                    return;
                }

                var newCat = new Category
                {
                    Name = newName,
                    Type = CategoryType.Food
                };

                _dbContext.Categories.Add(newCat);
                _dbContext.SaveChanges();

                LoadCategoriesToComboBox();
                MessageBox.Show("Đã thêm nhóm món mới thành công!", "Thông báo");
            }
        }
    }
    #region
    public static class Prompt
    {
        public static string ShowDialog(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 160,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };
            Label textLabel = new Label() { Left = 20, Top = 20, Text = text, AutoSize = true };
            TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 340 };
            Button confirmation = new Button() { Text = "OK", Left = 280, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            prompt.AcceptButton = confirmation;

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(confirmation);

            return prompt.ShowDialog() == DialogResult.OK ? inputBox.Text : "";
        }
    }
    #endregion
}
