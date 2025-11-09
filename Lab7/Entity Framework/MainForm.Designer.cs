namespace Entity_Framework
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem hệThốngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem infoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuFoodToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuTableToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuAccountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuRoleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuInvoiceToolStripMenuItem;

        private System.Windows.Forms.ListView lvTables;
        private System.Windows.Forms.ColumnHeader colCode;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colSeats;
        private System.Windows.Forms.ColumnHeader colStatus;

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuPlaceOrder;
        private System.Windows.Forms.ToolStripMenuItem mnuPay;
        private System.Windows.Forms.ToolStripMenuItem mnuTransfer;
        private System.Windows.Forms.ToolStripMenuItem mnuNewTable;

        private System.Windows.Forms.Label lblSummary;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
                _db?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.hệThốngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.infoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFoodToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTableToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRoleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuInvoiceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

            this.lvTables = new System.Windows.Forms.ListView();
            this.colCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSeats = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));

            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuPlaceOrder = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPay = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTransfer = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNewTable = new System.Windows.Forms.ToolStripMenuItem();

            this.lblSummary = new System.Windows.Forms.Label();

            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hệThốngToolStripMenuItem,
            this.quảnLýToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(900, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            this.hệThốngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.infoToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            this.hệThốngToolStripMenuItem.Size = new System.Drawing.Size(77, 24);
            this.hệThốngToolStripMenuItem.Text = "Hệ thống";
            // 
            // infoToolStripMenuItem
            // 
            this.infoToolStripMenuItem.Name = "infoToolStripMenuItem";
            this.infoToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.infoToolStripMenuItem.Text = "Thông tin tài khoản";
            this.infoToolStripMenuItem.Click += new System.EventHandler(this.infoToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.exitToolStripMenuItem.Text = "Thoát";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // quảnLýToolStripMenuItem
            // 
            this.quảnLýToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFoodToolStripMenuItem,
            this.menuTableToolStripMenuItem,
            this.menuAccountToolStripMenuItem,
            this.menuRoleToolStripMenuItem,
            this.menuInvoiceToolStripMenuItem});
            this.quảnLýToolStripMenuItem.Name = "quảnLýToolStripMenuItem";
            this.quảnLýToolStripMenuItem.Size = new System.Drawing.Size(67, 24);
            this.quảnLýToolStripMenuItem.Text = "Quản lý";
            // 
            // menuFoodToolStripMenuItem
            // 
            this.menuFoodToolStripMenuItem.Name = "menuFoodToolStripMenuItem";
            this.menuFoodToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.menuFoodToolStripMenuItem.Text = "Món ăn";
            this.menuFoodToolStripMenuItem.Click += new System.EventHandler(this.menuFood_Click);
            // 
            // menuTableToolStripMenuItem
            // 
            this.menuTableToolStripMenuItem.Name = "menuTableToolStripMenuItem";
            this.menuTableToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.menuTableToolStripMenuItem.Text = "Bàn";
            this.menuTableToolStripMenuItem.Click += new System.EventHandler(this.menuTable_Click);
            // 
            // menuAccountToolStripMenuItem
            // 
            this.menuAccountToolStripMenuItem.Name = "menuAccountToolStripMenuItem";
            this.menuAccountToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.menuAccountToolStripMenuItem.Text = "Tài khoản";
            this.menuAccountToolStripMenuItem.Click += new System.EventHandler(this.menuAccount_Click);
            // 
            // menuRoleToolStripMenuItem
            // 
            this.menuRoleToolStripMenuItem.Name = "menuRoleToolStripMenuItem";
            this.menuRoleToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.menuRoleToolStripMenuItem.Text = "Vai trò";
            this.menuRoleToolStripMenuItem.Click += new System.EventHandler(this.menuRole_Click);
            // 
            // menuInvoiceToolStripMenuItem
            // 
            this.menuInvoiceToolStripMenuItem.Name = "menuInvoiceToolStripMenuItem";
            this.menuInvoiceToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.menuInvoiceToolStripMenuItem.Text = "Hóa đơn";
            this.menuInvoiceToolStripMenuItem.Click += new System.EventHandler(this.menuInvoice_Click);

            // 
            // lvTables
            // 
            this.lvTables.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colCode,
            this.colName,
            this.colSeats,
            this.colStatus});
            this.lvTables.FullRowSelect = true;
            this.lvTables.GridLines = true;
            this.lvTables.HideSelection = false;
            this.lvTables.Location = new System.Drawing.Point(12, 40);
            this.lvTables.MultiSelect = false;
            this.lvTables.Name = "lvTables";
            this.lvTables.Size = new System.Drawing.Size(860, 420);
            this.lvTables.TabIndex = 1;
            this.lvTables.UseCompatibleStateImageBehavior = false;
            this.lvTables.View = System.Windows.Forms.View.Details;
            this.lvTables.DoubleClick += new System.EventHandler(this.lvTables_DoubleClick);
            this.lvTables.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lvTables_MouseClick);

            this.colCode.Text = "Mã bàn";
            this.colCode.Width = 140;
            this.colName.Text = "Tên bàn";
            this.colName.Width = 360;
            this.colSeats.Text = "Số ghế";
            this.colSeats.Width = 100;
            this.colStatus.Text = "Trạng thái";
            this.colStatus.Width = 180;

            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPlaceOrder,
            this.mnuPay,
            this.mnuTransfer,
            this.mnuNewTable});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 114);

            // 
            // mnuPlaceOrder
            // 
            this.mnuPlaceOrder.Name = "mnuPlaceOrder";
            this.mnuPlaceOrder.Size = new System.Drawing.Size(180, 24);
            this.mnuPlaceOrder.Text = "Đặt món";
            this.mnuPlaceOrder.Click += new System.EventHandler(this.mnuPlaceOrder_Click);
            // 
            // mnuPay
            // 
            this.mnuPay.Name = "mnuPay";
            this.mnuPay.Size = new System.Drawing.Size(180, 24);
            this.mnuPay.Text = "Thanh toán";
            this.mnuPay.Click += new System.EventHandler(this.mnuPay_Click);
            // 
            // mnuTransfer
            // 
            this.mnuTransfer.Name = "mnuTransfer";
            this.mnuTransfer.Size = new System.Drawing.Size(180, 24);
            this.mnuTransfer.Text = "Chuyển bàn";
            this.mnuTransfer.Click += new System.EventHandler(this.mnuTransfer_Click);
            // 
            // mnuNewTable
            // 
            this.mnuNewTable.Name = "mnuNewTable";
            this.mnuNewTable.Size = new System.Drawing.Size(180, 24);
            this.mnuNewTable.Text = "Nhập bàn";
            this.mnuNewTable.Click += new System.EventHandler(this.mnuNewTable_Click);

            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(12, 470);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(200, 16);
            this.lblSummary.TabIndex = 5;
            this.lblSummary.Text = "Tổng số bàn: 0  —  Đang dùng: 0  —  Còn trống: 0";

            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(884, 500);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.lvTables);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "Quản lý nhà hàng - Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.MainForm_Load);
        }

        #endregion
    }
}
