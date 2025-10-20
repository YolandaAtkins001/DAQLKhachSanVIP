using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using QLKhachSanDAL.DATA;

namespace DoAnQLKhachSan
{
    public partial class InvoiceForm : Form
    {
        private readonly int _maDatPhong;

        public InvoiceForm(int maDatPhong)
        {
            _maDatPhong = maDatPhong;
            InitializeComponent();
        }

        private void InvoiceForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var db = new Model2())
                {
                    var data = (from hd in db.HoaDons
                                join dp in db.DatPhongs on hd.MaDatPhong equals dp.MaDatPhong
                                join kh in db.KhachHangs on dp.MaKH equals kh.MaKH
                                join p in db.Phongs on dp.MaPhong equals p.MaPhong
                                where hd.MaDatPhong == _maDatPhong
                                select new
                                {
                                    hd.MaHD,
                                    hd.NgayLap,
                                    hd.TongTien,
                                    hd.HinhThucThanhToan,
                                    KhachHang = kh.HoTen,
                                    SoDienThoai = kh.SoDienThoai,
                                    SoPhong = p.SoPhong,
                                    NgayNhan = dp.NgayNhan,
                                    NgayTra = dp.NgayTra
                                }).FirstOrDefault();

                    if (data == null)
                    {
                        MessageBox.Show("Không tìm thấy hoá đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                        return;
                    }

                    txtMaHD.Text = data.MaHD.ToString();
                    txtKhachHang.Text = data.KhachHang;
                    txtSoDienThoai.Text = data.SoDienThoai;
                    txtSoPhong.Text = data.SoPhong;
                    txtNgayLap.Text = (data.NgayLap ?? DateTime.Now).ToString("dd/MM/yyyy HH:mm");
                    txtNgayNhan.Text = data.NgayNhan.ToString("dd/MM/yyyy");
                    txtNgayTra.Text = (data.NgayTra ?? data.NgayNhan.AddDays(1)).ToString("dd/MM/yyyy");
                    txtHinhThucThanhToan.Text = data.HinhThucThanhToan ?? "Chua thanh toan";
                    txtTongTien.Text = string.Format("{0:N0} VNĐ", data.TongTien);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải hoá đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
