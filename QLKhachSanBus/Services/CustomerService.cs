using System.Linq;
using QLKhachSanBus.Services.Interfaces;
using QLKhachSanDAL.DATA;

namespace QLKhachSanBus.Services
{
    public class CustomerService : ICustomerService
    {
        public int GetOrCreate(string hoTen, string soDienThoai, string cccd, string diaChi)
        {
            using (var db = new Model2())
            {
                var kh = db.KhachHangs.FirstOrDefault(x => x.CCCD == cccd || x.SoDienThoai == soDienThoai);
                if (kh != null)
                {
                    return kh.MaKH;
                }

                var newKH = new KhachHang
                {
                    HoTen = hoTen,
                    SoDienThoai = soDienThoai,
                    CCCD = cccd,
                    DiaChi = diaChi,
                    NgayDangKy = System.DateTime.Now
                };
                db.KhachHangs.Add(newKH);
                db.SaveChanges();
                return newKH.MaKH;
            }
        }
    }
}
