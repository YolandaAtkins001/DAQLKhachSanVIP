namespace QLKhachSanDAL.DATA
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HoaDon")]
    public partial class HoaDon
    {
        [Key]
        public int MaHD { get; set; }

        public int MaDatPhong { get; set; }

        public DateTime? NgayLap { get; set; }

        public decimal TongTien { get; set; }

        [StringLength(30)]
        public string HinhThucThanhToan { get; set; }

        public int? MaNV { get; set; }

        public virtual DatPhong DatPhong { get; set; }

        public virtual NhanVien NhanVien { get; set; }
    }
}
