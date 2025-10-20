using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using QLKhachSanDAL.DATA;

namespace DoAnQLKhachSan
{
    public partial class CustomerForm : Form
    {
        private BindingList<KhachHang> _bindingList;
        private BindingSource _bs;

        public CustomerForm()
        {
            InitializeComponent();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadCustomers();
                dgvCustomers.ClearSelection();
                if (dgvCustomers.Rows.Count > 0)
                {
                    dgvCustomers.Rows[0].Selected = true;
                    PopulateDetailsFromCurrentRow();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("L?i t?i d? li?u khách hàng: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCustomers()
        {
            using (var db = new Model2())
            {
                var data = db.KhachHangs
                    .OrderByDescending(x => x.NgayDangKy)
                    .ToList();
                _bindingList = new BindingList<KhachHang>(data);
                _bs = new BindingSource { DataSource = _bindingList };
                dgvCustomers.AutoGenerateColumns = false;
                dgvCustomers.DataSource = _bs;
            }
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            PopulateDetailsFromCurrentRow();
        }

        private void PopulateDetailsFromCurrentRow()
        {
            if (dgvCustomers.CurrentRow == null || dgvCustomers.CurrentRow.DataBoundItem == null)
            {
                ClearDetails();
                return;
            }
            var kh = dgvCustomers.CurrentRow.DataBoundItem as KhachHang;
            if (kh == null) { ClearDetails(); return; }

            txtMaKH.Text = kh.MaKH.ToString();
            txtHoTen.Text = kh.HoTen ?? string.Empty;
            txtSoDienThoai.Text = kh.SoDienThoai ?? string.Empty;
            txtEmail.Text = kh.Email ?? string.Empty;
            txtCCCD.Text = kh.CCCD ?? string.Empty;
            txtDiaChi.Text = kh.DiaChi ?? string.Empty;
            txtNgayDangKy.Text = kh.NgayDangKy?.ToString("dd/MM/yyyy HH:mm") ?? string.Empty;
            txtMaRank.Text = kh.MaRank?.ToString() ?? string.Empty;
        }

        private void ClearDetails()
        {
            txtMaKH.Text = string.Empty;
            txtHoTen.Text = string.Empty;
            txtSoDienThoai.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtCCCD.Text = string.Empty;
            txtDiaChi.Text = string.Empty;
            txtNgayDangKy.Text = string.Empty;
            txtMaRank.Text = string.Empty;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không th? t?i l?i d? li?u: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new Model2())
                {
                    var cccd = txtCCCD.Text.Trim();
                    var sdt = txtSoDienThoai.Text.Trim();
                    // Tránh t?o trùng theo CCCD ho?c S?T
                    var existed = db.KhachHangs.FirstOrDefault(x => (!string.IsNullOrEmpty(cccd) && x.CCCD == cccd) || (!string.IsNullOrEmpty(sdt) && x.SoDienThoai == sdt));
                    if (existed != null)
                    {
                        MessageBox.Show("Khách hàng ?ã t?n t?i theo CCCD/S?T.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    var kh = new KhachHang
                    {
                        HoTen = txtHoTen.Text.Trim(),
                        SoDienThoai = sdt,
                        Email = txtEmail.Text.Trim(),
                        CCCD = cccd,
                        DiaChi = txtDiaChi.Text.Trim(),
                        NgayDangKy = DateTime.Now,
                        MaRank = ParseNullableInt(txtMaRank.Text.Trim())
                    };
                    db.KhachHangs.Add(kh);
                    db.SaveChanges();
                }
                LoadCustomers();
                MessageBox.Show("Thêm khách hàng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không th? thêm khách hàng: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMaKH.Text, out var id))
                {
                    MessageBox.Show("Vui lòng ch?n khách hàng c?n s?a.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                using (var db = new Model2())
                {
                    var kh = db.KhachHangs.FirstOrDefault(x => x.MaKH == id);
                    if (kh == null)
                    {
                        MessageBox.Show("Không tìm th?y khách hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    kh.HoTen = txtHoTen.Text.Trim();
                    kh.SoDienThoai = txtSoDienThoai.Text.Trim();
                    kh.Email = txtEmail.Text.Trim();
                    kh.CCCD = txtCCCD.Text.Trim();
                    kh.DiaChi = txtDiaChi.Text.Trim();
                    kh.MaRank = ParseNullableInt(txtMaRank.Text.Trim());
                    db.SaveChanges();
                }
                LoadCustomers();
                MessageBox.Show("C?p nh?t khách hàng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không th? c?p nh?t: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMaKH.Text, out var id))
                {
                    MessageBox.Show("Vui lòng ch?n khách hàng c?n xoá.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show("B?n có ch?c mu?n xoá khách hàng này?", "Xác nh?n", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                using (var db = new Model2())
                {
                    var kh = db.KhachHangs.FirstOrDefault(x => x.MaKH == id);
                    if (kh == null)
                    {
                        MessageBox.Show("Không tìm th?y khách hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    db.KhachHangs.Remove(kh);
                    db.SaveChanges();
                }
                LoadCustomers();
                MessageBox.Show("Xoá khách hàng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không th? xoá: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? ParseNullableInt(string input)
        {
            if (int.TryParse(input, out var v)) return v;
            return null;
        }
    }
}
