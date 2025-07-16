using paymentManager.Data;
using paymentManager.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging; // Added for logging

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
                .OrderByDescending(r => r.RecordDate)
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
            record.CreatedBy = username;
            record.CreatedDate = DateTime.Now;
            record.UpdatedBy = username;
            record.UpdatedDate = DateTime.Now;
            record.Status = "Pending"; // Default status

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

            // Update fields
            existingRecord.SupplierId = record.SupplierId;
            existingRecord.SupplierName = record.SupplierName;
            existingRecord.TotalAmount = record.TotalAmount;
            existingRecord.RecordDate = record.RecordDate;
            existingRecord.PeriodStartDate = record.PeriodStartDate;
            existingRecord.PeriodEndDate = record.PeriodEndDate;
            existingRecord.UpdatedBy = username;
            existingRecord.UpdatedDate = DateTime.Now;

            // Check for status change to "Done"
            if (existingRecord.Status != "Done" && record.Status == "Done")
            {
                _logger.LogInformation("Supplier total payment record {RecordId} status changed to Done. Adding to payment history.", record.Id);
                // Add to PaymentHistory
                var history = new PaymentHistory
                {
                    PaymentId = 0, // No direct payment ID, as this is a total record
                    SourceId = record.Id,
                    SourceType = "SupplierTotalPaymentRecord",
                    Action = "Marked Done",
                    ActionBy = username,
                    ActionDate = DateTime.Now,
                    Details = $"Supplier Total Payment Record for {record.SupplierName} (Period: {record.PeriodStartDate:yyyy-MM-dd} to {record.PeriodEndDate:yyyy-MM-dd}) marked as Done. Amount: {record.TotalAmount:C}"
                };
                _context.PaymentHistory.Add(history);
            }
            existingRecord.Status = record.Status; // Update status last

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
    }
}
