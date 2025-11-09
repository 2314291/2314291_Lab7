using Entity_Framework.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace Entity_Framework
{
    public partial class InvoiceDetailForm : Form
    {
        private readonly int _invoiceId;
        private RestaurantContext _dbContext;
        private Invoice _invoice;

        public InvoiceDetailForm(int invoiceId)
        {
            InitializeComponent();
            _invoiceId = invoiceId;
            _dbContext = new RestaurantContext();
        }

        private void InvoiceDetailForm_Load(object sender, EventArgs e)
        {
            LoadTables();
            LoadFoods();
            LoadInvoice();
            LoadInvoiceDetails();
        }

        // 🔹 Nạp danh sách bàn
        private void LoadTables()
        {
            var tables = _dbContext.Tables.OrderBy(t => t.ID).ToList();
            cbTable.DataSource = tables;
            cbTable.DisplayMember = "Name";
            cbTable.ValueMember = "ID";
        }

        // 🔹 Nạp danh sách món ăn
        private void LoadFoods()
        {
            var foods = _dbContext.Foods.OrderBy(f => f.Name).ToList();
            cbFood.DataSource = foods;
            cbFood.DisplayMember = "Name";
            cbFood.ValueMember = "ID";
        }

        // 🔹 Nạp thông tin hóa đơn
        private void LoadInvoice()
        {
            _invoice = _dbContext.Invoices
                .Include(i => i.InvoiceDetails.Select(d => d.Food))
                .FirstOrDefault(i => i.ID == _invoiceId);

            if (_invoice == null)
            {
                MessageBox.Show("Không tìm thấy hóa đơn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            txtInvoiceName.Text = _invoice.Name ?? "";
            cbTable.SelectedValue = _invoice.TableID;
        }

        // 🔹 Nạp danh sách chi tiết hóa đơn
        private void LoadInvoiceDetails()
        {
            lvDetails.Items.Clear();

            using (var freshDb = new RestaurantContext())
            {
                var details = freshDb.InvoiceDetails
                    .Include(d => d.Food)
                    .Where(d => d.InvoiceID == _invoiceId)
                    .ToList();

                double invoiceTotal = details.Sum(x => x.Price * x.Quantity);

                foreach (var d in details)
                {
                    double total = d.Price * d.Quantity;
                    var item = new ListViewItem(d.ID.ToString());
                    item.SubItems.Add(d.Food?.Name ?? "(Không rõ)");
                    item.SubItems.Add(d.Quantity.ToString());
                    item.SubItems.Add(d.Price.ToString("N0"));
                    item.SubItems.Add(total.ToString("N0"));
                    lvDetails.Items.Add(item);
                }

                lblTotal.Text = $"Tổng tiền: {invoiceTotal:N0} đ";
            }
        }


        // 🔹 Thêm món ăn vào hóa đơn
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbFood.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn món ăn!");
                    return;
                }

                int foodId;
                if (!int.TryParse(cbFood.SelectedValue.ToString(), out foodId))
                {
                    MessageBox.Show("Không thể xác định ID món ăn!");
                    return;
                }

                int quantity = (int)numQuantity.Value;
                if (quantity <= 0)
                {
                    MessageBox.Show("Số lượng phải lớn hơn 0!");
                    return;
                }

                var food = _dbContext.Foods.FirstOrDefault(f => f.Id == foodId);
                if (food == null)
                {
                    MessageBox.Show("Không tìm thấy món ăn!");
                    return;
                }

                // ✅ Thêm món vào DB
                var detail = new InvoiceDetail
                {
                    InvoiceID = _invoiceId,
                    FoodID = foodId,
                    Quantity = quantity,
                    Price = food.Price
                };

                _dbContext.InvoiceDetails.Add(detail);
                _dbContext.SaveChanges();

                // ✅ Làm mới context để thấy dữ liệu mới
                _dbContext.Dispose();
                _dbContext = new RestaurantContext();

                UpdateInvoiceTotal();
                LoadInvoiceDetails(); // reload bằng context mới
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm chi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateInvoiceTotal()
        {
            using (var db = new RestaurantContext())
            {
                var invoice = db.Invoices.Include(i => i.InvoiceDetails)
                    .FirstOrDefault(i => i.ID == _invoiceId);

                if (invoice != null)
                {
                    invoice.Total = (int)invoice.InvoiceDetails.Sum(d => d.Price * d.Quantity);
                    db.SaveChanges();
                }
            }
        }

        // 🔹 Xóa chi tiết
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvDetails.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn dòng cần xóa!");
                return;
            }

            int id = int.Parse(lvDetails.SelectedItems[0].Text);
            var detail = _dbContext.InvoiceDetails.Find(id);

            if (detail != null)
            {
                _dbContext.InvoiceDetails.Remove(detail);
                _dbContext.SaveChanges();
                UpdateInvoiceTotal();
                LoadInvoiceDetails();
            }
        }

        // 🔹 Lưu thông tin hóa đơn
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_invoice == null) return;

                _invoice.TableID = (int)cbTable.SelectedValue;
                _invoice.Name = txtInvoiceName.Text;

                UpdateInvoiceTotal();
                _dbContext.SaveChanges();

                MessageBox.Show("Đã lưu hóa đơn!", "Thông báo");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cbTable_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTable.SelectedItem is Table table)
                txtTableCode.Text = table.TableCode;
        }
    }
}
