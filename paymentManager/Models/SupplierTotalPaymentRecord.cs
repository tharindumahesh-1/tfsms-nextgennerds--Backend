using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace paymentManager.Models
{
    public class SupplierTotalPaymentRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [ForeignKey("SupplierId")]
        public virtual Supplier Supplier { get; set; } // Navigation property to Supplier

        [Required]
        [StringLength(100)]
        public string SupplierName { get; set; } // Denormalized for easier access

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(20)] // e.g., "Pending", "Done", "Undone"
        public string Status { get; set; }

        [Required]
        public DateTime RecordDate { get; set; } // Date this record was created/finalized

        [Required]
        public DateTime PeriodStartDate { get; set; } // Start date of the period this total payment covers

        [Required]
        public DateTime PeriodEndDate { get; set; } // End date of the period this total payment covers

        [StringLength(100)]
        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; } = DateTime.Now;
    }
}
