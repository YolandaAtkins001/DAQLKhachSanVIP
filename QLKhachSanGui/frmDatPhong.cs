using QLKhachSanBus.DTOs;
using QLKhachSanBus.Services;
using QLKhachSanBus.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using System.Drawing.Printing;

namespace lab05.GUI
{
    public partial class frmDatPhong : Form
    {
        public class Phong
        {
            public string MaPhong { get; set; }
            public string LoaiPhong { get; set; }
            public decimal GiaPhong { get; set; }
            public string TrangThai { get; set; } // "Trống", "Đã book", "Có khách"
            public int SoNgayO { get; set; } // Số ngày ở (nếu có khách)
            public DateTime? NgayCheckOut { get; set; }
            public string TenKhachHang { get; set; }
            public string SoDienThoai { get; set; }
            public Panel CardControl { get; set; }
            public bool IsSelected { get; set; } // đánh dấu đã chọn để vẽ viền
        }

        public class PhongDat
        {
            public string MaPhong { get; set; }
            public decimal GiaPhong { get; set; }
            public int SoNgayThue { get; set; }
            public decimal ThanhTien => GiaPhong * SoNgayThue;
        }

        private readonly IRoomService _roomService;
        private readonly ICustomerService _customerService;
        private readonly IBookingService _bookingService;

        private List<Phong> _danhSachPhong;
        private List<PhongDat> _phongDat;
        private int _maKH;
        private ComboBox cboTang;
        private bool _isInitializing; // tránh chạy handler khi đang khởi tạo
        private bool _khachHangLocked; // đã xác định MaKH và khóa các trường nhập

        // DateTimePicker và Label đã được khai báo trong Designer

        public frmDatPhong(int maKH)
        {
            InitializeComponent();
            _maKH = maKH;
            _phongDat = new List<PhongDat>();
            _roomService = new RoomService();
            _customerService = new CustomerService();
            _bookingService = new BookingService();
        }

        private async void frmDatPhong_Load(object sender, EventArgs e)
        {
            // Cấu hình ràng buộc ngày
            if (dtpNgayNhan != null)
            {
                dtpNgayNhan.Value = DateTime.Today;
                dtpNgayNhan.MinDate = DateTime.Today;
                dtpNgayNhan.ValueChanged += (s, ee) =>
                {
                    if (dtpNgayTra != null && dtpNgayTra.Value.Date <= dtpNgayNhan.Value.Date)
                    {
                        dtpNgayTra.Value = dtpNgayNhan.Value.Date.AddDays(1);
                    }
                    if (dtpNgayTra != null) dtpNgayTra.MinDate = dtpNgayNhan.Value.Date.AddDays(1);
                    UpdateStayDaysUi();
                };
            }
            if (dtpNgayTra != null)
            {
                dtpNgayTra.Value = DateTime.Today.AddDays(1);
                dtpNgayTra.MinDate = DateTime.Today.AddDays(1);
                dtpNgayTra.ValueChanged += (s, ee) => UpdateStayDaysUi();
            }

            // Khởi tạo comboBox tầng (ít tốn CPU: không repaint nhiều)
            cboTang = new ComboBox
            {
                Name = "cboTang",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(20, 10),
                Width = 120
            };
            cboTang.SelectedIndexChanged += cboTang_SelectedIndexChanged;
            this.Controls.Add(cboTang);

            // Đăng ký auto-resolve MaKH khi NV nhập đầy đủ thông tin KH
            WireCustomerResolveHandlers();

            // Nếu Designer có TextBox 'txtMakH' dùng để hiện mã KH, đảm bảo chỉ hiển thị (cho phép select/copy)
            var tbMakH = FindControlRecursive(this, "txtMakH") as TextBox;
            if (tbMakH != null)
            {
                tbMakH.TabStop = false; // không vào khi tab
                tbMakH.ReadOnly = true; // không cho sửa nhưng cho chọn/copy
                tbMakH.Enabled = true;  // cho phép select/copy
                tbMakH.Text = _maKH > 0 ? _maKH.ToString() : "unknown";
            }

            // Gắn handler để khi số ngày thay đổi, chỉ cập nhật phòng đang hiển thị (không áp dụng cho tất cả)
            var tbSoNgay = FindControlRecursive(this, "txtSoNgayThue") as TextBox;
            if (tbSoNgay != null)
            {
                tbSoNgay.TextChanged += (s, ev) => UpdateSelectedRoomDays();
            }

            try
            {
                UseWaitCursor = true;
                _isInitializing = true;
                await LoadTangAsync();
                var selected = cboTang.SelectedItem != null ? cboTang.SelectedItem.ToString() : "Tất cả";
                await PopulateRoomsAsync(selected);
                LoadRooms();
                UpdateUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isInitializing = false;
                UseWaitCursor = false;
            }
        }

        private void WireCustomerResolveHandlers()
        {
            var boxes = new[] { FindControlRecursive(this, "txtHoTen") as TextBox,
                                FindControlRecursive(this, "txtSDT") as TextBox,
                                FindControlRecursive(this, "txtCCCD") as TextBox,
                                FindControlRecursive(this, "txtDiaChi") as TextBox };
            foreach (var tb in boxes)
            {
                if (tb != null)
                {
                    tb.Leave += (s, e) => TryResolveCustomerIdIfReady();
                    tb.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) TryResolveCustomerIdIfReady(); };
                }
            }
        }

        private async Task LoadTangAsync()
        {
            var tangs = await Task.Run(() => _roomService.GetFloorNames().ToList());
            cboTang.BeginUpdate();
            try
            {
                cboTang.Items.Clear();
                foreach (var tang in tangs)
                {
                    cboTang.Items.Add(tang);
                }
                if (cboTang.Items.Count > 0)
                {
                    cboTang.SelectedIndex = 0;
                }
            }
            finally
            {
                cboTang.EndUpdate();
            }
        }

        private async Task PopulateRoomsAsync(string floor)
        {
            _danhSachPhong = await Task.Run(() => _roomService.GetRoomsByFloor(string.IsNullOrWhiteSpace(floor) ? "Tất cả" : floor)
                .Select(p => new Phong
                {
                    MaPhong = p.MaPhong,
                    LoaiPhong = p.LoaiPhong,
                    GiaPhong = p.GiaPhong,
                    TrangThai = NormalizeStatus(p.TrangThai),
                    SoNgayO = p.SoNgayO ?? 0,
                    NgayCheckOut = p.NgayCheckOut,
                    TenKhachHang = p.TenKhachHang,
                    SoDienThoai = p.SoDienThoai
                }).ToList());
        }

        private void LoadRooms()
        {
            flpRooms.SuspendLayout();
            try
            {
                flpRooms.Controls.Clear();
                if (_danhSachPhong == null) return;
                foreach (var phong in _danhSachPhong)
                {
                    var card = CreateRoomCard(phong);
                    phong.CardControl = card;
                    flpRooms.Controls.Add(card);
                }
            }
            finally
            {
                flpRooms.ResumeLayout();
            }
        }

        private Panel CreateRoomCard(Phong phong)
        {
            var card = new Panel
            {
                Size = new Size(180, 200),
                Margin = new Padding(10),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Tag = phong
            };
            card.Paint += (s, e) =>
            {
                DrawCardShadow(e.Graphics, card);
                var model = card.Tag as Phong;
                var color = (model != null && model.IsSelected) ? Color.FromArgb(40, 167, 69) : Color.FromArgb(220, 220, 220);
                using (var pen = new Pen(color, 2))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawRectangle(pen, new Rectangle(1, 1, card.Width - 3, card.Height - 3));
                }
            };

            var pnlHeader = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(160, 24)
            };
            card.Controls.Add(pnlHeader);

            var statusText = NormalizeStatus(phong.TrangThai);

            var lblStatus = new Label
            {
                AutoSize = false,
                Text = statusText,
                Location = new Point(0, 0),
                Size = new Size(120, 24),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = GetStatusColor(statusText),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlHeader.Controls.Add(lblStatus);

            var statusDot = new Panel
            {
                Location = new Point(130, 7),
                Size = new Size(10, 10),
                BackColor = GetStatusColor(statusText)
            };
            statusDot.Paint += (s, e) =>
            {
                using (var b = new SolidBrush(statusDot.BackColor))
                    e.Graphics.FillEllipse(b, 0, 0, statusDot.Width - 1, statusDot.Height - 1);
            };
            pnlHeader.Controls.Add(statusDot);

            var pnlRoomNumber = new Panel
            {
                Location = new Point(10, 40),
                Size = new Size(160, 50),
                BackColor = GetRoomNumberColor(statusText)
            };
            pnlRoomNumber.Paint += (s, e) => DrawRoomNumberBlock(e.Graphics, pnlRoomNumber, phong.MaPhong);
            card.Controls.Add(pnlRoomNumber);

            var lblDetails = new Label
            {
                Location = new Point(10, 95),
                Size = new Size(160, 80),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(64, 64, 64),
                Text = GetRoomDetails(phong)
            };
            card.Controls.Add(lblDetails);

            card.Click += async (s, e) => await ToggleSelectRoomAsync(card);
            foreach (Control ctrl in card.Controls) ctrl.Click += async (s, e) => await ToggleSelectRoomAsync(card);

            UpdateCardSelectionStyle(card, _phongDat.Any(r => r.MaPhong == phong.MaPhong));
            return card;
        }

        private async Task ToggleSelectRoomAsync(Panel card)
        {
            var phong = card.Tag as Phong;
            if (phong == null) return;

            try
            {
                UseWaitCursor = true;
                // Query trạng thái ở thread nền để không block UI
                var status = await Task.Run(() => NormalizeStatus(_roomService.GetRoomStatusBySoPhong(phong.MaPhong)));
                phong.TrangThai = status;
            }
            finally
            {
                UseWaitCursor = false;
            }

            var normalized = NormalizeStatus(phong.TrangThai);
            if (normalized == "Đã book" || normalized == "Có khách")
            {
                var msg = normalized == "Có khách" ? "đang có khách" : "đã được đặt";
                MessageBox.Show($"Phòng {phong.MaPhong} {msg}!, trạng thái hiện tại: {normalized}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var existed = _phongDat.FirstOrDefault(x => x.MaPhong == phong.MaPhong);
            bool nowSelected;
            if (existed != null)
            {
                _phongDat.Remove(existed);
                nowSelected = false;
            }
            else
            {
                _phongDat.Add(new PhongDat
                {
                    MaPhong = phong.MaPhong,
                    GiaPhong = phong.GiaPhong,
                    SoNgayThue = 1
                });
                nowSelected = true;
            }

            UpdateDanhSachPhong();
            UpdateSelectionStyles();

            // Populate or clear the right-side room input controls
            var tbMa = FindControlRecursive(this, "txtMaPhong") as TextBox;
            var tbGia = FindControlRecursive(this, "txtGiaPhong") as TextBox;
            var tbNgay = FindControlRecursive(this, "txtSoNgayThue") as TextBox;

            if (nowSelected)
            {
                if (tbMa != null) tbMa.Text = phong.MaPhong;
                if (tbGia != null) tbGia.Text = phong.GiaPhong.ToString("N0");
                // Determine days: prefer explicit textbox value, otherwise calculated days
                int daysFromUi = 0;
                if (tbNgay != null) int.TryParse(tbNgay.Text, out daysFromUi);
                var soNgay = Math.Max(1, daysFromUi > 0 ? daysFromUi : CalculateStayDays());
                if (tbNgay != null) tbNgay.Text = soNgay.ToString();

                // Update the PhongDat entry we just added to use correct days
                var added = _phongDat.FirstOrDefault(p => p.MaPhong == phong.MaPhong);
                if (added != null) added.SoNgayThue = soNgay;
                UpdateDanhSachPhong();
            }
            else
            {
                // If user unselected and the fields show this room, clear them
                if (tbMa != null && tbMa.Text == phong.MaPhong)
                {
                    if (tbMa != null) tbMa.Text = string.Empty;
                    if (tbGia != null) tbGia.Text = string.Empty;
                    if (tbNgay != null) tbNgay.Text = string.Empty;
                }
            }
        }

        private async void cboTang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing) return;
            if (cboTang?.SelectedItem == null) return;
            string tangSelected = cboTang.SelectedItem.ToString();
            try
            {
                UseWaitCursor = true;
                await PopulateRoomsAsync(tangSelected);
                LoadRooms();
                UpdateRoomDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        // Added: handler for Designer wiring
        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRoomDisplay();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (!_khachHangLocked)
            {
                TryResolveCustomerIdIfReady();
            }
            if (_maKH <= 0)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng để lấy ID!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_phongDat.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một phòng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ngayNhan = dtpNgayNhan != null ? dtpNgayNhan.Value.Date : DateTime.Today;
            var ngayTra = dtpNgayTra != null ? dtpNgayTra.Value.Date : DateTime.Today.AddDays(_phongDat.Max(p => p.SoNgayThue));
            if (ngayTra <= ngayNhan)
            {
                MessageBox.Show("Ngày trả phải sau ngày nhận!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var totalAmount = _phongDat.Sum(p => p.ThanhTien);
            var message = $"Xác nhận đặt phòng cho khách hàng {_maKH}?\n\n";
            message += $"Nhận: {ngayNhan:dd/MM/yyyy}  |  Trả: {ngayTra:dd/MM/yyyy}\n";
            message += $"Số phòng: {_phongDat.Count}\n";
            message += $"Tổng tiền: {totalAmount:N0} VNĐ\n\n";
            message += "Danh sách phòng:\n";
            foreach (var phong in _phongDat)
            {
                message += $"- {phong.MaPhong}: {phong.SoNgayThue} ngày x {phong.GiaPhong:N0} = {phong.ThanhTien:N0} VNĐ\n";
            }

            var confirm = MessageBox.Show(message, "Xác nhận đặt phòng",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                var selectedRooms = _phongDat.Select(p => new SelectedRoomDto
                {
                    MaPhong = p.MaPhong,
                    GiaPhong = p.GiaPhong,
                    SoNgayThue = p.SoNgayThue
                }).ToList();

                var createdIds = _bookingService.BookRooms(_maKH, selectedRooms, ngayNhan, ngayTra, null);

                MessageBox.Show(
                    "Đặt phòng thành công! Hệ thống đã tạo hoá đơn tương ứng.", "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Mở xem hoá đơn đầu tiên ngay sau khi tạo
                if (createdIds != null && createdIds.Count > 0)
                {
                    using (var f = new DoAnQLKhachSan.InvoiceForm(createdIds.First()))
                    {
                        f.ShowDialog(this);
                    }
                }

                _phongDat.Clear();
                UpdateDanhSachPhong();
                ClearRoomInfo();

                var floor = cboTang?.SelectedItem?.ToString() ?? "Tất cả";
                // Refresh nhẹ nhàng để tránh giật lag
                Task.Run(async () =>
                {
                    await PopulateRoomsAsync(floor);
                    this.Invoke(new Action(() =>
                    {
                        LoadRooms();
                        UpdateRoomDisplay();
                    }));
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đặt phòng thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TryResolveCustomerIdIfReady()
        {
            // Allow repeated resolution so user can edit fields and re-resolve.
            var hoTen = (FindControlRecursive(this, "txtHoTen") as TextBox)?.Text.Trim() ?? string.Empty;
            var sdt = (FindControlRecursive(this, "txtSDT") as TextBox)?.Text.Trim() ?? string.Empty;
            var cccd = (FindControlRecursive(this, "txtCCCD") as TextBox)?.Text.Trim() ?? string.Empty;
            var diaChi = (FindControlRecursive(this, "txtDiaChi") as TextBox)?.Text.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(cccd) || string.IsNullOrEmpty(diaChi))
                return; // chưa đủ dữ liệu

            try
            {
                var id = _customerService.GetOrCreate(hoTen, sdt, cccd, diaChi);
                if (id > 0)
                {
                    _maKH = id;
                    // Do not lock inputs automatically so user can correct data if needed.
                    // _khachHangLocked = true;
                    // LockCustomerInputs(true);
                    TrySetCustomerIdToUi(_maKH);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xử lý khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LockCustomerInputs(bool locked)
        {
            var tbHoTen = FindControlRecursive(this, "txtHoTen") as TextBox;
            var tbSDT = FindControlRecursive(this, "txtSDT") as TextBox;
            var tbCCCD = FindControlRecursive(this, "txtCCCD") as TextBox;
            var tbDiaChi = FindControlRecursive(this, "txtDiaChi") as TextBox;
            if (tbHoTen != null) tbHoTen.ReadOnly = locked;
            if (tbSDT != null) tbSDT.ReadOnly = locked;
            if (tbCCCD != null) tbCCCD.ReadOnly = locked;
            if (tbDiaChi != null) tbDiaChi.ReadOnly = locked;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // btnThem reused as 'In hoá đơn' (print invoice)
            if (_phongDat == null || _phongDat.Count == 0)
            {
                MessageBox.Show("Không có phòng nào trong danh sách để in hoá đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ensure customer id exists
            if (_maKH <= 0)
            {
                MessageBox.Show("Vui lòng xác nhận thông tin khách hàng trước khi in hoá đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Build printable content
            var sb = new StringBuilder();
            sb.AppendLine("HÓA ĐƠN ĐẶT PHÒNG");
            sb.AppendLine("---------------------------");
            sb.AppendLine($"Mã KH: {_maKH}");
            var hoTen = (FindControlRecursive(this, "txtHoTen") as TextBox)?.Text ?? string.Empty;
            var sdt = (FindControlRecursive(this, "txtSDT") as TextBox)?.Text ?? string.Empty;
            sb.AppendLine($"Khách hàng: {hoTen}  -  {sdt}");
            sb.AppendLine($"Nhận: { (dtpNgayNhan?.Value.Date.ToString("dd/MM/yyyy") ?? "") }  |  Trả: { (dtpNgayTra?.Value.Date.ToString("dd/MM/yyyy") ?? "") }");
            sb.AppendLine();
            decimal total = 0m;
            foreach (var p in _phongDat)
            {
                sb.AppendLine($"- {p.MaPhong}: {p.SoNgayThue} ngày x {p.GiaPhong:N0} = {p.ThanhTien:N0} VNĐ");
                total += p.ThanhTien;
            }
            sb.AppendLine();
            sb.AppendLine($"Tổng: {total:N0} VNĐ");
            sb.AppendLine("---------------------------");

            // Print preview
            var printDoc = new PrintDocument();
            float y = 20f;
            printDoc.PrintPage += (ps, pe) =>
            {
                var font = new Font("Consolas", 10);
                var lines = sb.ToString().Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    pe.Graphics.DrawString(line, font, Brushes.Black, 20f, y);
                    y += font.GetHeight(pe.Graphics) + 2f;
                }
            };

            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = printDoc;
                preview.Width = 800;
                preview.Height = 600;
                preview.ShowDialog();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // btnXoa now acts as Reset: clear all inputs and selected rooms
            // Clear selected rooms
            _phongDat.Clear();
            UpdateDanhSachPhong();

            // Reset selection visuals
            UpdateSelectionStyles();

            // Clear room detail inputs
            ClearRoomInfo();

            // Clear customer inputs and id
            var tbHoTen = FindControlRecursive(this, "txtHoTen") as TextBox;
            var tbSDT = FindControlRecursive(this, "txtSDT") as TextBox;
            var tbCCCD = FindControlRecursive(this, "txtCCCD") as TextBox;
            var tbDiaChi = FindControlRecursive(this, "txtDiaChi") as TextBox;
            if (tbHoTen != null) { tbHoTen.Text = string.Empty; tbHoTen.ReadOnly = false; }
            if (tbSDT != null) { tbSDT.Text = string.Empty; tbSDT.ReadOnly = false; }
            if (tbCCCD != null) { tbCCCD.Text = string.Empty; tbCCCD.ReadOnly = false; }
            if (tbDiaChi != null) { tbDiaChi.Text = string.Empty; tbDiaChi.ReadOnly = false; }

            _maKH = 0;
            _khachHangLocked = false;

            // Reset display of customer id control if exists
            var tbMakH = FindControlRecursive(this, "txtMakH") as TextBox;
            if (tbMakH != null) tbMakH.Text = "unknown";

            var tbMaKH = FindControlRecursive(this, "txtMaKH") as TextBox;
            if (tbMaKH != null) tbMaKH.Text = string.Empty;

            // Reset date pickers to defaults
            if (dtpNgayNhan != null) dtpNgayNhan.Value = DateTime.Today;
            if (dtpNgayTra != null) dtpNgayTra.Value = DateTime.Today.AddDays(1);
            UpdateStayDaysUi();

            // Refresh rooms display to clear selection borders
            UpdateRoomDisplay();
        }

        private void UpdateUI()
        {
            UpdateRoomDisplay();
            UpdateDanhSachPhong();
        }

        private void UpdateRoomDisplay()
        {
            if (_danhSachPhong == null || tabControl == null) return;

            foreach (var phong in _danhSachPhong)
            {
                if (phong.CardControl != null)
                    phong.CardControl.Visible = false;
            }

            int idx = tabControl.SelectedIndex; // 0: Đã đặt, 1: Phòng trống, 2: Tất cả
            Func<string, bool> match;
            switch (idx)
            {
                case 0: // Đã đặt: coi như tất cả trạng thái không-trống (Đã book/Có khách/Bảo trì)
                    match = s =>
                    {
                        var n = NormalizeStatus(s);
                        return n != "Trống";
                    };
                    break;
                case 1: // Phòng trống
                    match = s => NormalizeStatus(s) == "Trống";
                    break;
                default: // Tất cả
                    match = s => true;
                    break;
            }

            foreach (var phong in _danhSachPhong)
            {
                if (phong.CardControl != null && match(phong.TrangThai))
                {
                    phong.CardControl.Visible = true;
                }
            }

            UpdateSelectionStyles();
        }

        private void UpdateSelectionStyles()
        {
            if (_danhSachPhong == null) return;
            foreach (var p in _danhSachPhong)
            {
                if (p.CardControl != null)
                {
                    var isSelected = _phongDat.Any(r => r.MaPhong == p.MaPhong);
                    UpdateCardSelectionStyle(p.CardControl, isSelected);
                }
            }
        }

        private void UpdateCardSelectionStyle(Panel card, bool selected)
        {
            card.Padding = new Padding(0);
            card.BorderStyle = BorderStyle.None;
            var phong = card.Tag as Phong;
            if (phong != null) phong.IsSelected = selected;
            card.BackColor = Color.White;
            card.Invalidate();
        }

        private Color GetStatusColor(string trangThai)
        {
            var s = NormalizeStatus(trangThai);
            switch (s)
            {
                case "Trống": return Color.FromArgb(40, 167, 69);
                case "Đã book": return Color.FromArgb(220, 53, 69);
                case "Có khách": return Color.FromArgb(255, 193, 7);
                case "Bảo trì": return Color.FromArgb(108, 117, 125); // Secondary gray
                default: return Color.Gray;
            }
        }

        private Color GetRoomNumberColor(string trangThai)
        {
            var s = NormalizeStatus(trangThai);
            switch (s)
            {
                case "Trống": return Color.FromArgb(230, 255, 230);
                case "Đã book": return Color.FromArgb(255, 230, 230);
                case "Có khách": return Color.FromArgb(255, 245, 200);
                case "Bảo trì": return Color.FromArgb(230, 230, 230);
                default: return Color.LightGray;
            }
        }

        // Re-added helper to avoid build error and ensure contrast for room number text
        private Color GetRoomNumberTextColor(Color backgroundColor)
        {
            var brightness = backgroundColor.GetBrightness();
            return brightness > 0.5f ? Color.Black : Color.White;
        }

        private string GetRoomDetails(Phong phong)
        {
            var s = NormalizeStatus(phong.TrangThai);
            if (s == "Trống")
            {
                return "---\n---\n---";
            }
            else
            {
                return $"Out: {phong.NgayCheckOut:dd/MM/yyyy}\nSố ngày: {phong.SoNgayO:D2}\n{phong.TenKhachHang} - {phong.SoDienThoai}";
            }
        }

        private int GetOrCreateKhachHang()
        {
            string hoTen = txtHoTen.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string cccd = txtCCCD.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(cccd) || string.IsNullOrEmpty(diaChi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return -1;
            }

            try
            {
                return _customerService.GetOrCreate(hoTen, sdt, cccd, diaChi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xử lý khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        private void ClearRoomInfo()
        {
            var tbMa = FindControlRecursive(this, "txtMaPhong") as TextBox;
            var tbGia = FindControlRecursive(this, "txtGiaPhong") as TextBox;
            var tbNgay = FindControlRecursive(this, "txtSoNgayThue") as TextBox;
            if (tbMa != null) tbMa.Text = string.Empty;
            if (tbGia != null) tbGia.Text = string.Empty;
            if (tbNgay != null) tbNgay.Text = string.Empty;
        }

        private void TrySetBookingIdToUi(int id)
        {
            // Không còn gán mã đặt phòng vào các textbox ID. Giữ nguyên để tương thích nếu chỗ khác gọi.
        }

        private bool SetTextIfExists(Control root, string name, string value)
        {
            var ctl = FindControlRecursive(root, name);
            if (ctl is TextBox tb)
            {
                // Hiển thị giá trị; textbox hiển thị readonly nhưng vẫn enabled để cho copy/select
                tb.ReadOnly = true;
                tb.TabStop = false;
                tb.Enabled = true;
                tb.Text = value;
                return true;
            }
            if (ctl is Label lb)
            {
                lb.Text = value;
                return true;
            }
            return false;
        }

        private void TrySetCustomerIdToUi(int id)
        {
            if (SetTextIfExists(this, "txtMaKH", id.ToString())) return;
            if (SetTextIfExists(this, "txtMakH", id.ToString())) return;
            if (SetTextIfExists(this, "lblMaKH", id.ToString())) return;
            if (SetTextIfExists(this, "txtIDKhach", id.ToString())) return;
            if (SetTextIfExists(this, "txtKhachId", id.ToString())) return;
        }

        private Control FindControlRecursive(Control root, string name)
        {
            if (root == null) return null;
            if (string.Equals(root.Name, name, StringComparison.OrdinalIgnoreCase))
                return root;
            foreach (Control child in root.Controls)
            {
                var found = FindControlRecursive(child, name);
                if (found != null) return found;
            }
            return null;
        }

        private void UpdateDanhSachPhong()
        {
            var txt = FindControlRecursive(this, "txtDanhSachPhong") as TextBox;
            if (txt == null)
                return;

            if (_phongDat == null || _phongDat.Count == 0)
            {
                txt.Text = string.Empty;
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("Danh sách phòng đã chọn:\n");
            decimal total = 0m;
            foreach (var p in _phongDat)
            {
                sb.AppendLine($"• {p.MaPhong}: {p.SoNgayThue} ngày x {p.GiaPhong:N0} VNĐ = {p.ThanhTien:N0} VNĐ");
                total += p.ThanhTien;
            }
            sb.AppendLine();
            sb.Append($"Tổng cộng: {total:N0} VNĐ");
            txt.Text = sb.ToString();
        }

        private void DrawCardShadow(Graphics g, Panel card)
        {
            var shadowRect = new Rectangle(3, 3, card.Width, card.Height);
            using (var shadowBrush = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
            {
                g.FillRectangle(shadowBrush, shadowRect);
            }
            var mainRect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            using (var mainBrush = new SolidBrush(card.BackColor))
            {
                g.FillRectangle(mainBrush, mainRect);
            }
            using (var borderPen = new Pen(Color.FromArgb(220, 220, 220), 1))
            {
                g.DrawRectangle(borderPen, mainRect);
            }
        }

        private void DrawRoomNumberBlock(Graphics g, Panel panel, string roomNumber)
        {
            var rect = new Rectangle(0, 0, panel.Width, panel.Height);
            using (var brush = new SolidBrush(panel.BackColor))
            {
                g.FillRectangle(brush, rect);
            }
            using (var font = new Font("Segoe UI", 16F, FontStyle.Bold))
            using (var textBrush = new SolidBrush(GetRoomNumberTextColor(panel.BackColor)))
            {
                var format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString(roomNumber, font, textBrush, rect, format);
            }
        }

        private string NormalizeStatus(string s)
        {
            var t = (s ?? string.Empty).Trim();
            if (t.Length == 0) return t;

            var repaired = t.Replace('\uFFFD'.ToString(), ""); // remove replacement char if any
            repaired = System.Text.RegularExpressions.Regex.Replace(repaired, @"tr[\u001F\?\uFFFD]ng", "trong", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            repaired = System.Text.RegularExpressions.Regex.Replace(repaired, @"[\u001F\?\uFFFD]?ang[\s\?\uFFFD]*o?", "dang o", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            var lower = RemoveDiacritics(repaired).ToLowerInvariant();
            if (lower.Contains("trong")) return "Trống";
            if (lower.Contains("dang o") || lower.Contains("o ") || lower.Contains("co khach") || lower.Contains("cokhach")) return "Có khách";
            if (lower.Contains("bao tri") || lower.Contains("baotri")) return "Bảo trì";
            if (lower.Contains("da dat") || lower.Contains("dat") || lower.Contains("book")) return "Đã book";
            return repaired;
        }

        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }

        private void txtMaPhong_TextChanged(object sender, EventArgs e) { }
        private void lblThongTinPhong_Click(object sender, EventArgs e) { }
        private void lblGiaPhong_Click(object sender, EventArgs e) { }

        private void txtMaDatPhong_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblNgayNhan_Click(object sender, EventArgs e)
        {

        }

        private int CalculateStayDays()
        {
            try
            {
                if (dtpNgayNhan == null || dtpNgayTra == null) return 1;
                var days = (dtpNgayTra.Value.Date - dtpNgayNhan.Value.Date).Days;
                return Math.Max(1, days);
            }
            catch
            {
                return 1;
            }
        }

        private void UpdateStayDaysUi()
        {
            var tbNgay = FindControlRecursive(this, "txtSoNgayThue") as TextBox;
            if (tbNgay == null) return;
            tbNgay.Text = CalculateStayDays().ToString();
        }

        private void UpdateSelectedRoomDays()
        {
            // Update SoNgayThue only for the room currently shown in txtMaPhong
            var tbMa = FindControlRecursive(this, "txtMaPhong") as TextBox;
            var tbNgay = FindControlRecursive(this, "txtSoNgayThue") as TextBox;
            if (tbMa == null || tbNgay == null) return;
            var ma = tbMa.Text?.Trim();
            if (string.IsNullOrEmpty(ma)) return;
            if (!int.TryParse(tbNgay.Text, out int days) || days <= 0) return;

            var target = _phongDat?.FirstOrDefault(p => p.MaPhong == ma);
            if (target != null)
            {
                target.SoNgayThue = days;
                UpdateDanhSachPhong();
            }
        }

        // Adapter for renamed designer buttons
        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            // reuse existing print logic
            btnThem_Click(sender, e);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // reuse existing reset logic
            btnXoa_Click(sender, e);
        }
    }
}
