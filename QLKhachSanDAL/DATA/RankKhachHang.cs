namespace QLKhachSanDAL.DATA
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RankKhachHang")]
    public partial class RankKhachHang
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public RankKhachHang()
        {
            KhachHangs = new HashSet<KhachHang>();
        }

        [Key]
        public int MaRank { get; set; }

        [Required]
        [StringLength(50)]
        public string TenRank { get; set; }

        [StringLength(255)]
        public string MoTa { get; set; }

        public int DiemToiThieu { get; set; }

        public decimal? UuDai { get; set; }

        public bool? CoTheMua { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<KhachHang> KhachHangs { get; set; }
    }
}
