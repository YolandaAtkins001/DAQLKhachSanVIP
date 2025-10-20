namespace QLKhachSanDAL.DATA
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DichVu")]
    public partial class DichVu
    {
        [Key]
        public int MaDV { get; set; }

        [Required]
        [StringLength(100)]
        public string TenDichVu { get; set; }

        public decimal DonGia { get; set; }

        [StringLength(20)]
        public string DonViTinh { get; set; }
    }
}
