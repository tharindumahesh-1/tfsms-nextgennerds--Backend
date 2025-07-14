// Models/Incentive.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace paymentManager.Models
{
    public class Incentive
    {
        [Key]
        public int IncentiveId { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal QualityBonus { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal LoyaltyBonus { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalAmount { get; set; }

        // New fields to track usage
        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal UsedAmount { get; set; } = 0; // Amount already used in payments

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal BalanceAmount { get; set; } // Remaining amount (TotalAmount - UsedAmount)

        [Required]
        [StringLength(7)] // Format: YYYY-MM
        public string Month { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property
        public virtual Supplier Supplier { get; set; }
    }
}
