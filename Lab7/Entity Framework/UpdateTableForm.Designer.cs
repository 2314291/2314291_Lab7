namespace Entity_Framework
{
    partial class UpdateTableForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudSeats;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbbStatus;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbbHall;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.nudSeats = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.cbbStatus = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbbHall = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeats)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Text = "Mã số:";
            this.label1.Location = new System.Drawing.Point(12, 20);
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(120, 17);
            this.txtId.ReadOnly = true;
            this.txtId.Width = 80;
            // 
            // label2
            // 
            this.label2.Text = "Mã bàn:";
            this.label2.Location = new System.Drawing.Point(12, 55);
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(120, 52);
            this.txtCode.Width = 220;
            // 
            // label3
            // 
            this.label3.Text = "Tên bàn:";
            this.label3.Location = new System.Drawing.Point(12, 90);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(120, 87);
            this.txtName.Width = 220;
            // 
            // label4
            // 
            this.label4.Text = "Số ghế:";
            this.label4.Location = new System.Drawing.Point(12, 125);
            // 
            // nudSeats
            // 
            this.nudSeats.Location = new System.Drawing.Point(120, 122);
            this.nudSeats.Maximum = 100;
            this.nudSeats.Minimum = 1;
            this.nudSeats.Value = 4;
            // 
            // label5
            // 
            this.label5.Text = "Trạng thái:";
            this.label5.Location = new System.Drawing.Point(12, 160);
            // 
            // cbbStatus
            // 
            this.cbbStatus.Location = new System.Drawing.Point(120, 157);
            this.cbbStatus.Width = 220;
            this.cbbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbStatus.Items.AddRange(new object[] { "Trống", "Đang sử dụng" });
            // 
            // label6
            // 
            this.label6.Text = "Khu vực (Hall):";
            this.label6.Location = new System.Drawing.Point(12, 195);
            // 
            // cbbHall
            // 
            this.cbbHall.Location = new System.Drawing.Point(120, 192);
            this.cbbHall.Width = 220;
            this.cbbHall.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Lưu";
            this.btnSave.Location = new System.Drawing.Point(170, 240);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Thoát";
            this.btnCancel.Location = new System.Drawing.Point(265, 240);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // UpdateTableForm
            // 
            this.ClientSize = new System.Drawing.Size(360, 290);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudSeats);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cbbStatus);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cbbHall);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "UpdateTableForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cập nhật bàn";
            this.Load += new System.EventHandler(this.UpdateTableForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudSeats)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
