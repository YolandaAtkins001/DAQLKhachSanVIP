using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Text;
using System.Text.RegularExpressions;
using QLKhachSanBus.DTOs;
using QLKhachSanBus.Services.Interfaces;
using QLKhachSanDAL.DATA;

namespace QLKhachSanBus.Services
{
    public class BookingService : IBookingService
    {
        private const string FallbackBooked = "Da dat"; // Fallback if cannot detect
        private const string Status_DangO_Ascii = "Dang o";

        public IList<int> BookRooms(int maKh, IEnumerable<SelectedRoomDto> rooms, DateTime ngayNhan, DateTime ngayTra, int? maNhanVien = null)
        {
            if (rooms == null) throw new ArgumentNullException(nameof(rooms));
            var roomList = rooms.ToList();
            if (roomList.Count == 0) throw new InvalidOperationException("Kh?ng c? ph?ng n?o ?? ??t.");

            using (var db = new Model2())
            using (var tx = db.Database.BeginTransaction())
            {
                try
                {
                    db.Database.CommandTimeout = 15;

                    // Tra c?u gi? tr? TrangThai h?p l? t? CHECK constraint cho t?ng b?ng
                    var bookedValueForDatPhong = DetectBookedStatusValue(db, "DatPhong") ?? FallbackBooked;
                    var bookedValueForPhong = DetectBookedStatusValue(db, "Phong") ?? bookedValueForDatPhong;

                    // X?c th?c kh?ch h?ng t?n t?i
                    var khExists = db.KhachHangs.Any(k => k.MaKH == maKh);
                    if (!khExists)
                        throw new InvalidOperationException($"Kh?ch h?ng c? ID {maKh} kh?ng t?n t?i.");

                    // Map SoPhong (string) -> MaPhong (int)
                    var soPhongs = roomList.Select(r => (r.MaPhong ?? string.Empty).Trim()).Where(s => s.Length > 0).ToList();
                    var phongEntities = db.Phongs.AsNoTracking()
                        .Where(p => soPhongs.Contains(p.SoPhong))
                        .Select(p => new { p.MaPhong, p.SoPhong, p.TinhTrang })
                        .ToList();

                    // Ki?m tra ph?ng h?p l?
                    var foundSoPhongs = phongEntities.Select(p => p.SoPhong).ToList();
                    var missing = soPhongs.Except(foundSoPhongs).ToList();
                    if (missing.Count > 0)
                        throw new InvalidOperationException("Kh?ng t?m th?y c?c ph?ng: " + string.Join(", ", missing));

                    var mapSoToMa = phongEntities.ToDictionary(p => p.SoPhong, p => p.MaPhong);

                    var maPhongList = phongEntities.Select(p => p.MaPhong).ToList();
                    var phongsToCheck = db.Phongs.Where(p => maPhongList.Contains(p.MaPhong)).ToList();

                    foreach (var p in phongsToCheck)
                    {
                        if (string.Equals(p.TinhTrang, "?ang ?", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(p.TinhTrang, Status_DangO_Ascii, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException($"Ph?ng {p.SoPhong} ?ang c? kh?ch (tr?ng th?i: {p.TinhTrang}).");
                        }
                    }

                    // T?o c?c b?n ghi ??t ph?ng
                    var created = new List<DatPhong>();
                    foreach (var r in roomList)
                    {
                        var key = (r.MaPhong ?? string.Empty).Trim();
                        var maPhong = mapSoToMa[key];
                        var dp = new DatPhong
                        {
                            MaKH = maKh,
                            MaPhong = maPhong,
                            MaNV = maNhanVien,
                            NgayDat = DateTime.Now,
                            NgayNhan = ngayNhan.Date,
                            NgayTra = ngayTra.Date,
                            TrangThai = bookedValueForDatPhong
                        };
                        db.DatPhongs.Add(dp);
                        created.Add(dp);
                    }

                    db.SaveChanges();

                    // C?p nh?t tr?ng th?i ph?ng theo ??ng gi? tr? h?p l? c?a b?ng Phong
                    var phongsToUpdate = db.Phongs.Where(p => maPhongList.Contains(p.MaPhong)).ToList();
                    foreach (var p in phongsToUpdate)
                    {
                        if (!string.Equals(p.TinhTrang, "?ang ?", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(p.TinhTrang, Status_DangO_Ascii, StringComparison.OrdinalIgnoreCase))
                        {
                            p.TinhTrang = bookedValueForPhong;
                        }
                    }

                    db.SaveChanges();

                    // T?o ho?ch ??n cho t?ng ??t ph?ng
                    // Gh?p created (MaDatPhong) v? d?i input rooms theo SoPhong
                    var mapSoPhongToRoomDto = roomList.ToDictionary(x => (x.MaPhong ?? string.Empty).Trim(), x => x, StringComparer.OrdinalIgnoreCase);
                    foreach (var dp in created)
                    {
                        // T?m SoPhong t?r?ng v? d?i dp.MaPhong
                        var soPhong = phongsToUpdate.First(p => p.MaPhong == dp.MaPhong).SoPhong;
                        if (!mapSoPhongToRoomDto.TryGetValue(soPhong, out var input))
                        {
                            // fallback: kh?ng t?m th?y d?u v?o, b?c qua ho?ch ??n n?y
                            continue;
                        }
                        var soNgay = Math.Max(1, input.SoNgayThue);
                        var tong = input.GiaPhong * soNgay;
                        var hd = new HoaDon
                        {
                            MaDatPhong = dp.MaDatPhong,
                            NgayLap = DateTime.Now,
                            TongTien = tong,
                            HinhThucThanhToan = "Chua thanh toan",
                            MaNV = maNhanVien
                        };
                        db.HoaDons.Add(hd);
                    }

                    db.SaveChanges();

                    var maDps = created.Select(d => d.MaDatPhong).ToList();

                    tx.Commit();
                    return maDps;
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    throw new InvalidOperationException("Kh?ng th? l?u ??t ph?ng: " + (ex.GetBaseException()?.Message ?? ex.Message), ex);
                }
            }
        }

        private string DetectBookedStatusValue(Model2 db, string tableName)
        {
            try
            {
                var sql = @"SELECT cc.definition
                             FROM sys.check_constraints cc
                             JOIN sys.objects t ON t.object_id = cc.parent_object_id
                             WHERE t.name = @p0";
                var defs = db.Database.SqlQuery<string>(sql, tableName).ToList();
                if (defs == null || defs.Count == 0) return null;

                // Tr?ch xu?t c?c literal N'...'
                var pattern = new Regex("N?'([^']+)'");
                var candidates = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var d in defs)
                {
                    foreach (Match m in pattern.Matches(d ?? string.Empty))
                    {
                        var val = m.Groups[1].Value.Trim();
                        if (!string.IsNullOrEmpty(val)) candidates.Add(val);
                    }
                }
                if (candidates.Count == 0) return null;

                // Ch?n bi?n th? t??ng ???ng "da dat"
                var preferred = candidates
                    .OrderByDescending(v => SimilarToBooked(v))
                    .FirstOrDefault(v => SimilarToBooked(v) > 0);

                return preferred ?? candidates.FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

        private int SimilarToBooked(string value)
        {
            var v = RemoveDiacritics((value ?? string.Empty).Trim()).ToLowerInvariant();
            if (v.Contains("da dat")) return 3;
            if (v.Contains("dat") && v.Contains("phong")) return 2;
            if (v.Contains("book")) return 1;
            return 0;
        }

        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();
            foreach (var c in normalizedString)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }
            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
