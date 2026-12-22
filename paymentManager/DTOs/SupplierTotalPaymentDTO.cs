using System;

namespace paymentManager.DTOs
{
    public class SupplierTotalPaymentDTO
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public decimal TotalAmountPaid { get; set; }
    }
}
