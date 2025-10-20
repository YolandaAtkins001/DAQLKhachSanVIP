using System;

namespace QLKhachSanBus.DTOs
{
    /// <summary>
    /// Thông tin dùng ?? hi?n th? phòng cho UI
    /// </summary>
    public class RoomDto
    {
        public string MaPhong { get; set; }          // SoPhong
        public string LoaiPhong { get; set; }
        public decimal GiaPhong { get; set; }        // GiaTheoDem
        public string TrangThai { get; set; }        // "Tr?ng", "?ã book", "Có khách"

        // Thông tin b? sung khi ?ã ??t/có khách (tu? h? th?ng có d? li?u)
        public int? SoNgayO { get; set; }
        public DateTime? NgayCheckOut { get; set; }
        public string TenKhachHang { get; set; }
        public string SoDienThoai { get; set; }
    }
}
