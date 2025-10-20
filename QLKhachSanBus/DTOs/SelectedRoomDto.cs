namespace QLKhachSanBus.DTOs
{
    /// <summary>
    /// Phòng ?ã ch?n ?? ??t cùng s? ngày thuê và giá t?i th?i ?i?m ??t.
    /// </summary>
    public class SelectedRoomDto
    {
        public string MaPhong { get; set; }
        public decimal GiaPhong { get; set; }
        public int SoNgayThue { get; set; }
        public decimal ThanhTien => GiaPhong * SoNgayThue;
    }
}
