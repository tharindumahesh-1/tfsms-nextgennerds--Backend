// DTOs/SupplierTotalPaymentDTO.cs
using System; // Required for Guid if SupplierId is Guid

namespace paymentManager.DTOs
{
    public class SupplierTotalPaymentDTO
    {
        public int SupplierId { get; set; } // Assuming SupplierId is int based on previous context
        public string SupplierName { get; set; }
        public decimal TotalAmountPaid { get; set; }
    }
}
