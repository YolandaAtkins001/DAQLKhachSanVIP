namespace lab05.GUI
{
    partial class frmDatPhong
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlTabContainer;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabDaDat;
        private System.Windows.Forms.TabPage tabPhongTrong;
        private System.Windows.Forms.TabPage tabTatCa;
        private System.Windows.Forms.FlowLayoutPanel flpRooms;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlFormContainer;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlCustomerInfo;
        private System.Windows.Forms.Label lblTENKH;
        public System.Windows.Forms.TextBox txtHoTen;
        public System.Windows.Forms.TextBox txtCCCD;
        public System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label label2; // SĐT label
        private System.Windows.Forms.Label label3; // Địa chỉ label
        private System.Windows.Forms.Label label4; // CCCD label
        private System.Windows.Forms.Panel pnlRoomList;
        private System.Windows.Forms.Label lblDanhSachPhong;
        private System.Windows.Forms.TextBox txtDanhSachPhong;
        private System.Windows.Forms.Panel pnlRoomInfo;
        private System.Windows.Forms.Label lblThongTinPhong;
        private System.Windows.Forms.Label lblMaPhong;
        private System.Windows.Forms.TextBox txtMaPhong;
        private System.Windows.Forms.Label lblGiaPhong;
        private System.Windows.Forms.TextBox txtGiaPhong;
        private System.Windows.Forms.Label lblSoNgayThue;
        private System.Windows.Forms.TextBox txtSoNgayThue;
        private System.Windows.Forms.Panel pnlButtonContainer;
        private System.Windows.Forms.Button btnInHoaDon;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnDangKy;
        // Added: design-time date pickers and labels
        private System.Windows.Forms.DateTimePicker dtpNgayNhan;
        private System.Windows.Forms.DateTimePicker dtpNgayTra;
        private System.Windows.Forms.Label lblNgayNhan;
        private System.Windows.Forms.Label lblNgayTra;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlFormContainer = new System.Windows.Forms.Panel();
            this.btnDangKy = new System.Windows.Forms.Button();
            this.pnlButtonContainer = new System.Windows.Forms.Panel();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnInHoaDon = new System.Windows.Forms.Button();
            this.pnlRoomInfo = new System.Windows.Forms.Panel();
            this.txtSoNgayThue = new System.Windows.Forms.TextBox();
            this.lblSoNgayThue = new System.Windows.Forms.Label();
            this.txtGiaPhong = new System.Windows.Forms.TextBox();
            this.lblGiaPhong = new System.Windows.Forms.Label();
            this.txtMaPhong = new System.Windows.Forms.TextBox();
            this.lblMaPhong = new System.Windows.Forms.Label();
            this.lblThongTinPhong = new System.Windows.Forms.Label();
            this.pnlRoomList = new System.Windows.Forms.Panel();
            this.txtDanhSachPhong = new System.Windows.Forms.TextBox();
            this.lblDanhSachPhong = new System.Windows.Forms.Label();
            this.pnlCustomerInfo = new System.Windows.Forms.Panel();
            this.dtpNgayTra = new System.Windows.Forms.DateTimePicker();
            this.lblNgayTra = new System.Windows.Forms.Label();
            this.dtpNgayNhan = new System.Windows.Forms.DateTimePicker();
            this.lblNgayNhan = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCCCD = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblTENKH = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlTabContainer = new System.Windows.Forms.Panel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabDaDat = new System.Windows.Forms.TabPage();
            this.tabPhongTrong = new System.Windows.Forms.TabPage();
            this.tabTatCa = new System.Windows.Forms.TabPage();
            this.flpRooms = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlMain.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlFormContainer.SuspendLayout();
            this.pnlButtonContainer.SuspendLayout();
            this.pnlRoomInfo.SuspendLayout();
            this.pnlRoomList.SuspendLayout();
            this.pnlCustomerInfo.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlTabContainer.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabTatCa.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlMain.Controls.Add(this.pnlRight);
            this.pnlMain.Controls.Add(this.pnlLeft);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1200, 700);
            this.pnlMain.TabIndex = 0;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.pnlFormContainer);
            this.pnlRight.Controls.Add(this.lblTitle);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(600, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(600, 700);
            this.pnlRight.TabIndex = 1;
            // 
            // pnlFormContainer
            // 
            this.pnlFormContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlFormContainer.Controls.Add(this.btnDangKy);
            this.pnlFormContainer.Controls.Add(this.pnlButtonContainer);
            this.pnlFormContainer.Controls.Add(this.pnlRoomInfo);
            this.pnlFormContainer.Controls.Add(this.pnlRoomList);
            this.pnlFormContainer.Controls.Add(this.pnlCustomerInfo);
            this.pnlFormContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFormContainer.Location = new System.Drawing.Point(0, 80);
            this.pnlFormContainer.Name = "pnlFormContainer";
            this.pnlFormContainer.Padding = new System.Windows.Forms.Padding(30);
            this.pnlFormContainer.Size = new System.Drawing.Size(600, 620);
            this.pnlFormContainer.TabIndex = 1;
            // 
            // btnDangKy
            // 
            this.btnDangKy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDangKy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));

            this.btnDangKy.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(115)))), ((int)(((byte)(28)))));
            this.btnDangKy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(163)))), ((int)(((byte)(40)))));
            this.btnDangKy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangKy.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnDangKy.ForeColor = System.Drawing.Color.White;
            this.btnDangKy.Location = new System.Drawing.Point(370, 546);
            this.btnDangKy.Name = "btnDangKy";
            this.btnDangKy.Size = new System.Drawing.Size(200, 50);
            this.btnDangKy.TabIndex = 4;
            this.btnDangKy.Text = "🏨 ĐẶT PHÒNG";
            this.btnDangKy.UseVisualStyleBackColor = false;
            this.btnDangKy.Click += new System.EventHandler(this.btnDangKy_Click);
            // 
            // pnlButtonContainer
            // 
            this.pnlButtonContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlButtonContainer.Controls.Add(this.btnReset);
            this.pnlButtonContainer.Controls.Add(this.btnInHoaDon);
            this.pnlButtonContainer.Location = new System.Drawing.Point(30, 480);
            this.pnlButtonContainer.Name = "pnlButtonContainer";
            this.pnlButtonContainer.Size = new System.Drawing.Size(540, 60);
            this.pnlButtonContainer.TabIndex = 3;
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(33)))), ((int)(((byte)(49)))));
            this.btnReset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(73)))), ((int)(((byte)(89)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(158, 15);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 35);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "🔄 Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnInHoaDon
            // 
            this.btnInHoaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnInHoaDon.FlatAppearance.BorderSize = 0;
            this.btnInHoaDon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(147)))), ((int)(((byte)(49)))));
            this.btnInHoaDon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(187)))), ((int)(((byte)(89)))));
            this.btnInHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInHoaDon.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnInHoaDon.ForeColor = System.Drawing.Color.White;
            this.btnInHoaDon.Location = new System.Drawing.Point(15, 15);
            this.btnInHoaDon.Name = "btnInHoaDon";
            this.btnInHoaDon.Size = new System.Drawing.Size(140, 35);
            this.btnInHoaDon.TabIndex = 0;
            this.btnInHoaDon.Text = "🖨️ In hoá đơn";
            this.btnInHoaDon.UseVisualStyleBackColor = false;
            this.btnInHoaDon.Click += new System.EventHandler(this.btnInHoaDon_Click);
            // 
            // pnlRoomInfo
            // 
            this.pnlRoomInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlRoomInfo.Controls.Add(this.txtSoNgayThue);
            this.pnlRoomInfo.Controls.Add(this.lblSoNgayThue);
            this.pnlRoomInfo.Controls.Add(this.txtGiaPhong);
            this.pnlRoomInfo.Controls.Add(this.lblGiaPhong);
            this.pnlRoomInfo.Controls.Add(this.txtMaPhong);
            this.pnlRoomInfo.Controls.Add(this.lblMaPhong);
            this.pnlRoomInfo.Controls.Add(this.lblThongTinPhong);
            this.pnlRoomInfo.Location = new System.Drawing.Point(30, 360);
            this.pnlRoomInfo.Name = "pnlRoomInfo";
            this.pnlRoomInfo.Padding = new System.Windows.Forms.Padding(20);
            this.pnlRoomInfo.Size = new System.Drawing.Size(540, 160);
            this.pnlRoomInfo.TabIndex = 2;
            // 
            // txtSoNgayThue
            // 
            this.txtSoNgayThue.BackColor = System.Drawing.Color.White;
            this.txtSoNgayThue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoNgayThue.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSoNgayThue.Location = new System.Drawing.Point(450, 50);
            this.txtSoNgayThue.Name = "txtSoNgayThue";
            this.txtSoNgayThue.Size = new System.Drawing.Size(87, 27);
            this.txtSoNgayThue.TabIndex = 6;
            // 
            // lblSoNgayThue
            // 
            this.lblSoNgayThue.AutoSize = true;
            this.lblSoNgayThue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSoNgayThue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.lblSoNgayThue.Location = new System.Drawing.Point(376, 52);
            this.lblSoNgayThue.Name = "lblSoNgayThue";
            this.lblSoNgayThue.Size = new System.Drawing.Size(68, 20);
            this.lblSoNgayThue.TabIndex = 5;
            this.lblSoNgayThue.Text = "Số ngày:";
            // 
            // txtGiaPhong
            // 
            this.txtGiaPhong.BackColor = System.Drawing.Color.White;
            this.txtGiaPhong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGiaPhong.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtGiaPhong.Location = new System.Drawing.Point(280, 50);
            this.txtGiaPhong.Name = "txtGiaPhong";
            this.txtGiaPhong.Size = new System.Drawing.Size(90, 27);
            this.txtGiaPhong.TabIndex = 4;
            // 
            // lblGiaPhong
            // 
            this.lblGiaPhong.AutoSize = true;
            this.lblGiaPhong.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGiaPhong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.lblGiaPhong.Location = new System.Drawing.Point(189, 52);
            this.lblGiaPhong.Name = "lblGiaPhong";
            this.lblGiaPhong.Size = new System.Drawing.Size(85, 20);
            this.lblGiaPhong.TabIndex = 3;
            this.lblGiaPhong.Text = "Giá phòng:";
            this.lblGiaPhong.Click += new System.EventHandler(this.lblGiaPhong_Click);
            // 
            // txtMaPhong
            // 
            this.txtMaPhong.BackColor = System.Drawing.Color.White;
            this.txtMaPhong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaPhong.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMaPhong.Location = new System.Drawing.Point(93, 50);
            this.txtMaPhong.Name = "txtMaPhong";
            this.txtMaPhong.Size = new System.Drawing.Size(90, 27);
            this.txtMaPhong.TabIndex = 2;
            this.txtMaPhong.TextChanged += new System.EventHandler(this.txtMaPhong_TextChanged);
            // 
            // lblMaPhong
            // 
            this.lblMaPhong.AutoSize = true;
            this.lblMaPhong.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMaPhong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.lblMaPhong.Location = new System.Drawing.Point(3, 50);
            this.lblMaPhong.Name = "lblMaPhong";
            this.lblMaPhong.Size = new System.Drawing.Size(84, 20);
            this.lblMaPhong.TabIndex = 1;
            this.lblMaPhong.Text = "Mã phòng:";
            // 
            // lblThongTinPhong
            // 
            this.lblThongTinPhong.AutoSize = true;
            this.lblThongTinPhong.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblThongTinPhong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.lblThongTinPhong.Location = new System.Drawing.Point(3, 9);
            this.lblThongTinPhong.Name = "lblThongTinPhong";
            this.lblThongTinPhong.Size = new System.Drawing.Size(190, 25);
            this.lblThongTinPhong.TabIndex = 0;
            this.lblThongTinPhong.Text = "🏠 Thông tin phòng";
            this.lblThongTinPhong.Click += new System.EventHandler(this.lblThongTinPhong_Click);
            // 
            // pnlRoomList
            // 
            this.pnlRoomList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlRoomList.Controls.Add(this.txtDanhSachPhong);
            this.pnlRoomList.Controls.Add(this.lblDanhSachPhong);
            this.pnlRoomList.Location = new System.Drawing.Point(30, 200);
            this.pnlRoomList.Name = "pnlRoomList";
            this.pnlRoomList.Padding = new System.Windows.Forms.Padding(20);
            this.pnlRoomList.Size = new System.Drawing.Size(540, 150);
            this.pnlRoomList.TabIndex = 1;
            // 
            // txtDanhSachPhong
            // 
            this.txtDanhSachPhong.BackColor = System.Drawing.Color.White;
            this.txtDanhSachPhong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDanhSachPhong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDanhSachPhong.Location = new System.Drawing.Point(20, 40);
            this.txtDanhSachPhong.Multiline = true;
            this.txtDanhSachPhong.Name = "txtDanhSachPhong";
            this.txtDanhSachPhong.ReadOnly = true;
            this.txtDanhSachPhong.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDanhSachPhong.Size = new System.Drawing.Size(500, 90);
            this.txtDanhSachPhong.TabIndex = 1;
            // 
            // lblDanhSachPhong
            // 
            this.lblDanhSachPhong.AutoSize = true;
            this.lblDanhSachPhong.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblDanhSachPhong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));

            this.lblDanhSachPhong.Location = new System.Drawing.Point(20, 10);
            this.lblDanhSachPhong.Name = "lblDanhSachPhong";
            this.lblDanhSachPhong.Size = new System.Drawing.Size(238, 25);
            this.lblDanhSachPhong.TabIndex = 0;
            this.lblDanhSachPhong.Text = "📋 Danh sách phòng thuê";
            // 
            // pnlCustomerInfo
            // 
            this.pnlCustomerInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlCustomerInfo.Controls.Add(this.dtpNgayTra);
            this.pnlCustomerInfo.Controls.Add(this.lblNgayTra);
            this.pnlCustomerInfo.Controls.Add(this.dtpNgayNhan);
            this.pnlCustomerInfo.Controls.Add(this.lblNgayNhan);
            this.pnlCustomerInfo.Controls.Add(this.txtDiaChi);
            this.pnlCustomerInfo.Controls.Add(this.label4);
            this.pnlCustomerInfo.Controls.Add(this.txtCCCD);
            this.pnlCustomerInfo.Controls.Add(this.label3);
            this.pnlCustomerInfo.Controls.Add(this.txtSDT);
            this.pnlCustomerInfo.Controls.Add(this.label2);
            this.pnlCustomerInfo.Controls.Add(this.txtHoTen);
            this.pnlCustomerInfo.Controls.Add(this.lblTENKH);
            this.pnlCustomerInfo.Location = new System.Drawing.Point(30, 30);
            this.pnlCustomerInfo.Name = "pnlCustomerInfo";
            this.pnlCustomerInfo.Padding = new System.Windows.Forms.Padding(20);
            this.pnlCustomerInfo.Size = new System.Drawing.Size(540, 160);
            this.pnlCustomerInfo.TabIndex = 0;
            // 
            // dtpNgayTra
            // 
            this.dtpNgayTra.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayTra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayTra.Location = new System.Drawing.Point(320, 83);
            this.dtpNgayTra.MinDate = new System.DateTime(2025, 10, 20, 0, 0, 0, 0);
            this.dtpNgayTra.Name = "dtpNgayTra";
            this.dtpNgayTra.Size = new System.Drawing.Size(120, 20);
            this.dtpNgayTra.TabIndex = 10;
            this.dtpNgayTra.Value = new System.DateTime(2025, 10, 20, 0, 0, 0, 0);
            // 
            // lblNgayTra
            // 
            this.lblNgayTra.AutoSize = true;
            this.lblNgayTra.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNgayTra.Location = new System.Drawing.Point(276, 83);
            this.lblNgayTra.Name = "lblNgayTra";
            this.lblNgayTra.Size = new System.Drawing.Size(34, 19);
            this.lblNgayTra.TabIndex = 8;
            this.lblNgayTra.Text = "Trả:";
            // 
            // dtpNgayNhan
            // 
            this.dtpNgayNhan.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayNhan.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayNhan.Location = new System.Drawing.Point(75, 83);
            this.dtpNgayNhan.MinDate = new System.DateTime(2025, 10, 19, 0, 0, 0, 0);
            this.dtpNgayNhan.Name = "dtpNgayNhan";
            this.dtpNgayNhan.Size = new System.Drawing.Size(120, 20);
            this.dtpNgayNhan.TabIndex = 9;
            // 
            // lblNgayNhan
            // 
            this.lblNgayNhan.AutoSize = true;
            this.lblNgayNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNgayNhan.Location = new System.Drawing.Point(21, 83);
            this.lblNgayNhan.Name = "lblNgayNhan";
            this.lblNgayNhan.Size = new System.Drawing.Size(48, 19);
            this.lblNgayNhan.TabIndex = 7;
            this.lblNgayNhan.Text = "Nhận:";
            this.lblNgayNhan.Click += new System.EventHandler(this.lblNgayNhan_Click);
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.BackColor = System.Drawing.Color.White;
            this.txtDiaChi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiaChi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDiaChi.Location = new System.Drawing.Point(420, 40);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(100, 27);
            this.txtDiaChi.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.label4.Location = new System.Drawing.Point(280, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "👤 CCCD:";
            // 
            // txtCCCD
            // 
            this.txtCCCD.BackColor = System.Drawing.Color.White;
            this.txtCCCD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCCCD.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCCCD.Location = new System.Drawing.Point(284, 40);
            this.txtCCCD.Name = "txtCCCD";
            this.txtCCCD.Size = new System.Drawing.Size(119, 27);
            this.txtCCCD.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.label3.Location = new System.Drawing.Point(416, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 20);
            this.label3.TabIndex = 10;
            this.label3.Text = "👤 Địa chỉ:";
            // 
            // txtSDT
            // 
            this.txtSDT.BackColor = System.Drawing.Color.White;
            this.txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSDT.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSDT.Location = new System.Drawing.Point(174, 40);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(100, 27);
            this.txtSDT.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.label2.Location = new System.Drawing.Point(170, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "👤 SĐT:";
            // 
            // txtHoTen
            // 
            this.txtHoTen.BackColor = System.Drawing.Color.White;
            this.txtHoTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtHoTen.Location = new System.Drawing.Point(20, 40);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(147, 27);
            this.txtHoTen.TabIndex = 1;
            // 
            // lblTENKH
            // 
            this.lblTENKH.AutoSize = true;
            this.lblTENKH.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTENKH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.lblTENKH.Location = new System.Drawing.Point(16, 17);
            this.lblTENKH.Name = "lblTENKH";
            this.lblTENKH.Size = new System.Drawing.Size(88, 20);
            this.lblTENKH.TabIndex = 0;
            this.lblTENKH.Text = "👤 Họ Tên:";
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 80);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🏨 ĐĂNG KÍ PHÒNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlLeft.Controls.Add(this.pnlTabContainer);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(600, 700);
            this.pnlLeft.TabIndex = 0;
            // 
            // pnlTabContainer
            // 
            this.pnlTabContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            // add flpRooms after the tab header so it stays visible while tabs filter content
            this.pnlTabContainer.Controls.Add(this.flpRooms);
            this.pnlTabContainer.Controls.Add(this.tabControl);
            this.pnlTabContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTabContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlTabContainer.Name = "pnlTabContainer";
            this.pnlTabContainer.Padding = new System.Windows.Forms.Padding(20);
            this.pnlTabContainer.Size = new System.Drawing.Size(600, 700);
            this.pnlTabContainer.TabIndex = 0;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabDaDat);
            this.tabControl.Controls.Add(this.tabPhongTrong);
            this.tabControl.Controls.Add(this.tabTatCa);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.tabControl.Location = new System.Drawing.Point(20, 20);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(560, 45);
            this.tabControl.TabIndex = 0;
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            // 
            // tabDaDat
            // 
            this.tabDaDat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(255)))));
            this.tabDaDat.Location = new System.Drawing.Point(4, 30);
            this.tabDaDat.Name = "tabDaDat";
            this.tabDaDat.Padding = new System.Windows.Forms.Padding(3);
            this.tabDaDat.Size = new System.Drawing.Size(552, 11);
            this.tabDaDat.TabIndex = 0;
            this.tabDaDat.Text = "🔒 Đã đặt";
            // 
            // tabPhongTrong
            // 
            this.tabPhongTrong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(255)))));
            this.tabPhongTrong.Location = new System.Drawing.Point(4, 30);
            this.tabPhongTrong.Name = "tabPhongTrong";
            this.tabPhongTrong.Padding = new System.Windows.Forms.Padding(3);
            this.tabPhongTrong.Size = new System.Drawing.Size(552, 11);
            this.tabPhongTrong.TabIndex = 1;
            this.tabPhongTrong.Text = "🟢 Phòng trống";
            // 
            // tabTatCa
            // 
            this.tabTatCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(255)))));
            this.tabTatCa.Location = new System.Drawing.Point(4, 30);
            this.tabTatCa.Name = "tabTatCa";
            this.tabTatCa.Padding = new System.Windows.Forms.Padding(3);
            this.tabTatCa.Size = new System.Drawing.Size(552, 11);
            this.tabTatCa.TabIndex = 2;
            this.tabTatCa.Text = "📋 Tất cả";
            // 
            // flpRooms
            // 
            this.flpRooms.AutoScroll = true;
            this.flpRooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.flpRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpRooms.Location = new System.Drawing.Point(20, 65);
            this.flpRooms.Name = "flpRooms";
            this.flpRooms.Padding = new System.Windows.Forms.Padding(15);
            this.flpRooms.Size = new System.Drawing.Size(560, 615);
            this.flpRooms.TabIndex = 1;
            // 
            // frmDatPhong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.pnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmDatPhong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng ký phòng";
            this.Load += new System.EventHandler(this.frmDatPhong_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlFormContainer.ResumeLayout(false);
            this.pnlButtonContainer.ResumeLayout(false);
            this.pnlRoomInfo.ResumeLayout(false);
            this.pnlRoomInfo.PerformLayout();
            this.pnlRoomList.ResumeLayout(false);
            this.pnlRoomList.PerformLayout();
            this.pnlCustomerInfo.ResumeLayout(false);
            this.pnlCustomerInfo.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlTabContainer.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        public System.Windows.Forms.TextBox txtSDT;
    }
}