namespace QLKhachSanBus.Services.Interfaces
{
    public interface ICustomerService
    {
        // Tr? v? mã khách hàng (MaKH). N?u ?ã t?n t?i theo CCCD/S?T thì tr? v? mã c?, ng??c l?i t?o m?i.
        int GetOrCreate(string hoTen, string soDienThoai, string cccd, string diaChi);
    }
}
