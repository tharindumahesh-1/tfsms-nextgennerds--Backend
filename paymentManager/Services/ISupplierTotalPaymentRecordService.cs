using paymentManager.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace paymentManager.Services
{
    public interface ISupplierTotalPaymentRecordService
    {
        Task<IEnumerable<SupplierTotalPaymentRecord>> GetSupplierTotalPaymentRecordsAsync();
        Task<SupplierTotalPaymentRecord> GetSupplierTotalPaymentRecordByIdAsync(int id);
        Task<SupplierTotalPaymentRecord> CreateSupplierTotalPaymentRecordAsync(SupplierTotalPaymentRecord record, string username);
        Task<SupplierTotalPaymentRecord> UpdateSupplierTotalPaymentRecordAsync(SupplierTotalPaymentRecord record, string username);
        Task<bool> DeleteSupplierTotalPaymentRecordAsync(int id, string username);
        Task<byte[]> ExportSupplierTotalPaymentRecordsAsync(string format); // New export method
    }
}
