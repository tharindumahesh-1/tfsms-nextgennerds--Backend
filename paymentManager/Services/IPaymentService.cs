//using paymentManager.DTOs;
//using paymentManager.Models;
//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace paymentManager.Services
//{
//    public interface IPaymentService
//    {
//        Task<IEnumerable<Payment>> GetPaymentsAsync();
//        Task<Payment> GetPaymentByIdAsync(int id);
//        Task<IEnumerable<Payment>> GetPaymentsBySupplierAsync(int supplierId);
//        Task<IEnumerable<Payment>> GetPaymentsByMethodAsync(string method);
//        Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate);
//        Task<Payment> CreatePaymentAsync(Payment payment, string username);
//        Task<Payment> UpdatePaymentAsync(Payment payment, string username);
//        Task<bool> DeletePaymentAsync(int id, string username);
//        Task<int> GetTotalPaymentsCountAsync();
//        Task<decimal> GetTotalPaymentsAmountAsync();
//        Task<decimal> GetTotalPaymentsByMethodAsync(string method);
//        Task<object> GetPaymentSummaryAsync(DateTime? startDate, DateTime? endDate);
//        Task<object> ValidatePaymentAsync(PaymentCreateRequest request);
//        Task<IEnumerable<object>> GetPaymentHistoryAsync(int paymentId); // Existing method for specific payment history
//        Task<byte[]> GeneratePaymentReceiptAsync(int paymentId);
//        Task<byte[]> ExportPaymentsAsync(string format, DateTime? startDate, DateTime? endDate);

//        // New methods for total payments by supplier and all payment history
//        Task<IEnumerable<SupplierTotalPaymentDTO>> GetTotalPaymentsBySupplierAsync();
//        Task<IEnumerable<PaymentHistory>> GetPaymentHistoryAsync(); // New method for all payment history
//    }
//}

using paymentManager.DTOs;
using paymentManager.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace paymentManager.Services
{
    public interface IPaymentService
    {
        Task<IEnumerable<Payment>> GetPaymentsAsync();
        Task<IEnumerable<Payment>> GetPendingPaymentsAsync();
        Task<Payment> GetPaymentByIdAsync(int id);
        Task<IEnumerable<Payment>> GetPaymentsBySupplierAsync(int supplierId);
        Task<IEnumerable<Payment>> GetPaymentsByMethodAsync(string method);
        Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<Payment> CreatePaymentAsync(Payment payment, string username);
        Task<Payment> UpdatePaymentAsync(Payment payment, string username);
        Task<bool> DeletePaymentAsync(int id, string username);
        Task<int> GetTotalPaymentsCountAsync();
        Task<decimal> GetTotalPaymentsAmountAsync();
        Task<decimal> GetTotalPaymentsByMethodAsync(string method);
        Task<object> GetPaymentSummaryAsync(DateTime? startDate, DateTime? endDate);
        Task<object> ValidatePaymentAsync(PaymentCreateRequest request);
        Task<IEnumerable<object>> GetPaymentHistoryAsync(int paymentId);
        Task<byte[]> GeneratePaymentReceiptAsync(int paymentId);
        Task<byte[]> ExportPaymentsAsync(string format, DateTime? startDate, DateTime? endDate);
        Task<IEnumerable<PaymentHistory>> GetPaymentHistoryAsync(); // For all history records
        Task<IEnumerable<SupplierTotalPaymentDTO>> GetTotalPaymentsBySupplierAsync(); // For supplier totals (summary)

        Task<IEnumerable<Payment>> GetFinalizedPaymentsAsync();
        Task<Payment> ConfirmPaymentAsPaidAsync(int paymentId, string username);
    }
}
