using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QLTK.DAL.Models
{
    public class GiaoDich
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int SoTien { get; set; }

        [MaxLength(255)]
        public string NoiDung { get; set; }

        [Required]
        [Column(TypeName = "varchar(10)")]
        public string STK { get; set; }

        [ForeignKey(nameof(STK))]
        public virtual TaiKhoan TaiKhoan { get; set; }
    }
}