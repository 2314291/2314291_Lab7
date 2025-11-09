using Entity_Framework.Models;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Entity_Framework
{
    public partial class TableForm : Form
    {
        private RestaurantContext _db;

        public TableForm()
        {
            InitializeComponent();
            _db = new RestaurantContext();
        }

        private void TableForm_Load(object sender, EventArgs e)
        {
            LoadTables();
        }

        private void LoadTables()
        {
            lvTables.Items.Clear();
            var tables = _db.Tables.OrderBy(t => t.ID).ToList();

            foreach (var t in tables)
            {
                var item = new ListViewItem(t.ID.ToString());
                item.SubItems.Add(t.TableCode);
                item.SubItems.Add(t.Name);
                item.SubItems.Add(t.Seats?.ToString() ?? "");
                item.SubItems.Add(t.Status == 1 ? "Đang sử dụng" : "Trống");
                item.Tag = t;
                lvTables.Items.Add(item);
            }

            lblTotal.Text = $"Tổng số bàn: {tables.Count}";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var f = new UpdateTableForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                    LoadTables();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lvTables.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn một bàn để sửa!", "Thông báo");
                return;
            }

            var table = (Models.Table)lvTables.SelectedItems[0].Tag;
            using (var f = new UpdateTableForm(table.ID))
            {
                if (f.ShowDialog() == DialogResult.OK)
                    LoadTables();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvTables.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn bàn cần xóa!");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa bàn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                foreach (ListViewItem item in lvTables.SelectedItems)
                {
                    var table = (Models.Table)item.Tag;
                    var tb = _db.Tables.Find(table.ID);
                    if (tb != null)
                        _db.Tables.Remove(tb);
                }

                _db.SaveChanges();
                LoadTables();
            }
        }

        private void lvTables_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && lvTables.FocusedItem != null && lvTables.FocusedItem.Bounds.Contains(e.Location))
            {
                contextMenuStrip1.Show(Cursor.Position);
            }
        }

        private void mnuViewInvoices_Click(object sender, EventArgs e)
        {
            if (lvTables.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn một bàn để xem hóa đơn!");
                return;
            }

            var table = (Models.Table)lvTables.SelectedItems[0].Tag;
            using (var f = new InvoiceForm(table.ID)) // mở hóa đơn theo ID bàn
            {
                f.ShowDialog();
            }
        }

        private void mnuDelete_Click(object sender, EventArgs e)
        {
            btnDelete_Click(sender, e);
        }

        private void mnuViewReport_Click(object sender, EventArgs e)
        {
            if (lvTables.SelectedItems.Count == 0) return;
            var table = (Models.Table)lvTables.SelectedItems[0].Tag;

            var invoices = _db.Invoices.Where(i => i.TableID == table.ID).ToList();

            double total = invoices.Sum(i => (i.Total ?? 0));
            double discount = invoices.Sum(i => (i.Discount ?? 0));
            double tax = invoices.Sum(i => (i.Tax ?? 0));

            MessageBox.Show(
                $"Bàn: {table.Name}\n" +
                $"Tổng hóa đơn: {invoices.Count}\n" +
                $"Tổng tiền: {total:N0}\n" +
                $"Tổng giảm giá: {discount:N0}\n" +
                $"Tổng thuế: {tax:N0}",
                "Nhật ký bán hàng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
