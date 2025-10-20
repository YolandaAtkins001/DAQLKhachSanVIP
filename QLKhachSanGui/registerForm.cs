using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Linq;
using QLKhachSanDAL.DATA;

namespace buildgui
{
    public partial class registerForm : Form
    {
        private bool _isUsernamePlaceholder = true;
        private bool _isPasswordPlaceholder = true;
        private bool _isConfirmPasswordPlaceholder = true;
        private bool _isPhonePlaceholder = true;

        public registerForm()
        {
            InitializeComponent();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            // Thiết lập placeholder cho các textbox
            SetupPlaceholders();

            // Vẽ icons đơn giản cho các PictureBox
            DrawUserIcon();
            DrawPasswordIcon();
            DrawConfirmPasswordIcon();
            DrawPhoneIcon();
            DrawPositionIcon();

            // Thiết lập border radius cho các panel
            SetupRoundedPanels();

            // Load dữ liệu chức vụ
            LoadPositions();
        }

        private void SetupPlaceholders()
        {
            txtUsername.ForeColor = Color.Gray;
            txtPassword.ForeColor = Color.Gray;
            txtConfirmPassword.ForeColor = Color.Gray;
            txtPhone.ForeColor = Color.Gray;
        }

        private void DrawUserIcon()
        {
            var bmp = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.FillEllipse(new SolidBrush(Color.FromArgb(100, 100, 100)), 3, 2, 14, 14);
                g.FillRectangle(new SolidBrush(Color.FromArgb(100, 100, 100)), 5, 12, 10, 6);
            }
            picUserIcon.Image = bmp;
        }

        private void DrawPasswordIcon()
        {
            var bmp = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.FillRectangle(new SolidBrush(Color.FromArgb(100, 100, 100)), 5, 8, 10, 8);
                g.DrawArc(new Pen(Color.FromArgb(100, 100, 100), 2), 8, 5, 4, 4, 0, 180);
            }
            picPasswordIcon.Image = bmp;
        }

        private void DrawConfirmPasswordIcon()
        {
            var bmp = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.FillRectangle(new SolidBrush(Color.FromArgb(100, 100, 100)), 5, 8, 10, 8);
                g.DrawArc(new Pen(Color.FromArgb(100, 100, 100), 2), 8, 5, 4, 4, 0, 180);
                // Thêm dấu tick để phân biệt
                g.DrawLine(new Pen(Color.FromArgb(100, 100, 100), 2), 12, 10, 14, 12);
                g.DrawLine(new Pen(Color.FromArgb(100, 100, 100), 2), 14, 12, 16, 8);
            }
            picConfirmPasswordIcon.Image = bmp;
        }

        private void DrawPhoneIcon()
        {
            var bmp = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                // Vẽ điện thoại đơn giản
                g.FillRectangle(new SolidBrush(Color.FromArgb(100, 100, 100)), 4, 6, 12, 8);
                g.FillRectangle(new SolidBrush(Color.FromArgb(100, 100, 100)), 6, 4, 8, 2);
                g.FillRectangle(new SolidBrush(Color.FromArgb(100, 100, 100)), 6, 14, 8, 2);
            }
            picPhoneIcon.Image = bmp;
        }

        private void DrawPositionIcon()
        {
            var bmp = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                // Vẽ icon chức vụ (mũ/crown)
                g.FillPolygon(new SolidBrush(Color.FromArgb(100, 100, 100)),
                    new Point[] { new Point(10, 2), new Point(6, 8), new Point(8, 8), new Point(8, 16), new Point(12, 16), new Point(12, 8), new Point(14, 8) });
            }
            picPositionIcon.Image = bmp;
        }

        private void SetupRoundedPanels()
        {
            pnlUsername.Paint += (s, e) => DrawRoundedPanel(e.Graphics, pnlUsername, Color.White);
            pnlPassword.Paint += (s, e) => DrawRoundedPanel(e.Graphics, pnlPassword, Color.White);
            pnlConfirmPassword.Paint += (s, e) => DrawRoundedPanel(e.Graphics, pnlConfirmPassword, Color.White);
            pnlPhone.Paint += (s, e) => DrawRoundedPanel(e.Graphics, pnlPhone, Color.White);
            pnlPosition.Paint += (s, e) => DrawRoundedPanel(e.Graphics, pnlPosition, Color.White);
        }

        private void DrawRoundedPanel(Graphics g, Panel panel, Color color)
        {
            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            var path = GetRoundedRectanglePath(rect, 8);

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.FillPath(new SolidBrush(color), path);
            g.DrawPath(new Pen(Color.FromArgb(200, 200, 200), 1), path);
        }

        private System.Drawing.Drawing2D.GraphicsPath GetRoundedRectanglePath(Rectangle rect, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            return path;
        }

        private void LoadPositions()
        {
            cboPosition.Items.AddRange(new string[] { "Quản lý", "Nhân viên" });
            cboPosition.SelectedIndex = 0;
        }

        // Username events
        private void txtUsername_Enter(object sender, EventArgs e)
        {
            if (_isUsernamePlaceholder)
            {
                txtUsername.Text = "";
                txtUsername.ForeColor = Color.Black;
                _isUsernamePlaceholder = false;
            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtUsername.Text = "Tên đăng nhập";
                txtUsername.ForeColor = Color.Gray;
                _isUsernamePlaceholder = true;
            }
        }

        // Password events
        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (_isPasswordPlaceholder)
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.Black;
                _isPasswordPlaceholder = false;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.Text = "*****";
                txtPassword.ForeColor = Color.Gray;
                _isPasswordPlaceholder = true;
            }
        }

        // Confirm Password events
        private void txtConfirmPassword_Enter(object sender, EventArgs e)
        {
            if (_isConfirmPasswordPlaceholder)
            {
                txtConfirmPassword.Text = "";
                txtConfirmPassword.ForeColor = Color.Black;
                _isConfirmPasswordPlaceholder = false;
            }
        }

        private void txtConfirmPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                txtConfirmPassword.Text = "*****";
                txtConfirmPassword.ForeColor = Color.Gray;
                _isConfirmPasswordPlaceholder = true;
            }
        }

        // Phone events
        private void txtPhone_Enter(object sender, EventArgs e)
        {
            if (_isPhonePlaceholder)
            {
                txtPhone.Text = "";
                txtPhone.ForeColor = Color.Black;
                _isPhonePlaceholder = false;
            }
        }

        private void txtPhone_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                txtPhone.Text = "0123456789";
                txtPhone.ForeColor = Color.Gray;
                _isPhonePlaceholder = true;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            var username = _isUsernamePlaceholder ? "" : txtUsername.Text.Trim();
            var password = _isPasswordPlaceholder ? "" : txtPassword.Text.Trim();
            var confirmPassword = _isConfirmPasswordPlaceholder ? "" : txtConfirmPassword.Text.Trim();
            var phone = _isPhonePlaceholder ? "" : txtPhone.Text.Trim();
            var position = cboPosition.SelectedItem as string;

            // Kiểm tra mật khẩu khớp
            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu và xác nhận mật khẩu không khớp!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtConfirmPassword.Focus();
                return;
            }

            // Kiểm tra username đã tồn tại trong database
            using (var db = new Model2())
            {
                if (db.TaiKhoans.Any(tk => tk.TenDangNhap == username))
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUsername.Focus();
                    return;
                }                   

                // Đăng ký tài khoản mới
                var newAccount = new TaiKhoan
                {
                    TenDangNhap = username,
                    MatKhau = password,
                    VaiTro = position == "Quản lý" ? "Admin" : "NhanVien", // Đúng với constraint
                    TrangThai = true,
                    NgayTao = DateTime.Now
                };
                db.TaiKhoans.Add(newAccount);
                try
                {
                    db.SaveChanges();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    string errors = "";
                    foreach (var eve in ex.EntityValidationErrors)
                    {
                        foreach (var ve in eve.ValidationErrors)
                        {
                            errors += $"Property: {ve.PropertyName} Error: {ve.ErrorMessage}\n";
                        }
                    }
                    MessageBox.Show(errors, "Lỗi xác thực dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            MessageBox.Show($"Đăng ký thành công!\n\nTên đăng nhập: {username}\nChức vụ: {position}\nSố điện thoại: {phone}",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private bool ValidateInputs()
        {
            var username = _isUsernamePlaceholder ? "" : txtUsername.Text.Trim();
            var password = _isPasswordPlaceholder ? "" : txtPassword.Text.Trim();
            var confirmPassword = _isConfirmPasswordPlaceholder ? "" : txtConfirmPassword.Text.Trim();
            var phone = _isPhonePlaceholder ? "" : txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (username.Length < 3)
            {
                MessageBox.Show("Tên đăng nhập phải có ít nhất 3 ký tự.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Vui lòng xác nhận mật khẩu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }

            if (!IsValidPhoneNumber(phone))
            {
                MessageBox.Show("Số điện thoại không hợp lệ. Vui lòng nhập số điện thoại Việt Nam.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidPhoneNumber(string phone)
        {
            // Regex cho số điện thoại Việt Nam
            var phoneRegex = new Regex(@"^(0[3|5|7|8|9])[0-9]{8}$");
            return phoneRegex.IsMatch(phone);
        }

        private bool IsUsernameExists(string username)
        {
            // Giả lập kiểm tra username đã tồn tại
            // Trong thực tế, bạn sẽ kiểm tra với database
            var existingUsernames = new string[] { "admin", "user", "test", "nguyenthao" };
            return Array.Exists(existingUsernames, u => u.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        // Thêm hiệu ứng hover cho buttons
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Hiệu ứng hover cho button Register
            btnRegister.MouseEnter += (s, ev) => btnRegister.BackColor = Color.FromArgb(0, 120, 220);
            btnRegister.MouseLeave += (s, ev) => btnRegister.BackColor = Color.FromArgb(0, 100, 200);

            // Hiệu ứng hover cho button Cancel
            btnCancel.MouseEnter += (s, ev) => btnCancel.BackColor = Color.FromArgb(220, 220, 220);
            btnCancel.MouseLeave += (s, ev) => btnCancel.BackColor = Color.FromArgb(200, 200, 200);
        }
    }
}
