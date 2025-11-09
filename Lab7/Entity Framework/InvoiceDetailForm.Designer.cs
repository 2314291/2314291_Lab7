using System.Windows.Forms;

namespace Entity_Framework
{
    partial class InvoiceDetailForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cbTable;
        private System.Windows.Forms.ComboBox cbFood;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.ListView lvDetails;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTable;
        private System.Windows.Forms.Label lblFood;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.Label lblInvoiceName;
        private System.Windows.Forms.TextBox txtInvoiceName;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cbTable = new System.Windows.Forms.ComboBox();
            this.cbFood = new System.Windows.Forms.ComboBox();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lvDetails = new System.Windows.Forms.ListView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTable = new System.Windows.Forms.Label();
            this.lblFood = new System.Windows.Forms.Label();
            this.lblQty = new System.Windows.Forms.Label();
            this.lblInvoiceName = new System.Windows.Forms.Label();
            this.txtInvoiceName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTableCode = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // cbTable
            // 
            this.cbTable.Location = new System.Drawing.Point(100, 18);
            this.cbTable.Name = "cbTable";
            this.cbTable.Size = new System.Drawing.Size(200, 24);
            this.cbTable.TabIndex = 1;
            this.cbTable.SelectedIndexChanged += new System.EventHandler(this.cbTable_SelectedIndexChanged);
            // 
            // cbFood
            // 
            this.cbFood.Location = new System.Drawing.Point(100, 58);
            this.cbFood.Name = "cbFood";
            this.cbFood.Size = new System.Drawing.Size(200, 24);
            this.cbFood.TabIndex = 5;
            // 
            // numQuantity
            // 
            this.numQuantity.Location = new System.Drawing.Point(405, 56);
            this.numQuantity.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(120, 22);
            this.numQuantity.TabIndex = 7;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lvDetails
            // 
            this.lvDetails.FullRowSelect = true;
            this.lvDetails.HideSelection = false;
            this.lvDetails.Location = new System.Drawing.Point(20, 100);
            this.lvDetails.Name = "lvDetails";
            this.lvDetails.Size = new System.Drawing.Size(800, 280);
            this.lvDetails.TabIndex = 10;
            this.lvDetails.UseCompatibleStateImageBehavior = false;
            this.lvDetails.View = System.Windows.Forms.View.Details;
            this.lvDetails.Columns.Add("ID", 50, HorizontalAlignment.Left);
            this.lvDetails.Columns.Add("Tên món", 200, HorizontalAlignment.Left);
            this.lvDetails.Columns.Add("Số lượng", 100, HorizontalAlignment.Center);
            this.lvDetails.Columns.Add("Đơn giá", 100, HorizontalAlignment.Right);
            this.lvDetails.Columns.Add("Thành tiền", 120, HorizontalAlignment.Right);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(640, 55);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(720, 55);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(640, 400);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(740, 400);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 13;
            this.btnExit.Text = "Thoát";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(20, 400);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(400, 30);
            this.lblTotal.TabIndex = 11;
            this.lblTotal.Text = "Tổng tiền: 0 đ";
            // 
            // lblTable
            // 
            this.lblTable.Location = new System.Drawing.Point(20, 20);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(37, 23);
            this.lblTable.TabIndex = 0;
            this.lblTable.Text = "Bàn:";
            // 
            // lblFood
            // 
            this.lblFood.Location = new System.Drawing.Point(20, 60);
            this.lblFood.Name = "lblFood";
            this.lblFood.Size = new System.Drawing.Size(56, 23);
            this.lblFood.TabIndex = 4;
            this.lblFood.Text = "Món ăn:";
            // 
            // lblQty
            // 
            this.lblQty.Location = new System.Drawing.Point(320, 60);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(74, 23);
            this.lblQty.TabIndex = 6;
            this.lblQty.Text = "Số lượng:";
            // 
            // lblInvoiceName
            // 
            this.lblInvoiceName.Location = new System.Drawing.Point(511, 21);
            this.lblInvoiceName.Name = "lblInvoiceName";
            this.lblInvoiceName.Size = new System.Drawing.Size(90, 23);
            this.lblInvoiceName.TabIndex = 2;
            this.lblInvoiceName.Text = "Tên hóa đơn:";
            // 
            // txtInvoiceName
            // 
            this.txtInvoiceName.Location = new System.Drawing.Point(615, 20);
            this.txtInvoiceName.Name = "txtInvoiceName";
            this.txtInvoiceName.Size = new System.Drawing.Size(200, 22);
            this.txtInvoiceName.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(320, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "TableCode";
            // 
            // txtTableCode
            // 
            this.txtTableCode.Location = new System.Drawing.Point(405, 20);
            this.txtTableCode.Name = "txtTableCode";
            this.txtTableCode.ReadOnly = true;
            this.txtTableCode.Size = new System.Drawing.Size(100, 22);
            this.txtTableCode.TabIndex = 14;
            // 
            // InvoiceDetailForm
            // 
            this.ClientSize = new System.Drawing.Size(850, 450);
            this.Controls.Add(this.txtTableCode);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTable);
            this.Controls.Add(this.cbTable);
            this.Controls.Add(this.lblInvoiceName);
            this.Controls.Add(this.txtInvoiceName);
            this.Controls.Add(this.lblFood);
            this.Controls.Add(this.cbFood);
            this.Controls.Add(this.lblQty);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lvDetails);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnExit);
            this.Name = "InvoiceDetailForm";
            this.Text = "Chi tiết hóa đơn";
            this.Load += new System.EventHandler(this.InvoiceDetailForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTableCode;
    }
}
