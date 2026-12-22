using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace paymentManager.Models
{
    public class PaymentHistory
    {
        [Key]
        public int HistoryId { get; set; } // Primary key for history record

        // PaymentId is now nullable as history can be for a total payment record, not just a specific payment
        public int? PaymentId { get; set; } // Foreign key to Payment

        [Required]
        public int SupplierId { get; set; } // Supplier associated with the action

        [Required]
        [StringLength(50)]
        public string Action { get; set; } // e.g., "Created", "Updated", "Deleted", "Marked Done"

        [Required]
        public DateTime ActionDate { get; set; } = DateTime.Now; // Default value set to current date and time

        [StringLength(500)]
        public string Details { get; set; } // Description of the action

       

        // Navigation property (optional, depending on how you query history)
        [ForeignKey("PaymentId")]
        public virtual Payment Payment { get; set; }
    }
}
