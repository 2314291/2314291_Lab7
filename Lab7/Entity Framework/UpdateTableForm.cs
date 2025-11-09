using Entity_Framework.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace Entity_Framework
{
    public partial class UpdateTableForm : Form
    {
        private RestaurantContext _dbContext;
        private int _tableId;

        public UpdateTableForm(int? tableId = null)
        {
            InitializeComponent();
            _dbContext = new RestaurantContext();
            _tableId = tableId ?? 0;
        }

        private void UpdateTableForm_Load(object sender, EventArgs e)
        {
            ShowTableInformation();
        }

        private Table GetTableById(int id)
        {
            return id > 0 ? _dbContext.Tables.Find(id) : null;
        }

        private void ShowTableInformation()
        {
            var table = GetTableById(_tableId);
            if (table == null) return;

            txtId.Text = table.ID.ToString();
            txtCode.Text = table.TableCode;
            txtName.Text = table.Name;
            nudSeats.Value = table.Seats ?? 0;
            cbbStatus.SelectedIndex = table.Status == 1 ? 1 : 0;
            if (cbbHall.Items.Count > 0)
                cbbHall.SelectedValue = table.HallID;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Mã bàn không được để trống.", "Lỗi nhập liệu");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Tên bàn không được để trống.", "Lỗi nhập liệu");
                return false;
            }

            return true;
        }

        private Table GetUpdatedTable()
        {
            var table = new Table
            {
                TableCode = txtCode.Text.Trim(),
                Name = txtName.Text.Trim(),
                Status = cbbStatus.SelectedIndex == 1 ? 1 : 0,
                Seats = (int)nudSeats.Value,
                HallID = 1 // gán mặc định = 1, tránh null
            };

            if (_tableId > 0)
                table.ID = _tableId;

            return table;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            var newTable = GetUpdatedTable();
            var oldTable = GetTableById(_tableId);

            if (oldTable == null)
            {
                _dbContext.Tables.Add(newTable);
            }
            else
            {
                oldTable.TableCode = newTable.TableCode;
                oldTable.Name = newTable.Name;
                oldTable.Seats = newTable.Seats;
                oldTable.Status = newTable.Status;
                oldTable.HallID = newTable.HallID;
            }

            _dbContext.SaveChanges();
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
