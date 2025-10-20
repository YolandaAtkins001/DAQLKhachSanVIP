namespace QLKhachSanDAL.DATA
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LichSuTichDiem")]
    public partial class LichSuTichDiem
    {
        [Key]
        public int MaTichDiem { get; set; }

        public int MaKhachHang { get; set; }

        public int SoDiem { get; set; }

        public DateTime? NgayCapNhat { get; set; }

        public virtual KhachHang KhachHang { get; set; }
    }
}
