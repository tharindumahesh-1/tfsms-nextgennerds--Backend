using paymentManager.Data;
using paymentManager.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Text; // Added for StringBuilder

namespace paymentManager.Services
{
    public class SupplierTotalPaymentRecordService : ISupplierTotalPaymentRecordService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SupplierTotalPaymentRecordService> _logger;

        public SupplierTotalPaymentRecordService(ApplicationDbContext context, ILogger<SupplierTotalPaymentRecordService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<SupplierTotalPaymentRecord>> GetSupplierTotalPaymentRecordsAsync()
        {
            _logger.LogInformation("Fetching all supplier total payment records.");
            return await _context.SupplierTotalPaymentRecords
                .Include(r => r.Supplier)
                .ToListAsync();
        }

        public async Task<SupplierTotalPaymentRecord> GetSupplierTotalPaymentRecordByIdAsync(int id)
        {
            _logger.LogInformation("Fetching supplier total payment record with ID: {RecordId}", id);
            return await _context.SupplierTotalPaymentRecords
                .Include(r => r.Supplier)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<SupplierTotalPaymentRecord> CreateSupplierTotalPaymentRecordAsync(SupplierTotalPaymentRecord record, string username)
        {
            _logger.LogInformation("Creating new supplier total payment record for supplier {SupplierId}", record.SupplierId);
            record.CreatedDate = DateTime.Now;
            record.Status = "Pending"; // Default status

            // Fetch supplier details to get the bank account and ensure name is correct
            var supplier = await _context.Suppliers.FindAsync(record.SupplierId);
            if (supplier != null)
            {
                record.SupplierName = supplier.Name; // Ensure supplier name is set
                record.BankAccount = supplier.BankAccount; // Set bank account from supplier
            }
            else
            {
                _logger.LogWarning("Supplier with ID {SupplierId} not found when creating total payment record.", record.SupplierId);
                // Optionally throw an exception or handle this case
                throw new InvalidOperationException($"Supplier with ID {record.SupplierId} not found.");
            }

            _context.SupplierTotalPaymentRecords.Add(record);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Supplier total payment record created with ID: {RecordId}", record.Id);
            return record;
        }

        public async Task<SupplierTotalPaymentRecord> UpdateSupplierTotalPaymentRecordAsync(SupplierTotalPaymentRecord record, string username)
        {
            _logger.LogInformation("Updating supplier total payment record with ID: {RecordId}", record.Id);
            var existingRecord = await _context.SupplierTotalPaymentRecords.FindAsync(record.Id);
            if (existingRecord == null)
            {
                _logger.LogWarning("Supplier total payment record with ID: {RecordId} not found for update.", record.Id);
                return null;
            }

            // Store original status for history check
            var originalStatus = existingRecord.Status;

            // Update fields
            existingRecord.SupplierId = record.SupplierId;
            existingRecord.SupplierName = record.SupplierName;
            existingRecord.TotalAmount = record.TotalAmount;
            existingRecord.PaymentMethod = record.PaymentMethod;
            existingRecord.BankAccount = record.BankAccount;
            existingRecord.Status = record.Status; // Update status

            // Check for status change to "Done" and add to PaymentHistory
            if (originalStatus != "Done" && record.Status == "Done")
            {
                _logger.LogInformation("Supplier total payment record {RecordId} status changed to Done. Adding to payment history.", record.Id);
                var history = new PaymentHistory
                {
                    PaymentId = null, // This history is for a SupplierTotalPaymentRecord, not a specific Payment
                    SupplierId = record.SupplierId, // Associate with the supplier
                    Action = "Marked Done",
                    ActionDate = DateTime.Now,
                    Details = $"Supplier Total Payment Record ID: {record.Id} for {record.SupplierName} marked as Done. Amount: {record.TotalAmount:C}. Method: {record.PaymentMethod}, Bank: {record.BankAccount}"
                };
                _context.PaymentHistory.Add(history);
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("Supplier total payment record {RecordId} updated successfully.", record.Id);
            return existingRecord;
        }

        public async Task<bool> DeleteSupplierTotalPaymentRecordAsync(int id, string username)
        {
            _logger.LogInformation("Deleting supplier total payment record with ID: {RecordId}", id);
            var record = await _context.SupplierTotalPaymentRecords.FindAsync(id);
            if (record == null)
            {
                _logger.LogWarning("Supplier total payment record with ID: {RecordId} not found for deletion.", id);
                return false;
            }

            _context.SupplierTotalPaymentRecords.Remove(record);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Supplier total payment record {RecordId} deleted successfully.", id);
            return true;
        }

        public async Task<byte[]> ExportSupplierTotalPaymentRecordsAsync(string format)
        {
            var records = await _context.SupplierTotalPaymentRecords
                .Include(r => r.Supplier)
                .ToListAsync();

            if (format.ToLower() == "csv" || format.ToLower() == "excel") // Excel can open CSV
            {
                var sb = new StringBuilder();
                // CSV Header - Updated to match the fields in SupplierTotalPaymentRecord
                sb.AppendLine("RecordId,SupplierId,SupplierName,TotalAmount,Status,PaymentMethod,BankAccount,CreatedDate");

                foreach (var record in records)
                {
                    sb.AppendLine($"{record.Id}," +
                                  $"{record.SupplierId}," +
                                  $"\"{record.SupplierName.Replace("\"", "\"\"")}\"," + // Handle commas in names
                                  $"{record.TotalAmount}," +
                                  $"{record.Status}," +
                                  $"\"{record.PaymentMethod?.Replace("\"", "\"\"")}\"," +
                                  $"\"{record.BankAccount?.Replace("\"", "\"\"")}\"," +
                                  $"{record.CreatedDate:yyyy-MM-dd HH:mm:ss}");
                }
                return Encoding.UTF8.GetBytes(sb.ToString());
            }
            return null; // Or throw an exception for unsupported format
        }
    }
}
