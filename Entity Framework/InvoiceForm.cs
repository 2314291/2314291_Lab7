using Entity_Framework.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace Entity_Framework
{
    public partial class InvoiceForm : Form
    {
        private int? _tableId; // Nhận ID bàn từ TableForm nếu có
        private RestaurantContext _db;

        public InvoiceForm()
        {
            InitializeComponent();
            _db = new RestaurantContext();
        }

        public InvoiceForm(int tableId) : this() // Constructor mới
        {
            _tableId = tableId;
        }

        private void InvoiceForm_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);

            if (_tableId.HasValue)
                LoadInvoicesByTable(_tableId.Value);
            else
                LoadInvoices();
        }

        private void LoadInvoices()
        {
            lvInvoices.Items.Clear();

            var from = dtpFrom.Value.Date;
            var to = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

            var invoices = _db.Invoices
                .Include(i => i.Table)
                .Include(i => i.Account)
                .Include(i => i.InvoiceDetails.Select(d => d.Food))
                .Where(i => i.CheckoutDate >= from && i.CheckoutDate <= to)
                .OrderByDescending(i => i.CheckoutDate)
                .ToList();

            ShowInvoices(invoices);
        }

        private void LoadInvoicesByTable(int tableId)
        {
            lvInvoices.Items.Clear();

            var invoices = _db.Invoices
                .Include(i => i.Table)
                .Include(i => i.Account)
                .Include(i => i.InvoiceDetails.Select(d => d.Food))
                .Where(i => i.TableID == tableId)
                .OrderByDescending(i => i.CheckoutDate)
                .ToList();

            ShowInvoices(invoices);
        }

        private void ShowInvoices(System.Collections.Generic.List<Invoice> invoices)
        {
            lvInvoices.Items.Clear();
            double sumTotal = 0;

            foreach (var inv in invoices)
            {
                double detailsTotal = inv.InvoiceDetails?.Sum(d => (d.Quantity) * (d.Price)) ?? 0;

                var item = new ListViewItem(inv.ID.ToString());
                item.SubItems.Add(inv.Name ?? "");
                item.SubItems.Add(inv.Table?.TableCode ?? inv.TableID.ToString());
                item.SubItems.Add(inv.Account?.AccountName ?? inv.AccountID);
                item.SubItems.Add(inv.Total?.ToString("N0") ?? detailsTotal.ToString("N0"));
                item.SubItems.Add((inv.Discount ?? 0).ToString("N0"));
                item.SubItems.Add((inv.Tax ?? 0).ToString("N0"));
                item.SubItems.Add((inv.Status ?? 0) == 1 ? "Đã thanh toán" : "Chưa thanh toán");
                item.SubItems.Add(inv.CheckoutDate?.ToString("yyyy-MM-dd HH:mm") ?? "");
                item.Tag = inv.ID;
                lvInvoices.Items.Add(item);

                sumTotal += inv.Total ?? detailsTotal;
            }

            lblSumTotal.Text = $"Tổng tất cả: {sumTotal:N0}";
            lblCount.Text = $"Số hóa đơn: {invoices.Count}";
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (_tableId.HasValue)
                LoadInvoicesByTable(_tableId.Value);
            else
                LoadInvoices();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new RestaurantContext())
                {
                    int tableId = _tableId ?? 1; // nếu mở từ TableForm thì lấy đúng bàn

                    var inv = new Invoice
                    {
                        Name = "Hóa đơn mới",
                        TableID = tableId,
                        AccountID = "admin", // đảm bảo có giá trị
                        CheckoutDate = DateTime.Now,
                        Discount = 0,
                        Tax = 0,
                        Total = 0,
                        Status = 0
                    };

                    db.Invoices.Add(inv);
                    db.SaveChanges();
                    db.Entry(inv).Reload();

                    using (var detailForm = new InvoiceDetailForm(inv.ID))
                    {
                        var result = detailForm.ShowDialog();

                        if (result == DialogResult.OK)
                        {
                            if (_tableId.HasValue)
                                LoadInvoicesByTable(_tableId.Value);
                            else
                                LoadInvoices();
                        }
                        else
                        {
                            // Nếu chưa thêm chi tiết, xóa hóa đơn rỗng
                            var re = db.Invoices.Include(i => i.InvoiceDetails)
                                                .FirstOrDefault(i => i.ID == inv.ID);
                            if (re != null && (re.InvoiceDetails == null || !re.InvoiceDetails.Any()))
                            {
                                db.Invoices.Remove(re);
                                db.SaveChanges();
                            }

                            if (_tableId.HasValue)
                                LoadInvoicesByTable(_tableId.Value);
                            else
                                LoadInvoices();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lvInvoices.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn hóa đơn để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = (int)lvInvoices.SelectedItems[0].Tag;
            using (var f = new InvoiceDetailForm(id))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    if (_tableId.HasValue)
                        LoadInvoicesByTable(_tableId.Value);
                    else
                        LoadInvoices();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvInvoices.SelectedItems.Count == 0)
            {
                MessageBox.Show("Chọn hóa đơn để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = (int)lvInvoices.SelectedItems[0].Tag;
            if (MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            var inv = _db.Invoices.Include(i => i.InvoiceDetails).FirstOrDefault(i => i.ID == id);
            if (inv != null)
            {
                _db.InvoiceDetails.RemoveRange(inv.InvoiceDetails);
                _db.Invoices.Remove(inv);
                _db.SaveChanges();
                MessageBox.Show("Đã xóa hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (_tableId.HasValue)
                    LoadInvoicesByTable(_tableId.Value);
                else
                    LoadInvoices();
            }
            else
            {
                MessageBox.Show("Không tìm thấy hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lvInvoices_DoubleClick(object sender, EventArgs e)
        {
            if (lvInvoices.SelectedItems.Count == 0) return;
            int id = (int)lvInvoices.SelectedItems[0].Tag;
            using (var f = new InvoiceDetailForm(id))
            {
                f.ShowDialog();
                if (_tableId.HasValue)
                    LoadInvoicesByTable(_tableId.Value);
                else
                    LoadInvoices();
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (lvInvoices.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để thanh toán.", "Thông báo");
                return;
            }

            int invoiceId = (int)lvInvoices.SelectedItems[0].Tag;

            using (var db = new RestaurantContext())
            {
                var invoice = db.Invoices
                                .Include(i => i.Table)
                                .FirstOrDefault(i => i.ID == invoiceId);

                if (invoice == null)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (invoice.Status == 1)
                {
                    MessageBox.Show("Hóa đơn này đã được thanh toán trước đó!", "Thông báo");
                    return;
                }

                // ✅ Cập nhật trạng thái hóa đơn
                invoice.Status = 1;
                invoice.CheckoutDate = DateTime.Now;
                db.SaveChanges();

                MessageBox.Show($"Đã thanh toán bàn {invoice.Table?.Name ?? "(Không rõ)"}!", "Thành công");
                if (_tableId.HasValue)
                    LoadInvoicesByTable(_tableId.Value);
                else
                    LoadInvoices(); // refresh lại danh sách

            }
        }
    }
}
