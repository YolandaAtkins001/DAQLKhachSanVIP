using System;
using System.Windows.Forms;
using buildgui;
using lab05.GUI;

namespace DoAnQLKhachSan
{
    public partial class MainForm : Form
    {
        private readonly string _username;
        private readonly string _role;

        public MainForm(string username, string role)
        {
            _username = username;
            _role = role;
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            if (this.lblWelcome != null)
            {
                this.lblWelcome.Text = $"Xin chào, {_username}{(string.IsNullOrWhiteSpace(_role) ? string.Empty : " (" + _role + ")")}";
            }

            // Allow account management for admin and manager roles
            bool canManageAccounts = string.Equals(_role, "manager", StringComparison.OrdinalIgnoreCase)
                                     || string.Equals(_role, "Quản lý", StringComparison.OrdinalIgnoreCase)
                                     || string.Equals(_role, "admin", StringComparison.OrdinalIgnoreCase)
                                     || string.Equals(_username, "admin", StringComparison.OrdinalIgnoreCase);
            if (this.btnAccount != null)
            {
                this.btnAccount.Visible = canManageAccounts;
            }
        }

        private void LoadChild(Form child)
        {
            if (this.panelContent == null)
            {
                child.Show();
                return;
            }
            this.panelContent.Controls.Clear();
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            this.panelContent.Controls.Add(child);
            child.Show();
        }

        private void btnBooking_Click(object sender, EventArgs e)
        {
            // Hiển thị frmDatPhong trong panelContent
            var datPhongForm = new frmDatPhong(1); // truyền mã khách hàng, có thể lấy từ context
            LoadChild(datPhongForm);
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tính năng Quản lý phòng đang phát triển.");
            //try
            //{
            //    LoadChild(new RoomManagement());
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Không thể mở Quản lý phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            // Mở form Quản lý khách hàng với layout đồng nhất
            LoadChild(new CustomerForm());
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tính năng Hóa đơn/Thanh toán đang phát triển.");
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tính năng Báo cáo đang phát triển.");
            //LoadChild(new DoAnQLKhachSan.Views.FormReportRevenue());
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tính năng Quản trị tài khoản đang phát triển.");
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tính năng Đổi mật khẩu đang phát triển.");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();
                var login = new loginform();
                login.FormClosed += (s, _) => this.Close();
                login.Show();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

            //this.reportViewer1.RefreshReport();
            //this.reportViewer2.RefreshReport();
        }
    }
}
