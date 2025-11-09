using Entity_Framework.Models;
using System;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Entity_Framework
{
    public partial class MainForm : Form
    {
        private RestaurantContext _db;
        private Account _currentAccount = new Account { AccountName = "admin" };

        public MainForm()
        {
            InitializeComponent();
            _db = new RestaurantContext();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadTables();
            ApplyMenuPermissions();
        }

        private void ApplyMenuPermissions()
        {
            // Nếu không phải admin, ẩn bớt menu (hiện tại giả định luôn admin)
            bool isAdmin = _currentAccount?.AccountName?.ToLower() == "admin";
            quảnLýToolStripMenuItem.Visible = isAdmin;
        }

        private void LoadTables()
        {
            try
            {
                lvTables.Items.Clear();
                var tables = _db.Tables.OrderBy(t => t.ID).ToList();

                int total = tables.Count;
                int inUse = tables.Count(t => (t.Status ?? 0) == 1);
                int free = total - inUse;

                foreach (var t in tables)
                {
                    var item = new ListViewItem(t.TableCode);
                    item.SubItems.Add(t.Name ?? "");
                    item.SubItems.Add((t.Seats ?? 0).ToString());
                    string statusText = ((t.Status ?? 0) == 1) ? "Đang sử dụng" : "Trống";
                    item.SubItems.Add(statusText);
                    item.Tag = t; // lưu object Table cho tiện
                    // màu nền theo trạng thái
                    if ((t.Status ?? 0) == 1)
                        item.BackColor = Color.FromArgb(255, 230, 180); // cam nhạt
                    else
                        item.BackColor = Color.FromArgb(200, 255, 200); // xanh nhạt

                    lvTables.Items.Add(item);
                }

                lblSummary.Text = $"Tổng số bàn: {total}  —  Đang dùng: {inUse}  —  Còn trống: {free}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load danh sách bàn: " + ex.Message);
            }
        }

        private void lvTables_DoubleClick(object sender, EventArgs e)
        {
            if (lvTables.SelectedItems.Count == 0) return;
            var table = (Table)lvTables.SelectedItems[0].Tag;
            // mở InvoiceForm lọc theo tableId (hiển thị tất cả hóa đơn của bàn)
            using (var f = new InvoiceForm(table.ID))
            {
                f.ShowDialog();
            }
            LoadTables();
        }

        private void lvTables_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && lvTables.FocusedItem != null && lvTables.FocusedItem.Bounds.Contains(e.Location))
            {
                contextMenuStrip1.Show(Cursor.Position);
            }
        }

        private void mnuPlaceOrder_Click(object sender, EventArgs e)
        {
            if (lvTables.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn bàn để đặt món.");
                return;
            }

            var table = (Table)lvTables.SelectedItems[0].Tag;

            using (var db = new RestaurantContext())
            {
                // tìm hóa đơn đang hoạt động (Status == 0 => chưa thanh toán)
                var active = db.Invoices.FirstOrDefault(i => i.TableID == table.ID && (i.Status ?? 0) == 0);
                if (active == null)
                {
                    active = new Invoice
                    {
                        Name = $"Hóa đơn {table.TableCode} - {DateTime.Now:yyyyMMddHHmmss}",
                        TableID = table.ID,
                        AccountID = _currentAccount?.AccountName ?? "admin",
                        CheckoutDate = DateTime.Now,
                        Discount = 0,
                        Tax = 0,
                        Total = 0,
                        Status = 0
                    };
                    db.Invoices.Add(active);
                    db.SaveChanges();
                    db.Entry(active).Reload();
                    // update table status => đang sử dụng
                    var t = db.Tables.Find(table.ID);
                    if (t != null) { t.Status = 1; db.SaveChanges(); }
                }

                using (var detailForm = new InvoiceDetailForm(active.ID))
                {
                    detailForm.ShowDialog();
                }
            }

            _db = new RestaurantContext();
            LoadTables();
        }

        private void mnuPay_Click(object sender, EventArgs e)
        {
            if (lvTables.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn bàn cần thanh toán.");
                return;
            }

            var table = (Table)lvTables.SelectedItems[0].Tag;
            using (var db = new RestaurantContext())
            {
                var activeInvoices = db.Invoices.Where(i => i.TableID == table.ID && (i.Status ?? 0) == 0).ToList();
                if (!activeInvoices.Any())
                {
                    MessageBox.Show("Không có hóa đơn đang hoạt động để thanh toán cho bàn này.");
                    return;
                }

                // đánh dấu đã thanh toán (Status = 1)
                foreach (var inv in activeInvoices)
                    inv.Status = 1;

                // cập nhật trạng thái bàn = trống
                var t = db.Tables.Find(table.ID);
                if (t != null) t.Status = 0;

                db.SaveChanges();
                MessageBox.Show("Đã thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            _db = new RestaurantContext();
            LoadTables();
        }

        private void mnuTransfer_Click(object sender, EventArgs e)
        {
            if (lvTables.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn bàn cần chuyển.");
                return;
            }

            var srcTable = (Table)lvTables.SelectedItems[0].Tag;

            // Lấy danh sách bàn trống
            var freeTables = _db.Tables.Where(t => (t.Status ?? 0) == 0 && t.ID != srcTable.ID).ToList();
            if (!freeTables.Any())
            {
                MessageBox.Show("Không có bàn trống để chuyển.");
                return;
            }

            // tạo form chọn bàn đơn giản
            using (var sel = new Form())
            {
                sel.Text = "Chọn bàn đích";
                sel.FormBorderStyle = FormBorderStyle.FixedDialog;
                sel.StartPosition = FormStartPosition.CenterParent;
                sel.ClientSize = new System.Drawing.Size(360, 120);
                var cb = new ComboBox() { Left = 12, Top = 12, Width = 330, DropDownStyle = ComboBoxStyle.DropDownList };
                cb.DisplayMember = "TableCode";
                cb.ValueMember = "ID";
                cb.DataSource = freeTables;
                var btnOk = new Button() { Text = "OK", Left = 180, Width = 80, Top = 60, DialogResult = DialogResult.OK };
                var btnCancel = new Button() { Text = "Hủy", Left = 270, Width = 80, Top = 60, DialogResult = DialogResult.Cancel };
                sel.Controls.Add(cb);
                sel.Controls.Add(btnOk);
                sel.Controls.Add(btnCancel);
                sel.AcceptButton = btnOk;
                if (sel.ShowDialog(this) == DialogResult.OK)
                {
                    int targetId = (int)cb.SelectedValue;
                    using (var db = new RestaurantContext())
                    {
                        // lấy tất cả hóa đơn đang hoạt động của srcTable
                        var actives = db.Invoices.Where(i => i.TableID == srcTable.ID && (i.Status ?? 0) == 0).ToList();
                        if (!actives.Any())
                        {
                            MessageBox.Show("Bàn nguồn không có hóa đơn đang hoạt động để chuyển.");
                            return;
                        }

                        // chuyển mỗi hóa đơn sang target
                        foreach (var inv in actives)
                        {
                            inv.TableID = targetId;
                        }

                        // cập nhật trạng thái bàn
                        var src = db.Tables.Find(srcTable.ID);
                        var dst = db.Tables.Find(targetId);
                        if (src != null) src.Status = 0;
                        if (dst != null) dst.Status = 1;

                        db.SaveChanges();
                        MessageBox.Show("Chuyển bàn thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // reload
                    _db = new RestaurantContext();
                    LoadTables();
                }
            }
        }

        private void mnuNewTable_Click(object sender, EventArgs e)
        {
            using (var f = new UpdateTableForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    _db = new RestaurantContext();
                    LoadTables();
                }
            }
        }

        // MenuStrip handlers (mở các form quản lý)
        private void menuFood_Click(object sender, EventArgs e)
        {
            using (var f = new FoodForm())
                f.ShowDialog();
            _db = new RestaurantContext();
            LoadTables();
        }

        private void menuTable_Click(object sender, EventArgs e)
        {
            using (var f = new TableForm())
                f.ShowDialog();
            _db = new RestaurantContext();
            LoadTables();
        }

        private void menuAccount_Click(object sender, EventArgs e)
        {
            using (var f = new AccountForm())
                f.ShowDialog();
        }

        private void menuRole_Click(object sender, EventArgs e)
        {
            using (var f = new RoleForm())
                f.ShowDialog();
        }

        private void menuInvoice_Click(object sender, EventArgs e)
        {
            using (var f = new InvoiceForm())
                f.ShowDialog();
            _db = new RestaurantContext();
            LoadTables();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void infoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Tài khoản: {_currentAccount?.AccountName}\n(Thông tin chi tiết có thể mở AccountForm)", "Thông tin tài khoản");
        }
    }
}
