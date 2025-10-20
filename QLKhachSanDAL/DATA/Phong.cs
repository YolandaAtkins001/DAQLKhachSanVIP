namespace QLKhachSanDAL.DATA
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Phong")]
    public partial class Phong
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Phong()
        {
            DatPhongs = new HashSet<DatPhong>();
        }

        [Key]
        public int MaPhong { get; set; }

        [Required]
        [StringLength(10)]
        public string SoPhong { get; set; }

        [Required]
        [StringLength(50)]
        public string LoaiPhong { get; set; }

        public decimal GiaTheoDem { get; set; }

        [Required]
        [StringLength(20)]
        public string TinhTrang { get; set; }

        [StringLength(255)]
        public string MoTa { get; set; }

        public int? MaTang { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DatPhong> DatPhongs { get; set; }

        public virtual Tang Tang { get; set; }
    }
}
