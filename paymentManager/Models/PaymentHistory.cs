//using System.ComponentModel.DataAnnotations.Schema;
//using System.ComponentModel.DataAnnotations;

//namespace paymentManager.Models
//{
//    public class PaymentHistory
//    {
//        [Key]
//        public int HistoryId { get; set; }

//        [Required]
//        public int PaymentId { get; set; }

//        [Required]
//        [StringLength(50)]
//        public string Action { get; set; }

//        public DateTime ActionDate { get; set; } = DateTime.Now;

//        [StringLength(50)]
//        public string ActionBy { get; set; }

//        public string Details { get; set; }

//        // Navigation property
//        [ForeignKey("PaymentId")]
//        public virtual Payment Payment { get; set; }
//    }
//}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace paymentManager.Models
{
    public class PaymentHistory
    {
        [Key]
        public int HistoryId { get; set; } // Primary key for history record

        [Required]
        public int PaymentId { get; set; } // Foreign key to Payment

        // Nullable fields to indicate the source of the history record
        public int? SourceId { get; set; } // ID of the source entity (e.g., SupplierTotalPaymentRecord.Id)

        [StringLength(50)]
        public string SourceType { get; set; } // Type of the source entity (e.g., "Payment", "SupplierTotalPaymentRecord")

        [Required]
        [StringLength(50)]
        public string Action { get; set; } // e.g., "Created", "Updated", "Deleted"

        [Required]
        public DateTime ActionDate { get; set; } = DateTime.Now; // Default value set to current date and time

        [StringLength(100)]
        public string ActionBy { get; set; } // User who performed the action

        [StringLength(500)]
        public string Details { get; set; } // Description of the action

        // Navigation property (optional, depending on how you query history)
        // If you want to navigate from history to Payment, you'd need a nullable FK
        // For now, we'll rely on PaymentId and SourceId/SourceType for identification.
        [ForeignKey("PaymentId")]
        public virtual Payment Payment { get; set; }
    }
}
