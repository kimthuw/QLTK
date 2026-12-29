using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QLTK.DAL.Models
{
    public class TaiKhoan
    {
        [Key]
        [Column(TypeName = "varchar(10)")]
        public string STK { get; set; }

        [Required, MaxLength(150)]
        public string TenNH { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal SoDuDauKy { get; set; }

        public virtual ICollection<GiaoDich> GiaoDiches
        { get; set; } = new List<GiaoDich>();
    }
}
