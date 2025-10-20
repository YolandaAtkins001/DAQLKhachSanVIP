using System;
using System.Collections.Generic;
using QLKhachSanBus.DTOs;

namespace QLKhachSanBus.Services.Interfaces
{
    public interface IBookingService
    {
        // ??t nhi?u phòng cho m?t khách hàng, tr? v? mã ??t phòng ?ã t?o
        // Chú ý: tu? thi?t k? database, m?i phòng có m?t b?n ghi ??t phòng riêng
        IList<int> BookRooms(int maKh, IEnumerable<SelectedRoomDto> rooms, DateTime ngayNhan, DateTime ngayTra, int? maNhanVien = null);
    }
}
