using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace paymentManager.Models
{
    public class GreenLeafData
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal NormalTeaLeafWeight { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal GoldenTipTeaLeafWeight { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string CreatedBy { get; set; } = "System";

        // Navigation property
        [ForeignKey("SupplierId")]
        public virtual Supplier Supplier { get; set; }
    }
}
