namespace DoAnQLKhachSan
{
    partial class InvoiceForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.TextBox txtMaHD;
        private System.Windows.Forms.TextBox txtKhachHang;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.TextBox txtSoPhong;
        private System.Windows.Forms.TextBox txtNgayLap;
        private System.Windows.Forms.TextBox txtNgayNhan;
        private System.Windows.Forms.TextBox txtNgayTra;
        private System.Windows.Forms.TextBox txtHinhThucThanhToan;
        private System.Windows.Forms.TextBox txtTongTien;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.txtMaHD = new System.Windows.Forms.TextBox();
            this.txtKhachHang = new System.Windows.Forms.TextBox();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.txtSoPhong = new System.Windows.Forms.TextBox();
            this.txtNgayLap = new System.Windows.Forms.TextBox();
            this.txtNgayNhan = new System.Windows.Forms.TextBox();
            this.txtNgayTra = new System.Windows.Forms.TextBox();
            this.txtHinhThucThanhToan = new System.Windows.Forms.TextBox();
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 60;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this.pnlHeader.Controls.Add(this.lblTitle);
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Text = "?? Hoá ??n";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            // 
            // pnlBody
            // 
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Padding = new System.Windows.Forms.Padding(20);

            // Label and TextBox for Mã H?
            System.Windows.Forms.Label lblMaHD = new System.Windows.Forms.Label();
            lblMaHD.AutoSize = true; lblMaHD.Text = "Mã H?:"; lblMaHD.Location = new System.Drawing.Point(30, 33);
            this.txtMaHD.Location = new System.Drawing.Point(180, 30); this.txtMaHD.Size = new System.Drawing.Size(350, 24); this.txtMaHD.ReadOnly = true; this.txtMaHD.Name = "txtMaHD";
            this.pnlBody.Controls.Add(lblMaHD); this.pnlBody.Controls.Add(this.txtMaHD);

            // Label and TextBox for Khách hàng
            System.Windows.Forms.Label lblKhach = new System.Windows.Forms.Label();
            lblKhach.AutoSize = true; lblKhach.Text = "Khách hàng:"; lblKhach.Location = new System.Drawing.Point(30, 73);
            this.txtKhachHang.Location = new System.Drawing.Point(180, 70); this.txtKhachHang.Size = new System.Drawing.Size(350, 24); this.txtKhachHang.ReadOnly = true; this.txtKhachHang.Name = "txtKhachHang";
            this.pnlBody.Controls.Add(lblKhach); this.pnlBody.Controls.Add(this.txtKhachHang);

            // Label and TextBox for S?T
            System.Windows.Forms.Label lblSdt = new System.Windows.Forms.Label();
            lblSdt.AutoSize = true; lblSdt.Text = "S?T:"; lblSdt.Location = new System.Drawing.Point(30, 113);
            this.txtSoDienThoai.Location = new System.Drawing.Point(180, 110); this.txtSoDienThoai.Size = new System.Drawing.Size(350, 24); this.txtSoDienThoai.ReadOnly = true; this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.pnlBody.Controls.Add(lblSdt); this.pnlBody.Controls.Add(this.txtSoDienThoai);

            // Label and TextBox for S? phòng
            System.Windows.Forms.Label lblPhong = new System.Windows.Forms.Label();
            lblPhong.AutoSize = true; lblPhong.Text = "S? phòng:"; lblPhong.Location = new System.Drawing.Point(30, 153);
            this.txtSoPhong.Location = new System.Drawing.Point(180, 150); this.txtSoPhong.Size = new System.Drawing.Size(350, 24); this.txtSoPhong.ReadOnly = true; this.txtSoPhong.Name = "txtSoPhong";
            this.pnlBody.Controls.Add(lblPhong); this.pnlBody.Controls.Add(this.txtSoPhong);

            // Label and TextBox for Ngày l?p
            System.Windows.Forms.Label lblLap = new System.Windows.Forms.Label();
            lblLap.AutoSize = true; lblLap.Text = "Ngày l?p:"; lblLap.Location = new System.Drawing.Point(30, 193);
            this.txtNgayLap.Location = new System.Drawing.Point(180, 190); this.txtNgayLap.Size = new System.Drawing.Size(350, 24); this.txtNgayLap.ReadOnly = true; this.txtNgayLap.Name = "txtNgayLap";
            this.pnlBody.Controls.Add(lblLap); this.pnlBody.Controls.Add(this.txtNgayLap);

            // Label and TextBox for Nh?n
            System.Windows.Forms.Label lblNhan = new System.Windows.Forms.Label();
            lblNhan.AutoSize = true; lblNhan.Text = "Nh?n:"; lblNhan.Location = new System.Drawing.Point(30, 233);
            this.txtNgayNhan.Location = new System.Drawing.Point(180, 230); this.txtNgayNhan.Size = new System.Drawing.Size(350, 24); this.txtNgayNhan.ReadOnly = true; this.txtNgayNhan.Name = "txtNgayNhan";
            this.pnlBody.Controls.Add(lblNhan); this.pnlBody.Controls.Add(this.txtNgayNhan);

            // Label and TextBox for Tr?
            System.Windows.Forms.Label lblTra = new System.Windows.Forms.Label();
            lblTra.AutoSize = true; lblTra.Text = "Tr?:"; lblTra.Location = new System.Drawing.Point(30, 273);
            this.txtNgayTra.Location = new System.Drawing.Point(180, 270); this.txtNgayTra.Size = new System.Drawing.Size(350, 24); this.txtNgayTra.ReadOnly = true; this.txtNgayTra.Name = "txtNgayTra";
            this.pnlBody.Controls.Add(lblTra); this.pnlBody.Controls.Add(this.txtNgayTra);

            // Label and TextBox for HT thanh toán
            System.Windows.Forms.Label lblHT = new System.Windows.Forms.Label();
            lblHT.AutoSize = true; lblHT.Text = "HT thanh toán:"; lblHT.Location = new System.Drawing.Point(30, 313);
            this.txtHinhThucThanhToan.Location = new System.Drawing.Point(180, 310); this.txtHinhThucThanhToan.Size = new System.Drawing.Size(350, 24); this.txtHinhThucThanhToan.ReadOnly = true; this.txtHinhThucThanhToan.Name = "txtHinhThucThanhToan";
            this.pnlBody.Controls.Add(lblHT); this.pnlBody.Controls.Add(this.txtHinhThucThanhToan);

            // Label and TextBox for T?ng ti?n
            System.Windows.Forms.Label lblTong = new System.Windows.Forms.Label();
            lblTong.AutoSize = true; lblTong.Text = "T?ng ti?n:"; lblTong.Location = new System.Drawing.Point(30, 353);
            this.txtTongTien.Location = new System.Drawing.Point(180, 350); this.txtTongTien.Size = new System.Drawing.Size(350, 24); this.txtTongTien.ReadOnly = true; this.txtTongTien.Name = "txtTongTien";
            this.pnlBody.Controls.Add(lblTong); this.pnlBody.Controls.Add(this.txtTongTien);

            // 
            // InvoiceForm
            // 
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ClientSize = new System.Drawing.Size(620, 480);
            this.Text = "Hoá ??n";
            this.Load += new System.EventHandler(this.InvoiceForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
