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

        [StringLength(50)] // New: Payment Method (e.g., "Cash", "Bank Transfer")
        public string PaymentMethod { get; set; }

        [StringLength(50)] // New: Bank Account Number (fetched from Supplier)
        public string BankAccount { get; set; }

        // Changed to DateTime type, as per your interface and common practice
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
