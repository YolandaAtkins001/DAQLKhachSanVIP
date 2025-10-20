using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using QLKhachSanBus.DTOs;
using QLKhachSanBus.Services.Interfaces;
using QLKhachSanDAL.DATA;
using System.Globalization;
using System.Text;

namespace QLKhachSanBus.Services
{
    public class RoomService : IRoomService
    {
        private const string Status_DaDat = "Da dat";
        private const string Status_DangO = "Dang o";

        public IEnumerable<string> GetFloorNames()
        {
            try
            {
                using (var db = new Model2())
                {
                    db.Database.CommandTimeout = 10; // tránh treo lâu n?u DB l?i
                    var names = db.Tangs
                        .AsNoTracking()
                        .OrderBy(t => t.TenTang)
                        .Select(t => t.TenTang)
                        .ToList();
                    names.Insert(0, "T?t c?");
                    return names;
                }
            }
            catch
            {
                return new List<string> { "T?t c?" };
            }
        }

        public IEnumerable<RoomDto> GetRoomsByFloor(string floorNameOrAll)
        {
            try
            {
                using (var db = new Model2())
                {
                    db.Database.CommandTimeout = 10;
                    var today = DateTime.Today;

                    var baseQuery = db.Phongs.AsNoTracking().AsQueryable();
                    if (!string.IsNullOrEmpty(floorNameOrAll) && floorNameOrAll != "T?t c?")
                    {
                        baseQuery = baseQuery.Where(p => p.Tang != null && p.Tang.TenTang == floorNameOrAll);
                    }

                    var phongs = baseQuery
                        .Select(p => new
                        {
                            p.MaPhong,
                            p.SoPhong,
                            p.LoaiPhong,
                            p.GiaTheoDem,
                            p.TinhTrang
                        })
                        .ToList();

                    var maPhongIds = phongs.Select(x => x.MaPhong).ToList();
                    var activeBookedSet = new HashSet<int>(
                        db.DatPhongs
                          .Where(dp => maPhongIds.Contains(dp.MaPhong)
                                    && (dp.TrangThai == Status_DaDat || dp.TrangThai == "?ã ??t" || dp.TrangThai == Status_DangO || dp.TrangThai == "?ang ?")
                                    && DbFunctions.TruncateTime(dp.NgayNhan) <= today
                                    && (dp.NgayTra == null || DbFunctions.TruncateTime(dp.NgayTra) >= today))
                          .Select(dp => dp.MaPhong)
                          .Distinct()
                          .ToList()
                    );

                    var list = phongs
                        .Select(x => new RoomDto
                        {
                            MaPhong = x.SoPhong,
                            LoaiPhong = x.LoaiPhong,
                            GiaPhong = x.GiaTheoDem,
                            TrangThai = MapEffectiveStatus(x.TinhTrang, x.MaPhong, activeBookedSet)
                        })
                        .ToList();

                    return list;
                }
            }
            catch
            {
                return new List<RoomDto>();
            }
        }

        // L?y tr?c ti?p tr?ng thái (TinhTrang) theo SoPhong và k?t h?p tình tr?ng ??t phòng còn hi?u l?c
        public string GetRoomStatusBySoPhong(string soPhong)
        {
            if (string.IsNullOrWhiteSpace(soPhong)) return "Tr?ng";
            try
            {
                using (var db = new Model2())
                {
                    db.Database.CommandTimeout = 10;
                    var today = DateTime.Today;

                    var info = db.Phongs
                        .AsNoTracking()
                        .Where(p => p.SoPhong == soPhong)
                        .Select(p => new { p.MaPhong, p.TinhTrang })
                        .FirstOrDefault();
                    if (info == null) return "Tr?ng";

                    var hasActiveBooking = db.DatPhongs.Any(dp => dp.MaPhong == info.MaPhong
                        && (dp.TrangThai == Status_DaDat || dp.TrangThai == "?ã ??t" || dp.TrangThai == Status_DangO || dp.TrangThai == "?ang ?")
                        && DbFunctions.TruncateTime(dp.NgayNhan) <= today
                        && (dp.NgayTra == null || DbFunctions.TruncateTime(dp.NgayTra) >= today));

                    return MapEffectiveStatus(info.TinhTrang, info.MaPhong, hasActiveBooking ? new HashSet<int> { info.MaPhong } : new HashSet<int>());
                }
            }
            catch
            {
                return "Tr?ng";
            }
        }

        private string MapEffectiveStatus(string tinhTrang, int maPhong, HashSet<int> activeBookedSet)
        {
            var tt = (tinhTrang ?? string.Empty).Trim();
            var lower = RemoveDiacritics(tt).ToLowerInvariant();
            if (lower.Contains("dang o") || lower.Contains("o ")) return "Có khách";
            if (activeBookedSet != null && activeBookedSet.Contains(maPhong)) return "?ã book";
            return "Tr?ng";
        }

        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var result = new StringBuilder();
            foreach (var c in normalizedString)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    result.Append(c);
                }
            }
            return result.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
