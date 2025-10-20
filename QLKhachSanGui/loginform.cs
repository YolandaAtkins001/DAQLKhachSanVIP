using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using DoAnQLKhachSan;
namespace buildgui
{
    public partial class loginform : Form
    {
        private bool _isUsernamePlaceholder = true;
        private bool _isPasswordPlaceholder = true;

        public loginform()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Thiết lập placeholder cho các textbox
            SetupPlaceholders();

            // Vẽ icons đơn giản cho các PictureBox
            DrawUserIcon();
            DrawPasswordIcon();

            // Thiết lập border radius cho các panel (cần override Paint event)
            SetupRoundedPanels();
        }

        private void SetupPlaceholders()
        {
            txtUsername.ForeColor = Color.Gray;
            txtPassword.ForeColor = Color.Gray;
        }

        private void DrawUserIcon()
        {
            // Vẽ icon người dùng đơn giản
            var bmp = new Bitmap(30, 30);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Vẽ đầu (hình tròn)
                g.FillEllipse(new SolidBrush(Color.FromArgb(100, 100, 100)), 8, 5, 14, 14);

                // Vẽ thân (hình chữ nhật tròn)
                g.FillRectangle(new SolidBrush(Color.FromArgb(100, 100, 100)), 10, 18, 10, 8);
            }
            picUserIcon.Image = bmp;
        }

        private void DrawPasswordIcon()
        {
            // Vẽ icon khóa đơn giản
            var bmp = new Bitmap(30, 30);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Vẽ thân khóa
                g.FillRectangle(new SolidBrush(Color.FromArgb(100, 100, 100)), 8, 12, 14, 10);

                // Vẽ vòng khóa
                g.DrawArc(new Pen(Color.FromArgb(100, 100, 100), 2), 12, 8, 6, 6, 0, 180);
            }
            picPasswordIcon.Image = bmp;
        }

        private void SetupRoundedPanels()
        {
            // Thêm event Paint cho các panel để tạo border radius
            pnlUsername.Paint += (s, e) => DrawRoundedPanel(e.Graphics, pnlUsername, Color.White);
            pnlPassword.Paint += (s, e) => DrawRoundedPanel(e.Graphics, pnlPassword, Color.White);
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
                txtUsername.Text = "TRẦN NHƯ Ý";
                txtUsername.ForeColor = Color.Gray;
                _isUsernamePlaceholder = true;
            }
        }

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

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var username = _isUsernamePlaceholder ? "" : txtUsername.Text.Trim();
            var password = _isPasswordPlaceholder ? "" : txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // Xử lý đăng nhập
            if (ValidateLogin(username, password))
            {
                MessageBox.Show("Đăng nhập thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Lưu thông tin remember nếu được chọn
                if (chkRemember.Checked)
                {
                    SaveLoginInfo(username);
                }

                // Mở MainForm và ẩn form đăng nhập
                var role = GetUserRole(username); // Lấy role của người dùng sau khi đăng nhập thành công
                var mainForm = new MainForm(username, role); // Chuyển username và role cho MainForm
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Lỗi đăng nhập",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private bool ValidateLogin(string username, string password)
        {
            // Kết nối tới database qua QLKhachSanDAL
            try
            {
                using (var db = new QLKhachSanDAL.DATA.Model2())
                {
                    var user = db.TaiKhoans
                        .FirstOrDefault(tk => tk.TenDangNhap == username && tk.MatKhau == password && tk.TrangThai == true);
                    return user != null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void SaveLoginInfo(string username)
        {
            // Lưu thông tin đăng nhập vào registry hoặc file config
            // Ví dụ:
            try
            {
                Microsoft.Win32.Registry.SetValue(@"HKEY_CURRENT_USER\Software\LoginSystem",
                    "LastUsername", username);
            }
            catch
            {
                // Xử lý lỗi nếu không thể lưu vào registry
            }
        }

        // Thêm method để load thông tin đã lưu
        private void LoadSavedLoginInfo()
        {
            try
            {
                var savedUsername = Microsoft.Win32.Registry.GetValue(
                    @"HKEY_CURRENT_USER\Software\LoginSystem", "LastUsername", null) as string;

                if (!string.IsNullOrEmpty(savedUsername))
                {
                    txtUsername.Text = savedUsername;
                    txtUsername.ForeColor = Color.Black;
                    _isUsernamePlaceholder = false;
                    chkRemember.Checked = true;
                }
                
            }
            catch
            {
                // Bỏ qua lỗi
            }
        }

        // Override để thêm hiệu ứng hover cho button
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadSavedLoginInfo();

            // Thêm hiệu ứng hover
            btnLogin.MouseEnter += (s, ev) => btnLogin.BackColor = System.Drawing.Color.FromArgb(0, 120, 220);
            btnLogin.MouseLeave += (s, ev) => btnLogin.BackColor = System.Drawing.Color.FromArgb(0, 100, 200);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var f = new registerForm())
            {
                f.ShowDialog();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private string GetUserRole(string username)
        {
            // Truy vấn role từ bảng TaiKhoan
            try
            {
                using (var db = new QLKhachSanDAL.DATA.Model2())
                {
                    var user = db.TaiKhoans.FirstOrDefault(tk => tk.TenDangNhap == username && tk.TrangThai == true);
                    return user?.VaiTro ?? string.Empty;
                }
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
