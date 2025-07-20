
//using paymentManager.Data;
//using paymentManager.DTOs;
//using paymentManager.Models;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace paymentManager.Services
//{
//    public class PaymentService : IPaymentService
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly IIncentiveService _incentiveService;

//        public PaymentService(
//            ApplicationDbContext context,
//            IIncentiveService incentiveService = null)
//        {
//            _context = context;
//            _incentiveService = incentiveService;
//        }

//        public async Task<IEnumerable<Payment>> GetPaymentsAsync()
//        {
//            return await _context.Payments
//                .Include(p => p.Supplier)
//                .OrderByDescending(p => p.PaymentDate)
//                .ToListAsync();
//        }

//        public async Task<Payment> GetPaymentByIdAsync(int id)
//        {
//            return await _context.Payments
//                .Include(p => p.Supplier)
//                .FirstOrDefaultAsync(p => p.PaymentId == id);
//        }

//        public async Task<IEnumerable<Payment>> GetPaymentsBySupplierAsync(int supplierId)
//        {
//            return await _context.Payments
//                .Include(p => p.Supplier)
//                .Where(p => p.SupplierId == supplierId)
//                .OrderByDescending(p => p.PaymentDate)
//                .ToListAsync();
//        }

//        public async Task<IEnumerable<Payment>> GetPaymentsByMethodAsync(string method)
//        {
//            return await _context.Payments
//                .Include(p => p.Supplier)
//                .Where(p => p.PaymentMethod == method)
//                .OrderByDescending(p => p.PaymentDate)
//                .ToListAsync();
//        }

//        public async Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate)
//        {
//            return await _context.Payments
//                .Include(p => p.Supplier)
//                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
//                .OrderByDescending(p => p.PaymentDate)
//                .ToListAsync();
//        }

//        public async Task<Payment> CreatePaymentAsync(Payment payment, string username)
//        {
//            try
//            {
//                payment.CreatedBy = username;
//                payment.CreatedDate = DateTime.Now;
//                _context.Payments.Add(payment);
//                await _context.SaveChangesAsync();

//                var history = new PaymentHistory
//                {
//                    PaymentId = payment.PaymentId,
//                    SupplierId = payment.SupplierId, // Added SupplierId
//                    Action = "Created",
//                    ActionDate = DateTime.Now,
//                    Details = $"Payment of {payment.NetAmount:C} created for supplier {payment.Supplier?.Name ?? payment.SupplierId.ToString()}"
//                };
//                _context.PaymentHistory.Add(history);
//                await _context.SaveChangesAsync();

//                return await GetPaymentByIdAsync(payment.PaymentId);
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error creating payment: {ex.Message}");
//                throw;
//            }
//        }

//        public async Task<Payment> UpdatePaymentAsync(Payment payment, string username)
//        {
//            var existingPayment = await _context.Payments.FindAsync(payment.PaymentId);
//            if (existingPayment == null)
//                return null;

//            try
//            {
//                _context.Entry(existingPayment).CurrentValues.SetValues(payment);
//                await _context.SaveChangesAsync();

//                var history = new PaymentHistory
//                {
//                    PaymentId = payment.PaymentId,
//                    SupplierId = payment.SupplierId, // Added SupplierId
//                    Action = "Updated",
//                    ActionDate = DateTime.Now,
//                    Details = $"Payment of {payment.NetAmount:C} updated for supplier {payment.Supplier?.Name ?? payment.SupplierId.ToString()}"
//                };
//                _context.PaymentHistory.Add(history);
//                await _context.SaveChangesAsync();

//                return await GetPaymentByIdAsync(payment.PaymentId);
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error updating payment: {ex.Message}");
//                throw;
//            }
//        }

//        public async Task<bool> DeletePaymentAsync(int id, string username)
//        {
//            var payment = await _context.Payments.FindAsync(id);
//            if (payment == null)
//                return false;

//            try
//            {
//                var history = new PaymentHistory
//                {
//                    PaymentId = payment.PaymentId,
//                    SupplierId = payment.SupplierId, // Added SupplierId
//                    Action = "Deleted",
//                    ActionDate = DateTime.Now,
//                    Details = $"Payment of {payment.NetAmount:C} deleted for supplier {payment.Supplier?.Name ?? payment.SupplierId.ToString()}"
//                };
//                _context.PaymentHistory.Add(history);
//                await _context.SaveChangesAsync();

//                _context.Payments.Remove(payment);
//                await _context.SaveChangesAsync();
//                return true;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error deleting payment: {ex.Message}");
//                throw;
//            }
//        }

//        public async Task<int> GetTotalPaymentsCountAsync()
//        {
//            return await _context.Payments.CountAsync();
//        }

//        public async Task<decimal> GetTotalPaymentsAmountAsync()
//        {
//            return await _context.Payments.SumAsync(p => p.NetAmount);
//        }

//        public async Task<decimal> GetTotalPaymentsByMethodAsync(string method)
//        {
//            return await _context.Payments
//                .Where(p => p.PaymentMethod == method)
//                .SumAsync(p => p.NetAmount);
//        }

//        public async Task<object> GetPaymentSummaryAsync(DateTime? startDate, DateTime? endDate)
//        {
//            var query = _context.Payments.AsQueryable();
//            if (startDate.HasValue && endDate.HasValue)
//            {
//                query = query.Where(p => p.PaymentDate >= startDate.Value && p.PaymentDate <= endDate.Value);
//            }

//            var payments = await query.ToListAsync();

//            if (!payments.Any())
//            {
//                return new
//                {
//                    TotalPayments = 0,
//                    TotalAmount = 0m,
//                    TotalGrossAmount = 0m,
//                    TotalIncentiveAdditions = 0m,
//                    AveragePayment = 0m,
//                    PaymentsByMethod = new List<object>()
//                };
//            }

//            var paymentsByMethod = payments
//                .GroupBy(p => p.PaymentMethod)
//                .Select(g => new { Method = g.Key, Count = g.Count(), Total = g.Sum(p => p.NetAmount) })
//                .ToList();

//            return new
//            {
//                TotalPayments = payments.Count,
//                TotalAmount = payments.Sum(p => p.NetAmount),
//                TotalGrossAmount = payments.Sum(p => p.GrossAmount),
//                TotalIncentiveAdditions = payments.Sum(p => p.IncentiveAddition),
//                AveragePayment = payments.Average(p => p.NetAmount),
//                PaymentsByMethod = paymentsByMethod
//            };
//        }

//        public async Task<object> ValidatePaymentAsync(PaymentCreateRequest request)
//        {
//            var errors = new List<string>();
//            var supplier = await _context.Suppliers.FindAsync(request.SupplierId);
//            if (supplier == null)
//            {
//                errors.Add("Supplier not found");
//            }
//            if (request.LeafWeight <= 0)
//                errors.Add("Leaf weight must be greater than 0");
//            if (request.Rate <= 0)
//                errors.Add("Rate must be greater than 0");
//            if (request.NetAmount < 0)
//                errors.Add("Net amount cannot be negative");

//            var validMethods = new[] { "Cash", "Bank Transfer", "Cheque" };
//            if (!validMethods.Contains(request.PaymentMethod))
//                errors.Add("Invalid payment method");

//            return new
//            {
//                isValid = errors.Count == 0,
//                errors = errors
//            };
//        }

//        public async Task<IEnumerable<PaymentHistory>> GetPaymentHistoryAsync(int paymentId)
//        {
//            try
//            {
//                return await _context.PaymentHistory
//                    .Where(h => h.PaymentId == paymentId) // Filter by specific payment ID
//                    .OrderByDescending(h => h.ActionDate)
//                    .Select(h => new PaymentHistory // Select all fields from the model
//                    {
//                        HistoryId = h.HistoryId,
//                        PaymentId = h.PaymentId,
//                        SupplierId = h.SupplierId,
//                        Action = h.Action,
//                        ActionDate = h.ActionDate,
//                        Details = h.Details,
//                    })
//                    .ToListAsync();
//            }
//            catch
//            {
//                return new List<PaymentHistory>();
//            }
//        }



//        public async Task<byte[]> GeneratePaymentReceiptAsync(int paymentId)
//        {
//            var payment = await GetPaymentByIdAsync(paymentId);
//            if (payment == null) return null;

//            var receiptContent = $"Payment Receipt\nPayment ID: {payment.PaymentId}\nSupplier: {payment.Supplier?.Name}\nAmount: {payment.NetAmount:C}\nDate: {payment.PaymentDate:yyyy-MM-dd}";
//            return System.Text.Encoding.UTF8.GetBytes(receiptContent);
//        }

//        public async Task<byte[]> ExportPaymentsAsync(string format, DateTime? startDate, DateTime? endDate)
//        {
//            var query = _context.Payments.Include(p => p.Supplier).AsQueryable();
//            if (startDate.HasValue && endDate.HasValue)
//            {
//                query = query.Where(p => p.PaymentDate >= startDate.Value && p.PaymentDate <= endDate.Value);
//            }

//            var payments = await query.ToListAsync();

//            if (format.ToLower() == "csv")
//            {
//                var csv = "PaymentId,SupplierId,SupplierName,LeafWeight,Rate,GrossAmount,IncentiveAddition,NetAmount,PaymentMethod,PaymentDate\n";
//                foreach (var payment in payments)
//                {
//                    csv += $"{payment.PaymentId},{payment.SupplierId},{payment.Supplier?.Name},{payment.LeafWeight},{payment.Rate},{payment.GrossAmount},{payment.IncentiveAddition},{payment.NetAmount},{payment.PaymentMethod},{payment.PaymentDate:yyyy-MM-dd}\n";
//                }
//                return System.Text.Encoding.UTF8.GetBytes(csv);
//            }
//            return null;
//        }

//        public async Task<IEnumerable<PaymentHistory>> GetPaymentHistoryAsync() // This method gets ALL history
//        {
//            return await _context.PaymentHistory
//                .OrderByDescending(h => h.ActionDate)
//                .ToListAsync();
//        }

//        public async Task<IEnumerable<SupplierTotalPaymentDTO>> GetTotalPaymentsBySupplierAsync()
//        {
//            return await _context.Payments
//                .Include(p => p.Supplier)
//                .GroupBy(p => p.SupplierId)
//                .Select(g => new SupplierTotalPaymentDTO
//                {
//                    SupplierId = g.Key,
//                    SupplierName = g.First().Supplier.Name,
//                    TotalAmountPaid = g.Sum(p => p.NetAmount)
//                })
//                .OrderBy(s => s.SupplierName)
//                .ToListAsync();
//        }

//        Task<IEnumerable<object>> IPaymentService.GetPaymentHistoryAsync(int paymentId)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}


using paymentManager.Data;
using paymentManager.DTOs;
using paymentManager.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using OfficeOpenXml;
//using OfficeOpenXml; // For Excel export - you may need to install EPPlus NuGet package

namespace paymentManager.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IIncentiveService _incentiveService;

        public PaymentService(
            ApplicationDbContext context,
            IIncentiveService incentiveService = null)
        {
            _context = context;
            _incentiveService = incentiveService;
        }

        public async Task<IEnumerable<Payment>> GetPaymentsAsync()
        {
            return await _context.Payments
                .Include(p => p.Supplier)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<Payment> GetPaymentByIdAsync(int id)
        {
            return await _context.Payments
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.PaymentId == id);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsBySupplierAsync(int supplierId)
        {
            return await _context.Payments
                .Include(p => p.Supplier)
                .Where(p => p.SupplierId == supplierId)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByMethodAsync(string method)
        {
            return await _context.Payments
                .Include(p => p.Supplier)
                .Where(p => p.PaymentMethod == method)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Payments
                .Include(p => p.Supplier)
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<Payment> CreatePaymentAsync(Payment payment, string username)
        {
            try
            {
                payment.CreatedBy = username;
                payment.CreatedDate = DateTime.Now;

                // Calculate gross amount from both weights
                var totalWeight = payment.NormalTeaLeafWeight + payment.GoldenTipTeaLeafWeight;
                payment.GrossAmount = totalWeight * payment.Rate;

                // Calculate net amount (you can add AdvanceDeduction and DebtDeduction if needed)
                payment.NetAmount = payment.GrossAmount + payment.IncentiveAddition;

                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                var history = new PaymentHistory
                {
                    PaymentId = payment.PaymentId,
                    SupplierId = payment.SupplierId,
                    Action = "Created",
                    ActionDate = DateTime.Now,
                    Details = $"Payment of {payment.NetAmount:C} created for supplier {payment.Supplier?.Name ?? payment.SupplierId.ToString()}"
                };

                _context.PaymentHistory.Add(history);
                await _context.SaveChangesAsync();

                return await GetPaymentByIdAsync(payment.PaymentId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating payment: {ex.Message}");
                throw;
            }
        }

        public async Task<Payment> UpdatePaymentAsync(Payment payment, string username)
        {
            var existingPayment = await _context.Payments.FindAsync(payment.PaymentId);
            if (existingPayment == null)
                return null;

            try
            {
                // Update all fields manually to ensure proper calculation
                existingPayment.SupplierId = payment.SupplierId;
                existingPayment.NormalTeaLeafWeight = payment.NormalTeaLeafWeight;
                existingPayment.GoldenTipTeaLeafWeight = payment.GoldenTipTeaLeafWeight;
                existingPayment.Rate = payment.Rate;
                existingPayment.IncentiveAddition = payment.IncentiveAddition;
                existingPayment.PaymentMethod = payment.PaymentMethod;
                existingPayment.PaymentDate = payment.PaymentDate;

                // Recalculate amounts
                var totalWeight = existingPayment.NormalTeaLeafWeight + existingPayment.GoldenTipTeaLeafWeight;
                existingPayment.GrossAmount = totalWeight * existingPayment.Rate;
                existingPayment.NetAmount = existingPayment.GrossAmount + existingPayment.IncentiveAddition;

                await _context.SaveChangesAsync();

                var history = new PaymentHistory
                {
                    PaymentId = payment.PaymentId,
                    SupplierId = payment.SupplierId,
                    Action = "Updated",
                    ActionDate = DateTime.Now,
                    Details = $"Payment of {existingPayment.NetAmount:C} updated for supplier {existingPayment.Supplier?.Name ?? existingPayment.SupplierId.ToString()}"
                };

                _context.PaymentHistory.Add(history);
                await _context.SaveChangesAsync();

                return await GetPaymentByIdAsync(payment.PaymentId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating payment: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeletePaymentAsync(int id, string username)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
                return false;

            try
            {
                var history = new PaymentHistory
                {
                    PaymentId = payment.PaymentId,
                    SupplierId = payment.SupplierId,
                    Action = "Deleted",
                    ActionDate = DateTime.Now,
                    Details = $"Payment of {payment.NetAmount:C} deleted for supplier {payment.Supplier?.Name ?? payment.SupplierId.ToString()}"
                };

                _context.PaymentHistory.Add(history);
                await _context.SaveChangesAsync();

                _context.Payments.Remove(payment);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting payment: {ex.Message}");
                throw;
            }
        }

        public async Task<int> GetTotalPaymentsCountAsync()
        {
            return await _context.Payments.CountAsync();
        }

        public async Task<decimal> GetTotalPaymentsAmountAsync()
        {
            return await _context.Payments.SumAsync(p => p.NetAmount);
        }

        public async Task<decimal> GetTotalPaymentsByMethodAsync(string method)
        {
            return await _context.Payments
                .Where(p => p.PaymentMethod == method)
                .SumAsync(p => p.NetAmount);
        }

        public async Task<object> GetPaymentSummaryAsync(DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Payments.AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(p => p.PaymentDate >= startDate.Value && p.PaymentDate <= endDate.Value);
            }

            var payments = await query.ToListAsync();

            if (!payments.Any())
            {
                return new
                {
                    TotalPayments = 0,
                    TotalAmount = 0m,
                    TotalGrossAmount = 0m,
                    TotalNormalWeight = 0m,
                    TotalGoldenTipWeight = 0m,
                    TotalIncentiveAdditions = 0m,
                    AveragePayment = 0m,
                    PaymentsByMethod = new List<object>()
                };
            }

            var paymentsByMethod = payments
                .GroupBy(p => p.PaymentMethod)
                .Select(g => new { Method = g.Key, Count = g.Count(), Total = g.Sum(p => p.NetAmount) })
                .ToList();

            return new
            {
                TotalPayments = payments.Count,
                TotalAmount = payments.Sum(p => p.NetAmount),
                TotalGrossAmount = payments.Sum(p => p.GrossAmount),
                TotalNormalWeight = payments.Sum(p => p.NormalTeaLeafWeight),
                TotalGoldenTipWeight = payments.Sum(p => p.GoldenTipTeaLeafWeight),
                TotalIncentiveAdditions = payments.Sum(p => p.IncentiveAddition),
                AveragePayment = payments.Average(p => p.NetAmount),
                PaymentsByMethod = paymentsByMethod
            };
        }

        public async Task<object> ValidatePaymentAsync(PaymentCreateRequest request)
        {
            var errors = new List<string>();

            var supplier = await _context.Suppliers.FindAsync(request.SupplierId);
            if (supplier == null)
            {
                errors.Add("Supplier not found");
            }

            if (request.NormalTeaLeafWeight < 0)
                errors.Add("Normal tea leaf weight cannot be negative");

            if (request.GoldenTipTeaLeafWeight < 0)
                errors.Add("Golden tip tea leaf weight cannot be negative");

            if (request.NormalTeaLeafWeight + request.GoldenTipTeaLeafWeight <= 0)
                errors.Add("Total tea leaf weight must be greater than 0");

            if (request.Rate <= 0)
                errors.Add("Rate must be greater than 0");

            if (request.NetAmount < 0)
                errors.Add("Net amount cannot be negative");

            var validMethods = new[] { "Cash", "Bank Transfer", "Cheque" };
            if (!validMethods.Contains(request.PaymentMethod))
                errors.Add("Invalid payment method");

            return new
            {
                isValid = errors.Count == 0,
                errors = errors
            };
        }

        public async Task<IEnumerable<PaymentHistory>> GetPaymentHistoryAsync(int paymentId)
        {
            try
            {
                return await _context.PaymentHistory
                    .Where(h => h.PaymentId == paymentId)
                    .OrderByDescending(h => h.ActionDate)
                    .Select(h => new PaymentHistory
                    {
                        HistoryId = h.HistoryId,
                        PaymentId = h.PaymentId,
                        SupplierId = h.SupplierId,
                        Action = h.Action,
                        ActionDate = h.ActionDate,
                        Details = h.Details,
                    })
                    .ToListAsync();
            }
            catch
            {
                return new List<PaymentHistory>();
            }
        }

        public async Task<byte[]> GeneratePaymentReceiptAsync(int paymentId)
        {
            var payment = await GetPaymentByIdAsync(paymentId);
            if (payment == null) return null;

            var totalWeight = payment.NormalTeaLeafWeight + payment.GoldenTipTeaLeafWeight;
            var receiptContent = $@"
PAYMENT RECEIPT
===============
Payment ID: {payment.PaymentId}
Date: {payment.PaymentDate:yyyy-MM-dd}

SUPPLIER INFORMATION
-------------------
Supplier ID: {payment.SupplierId}
Supplier Name: {payment.Supplier?.Name ?? "N/A"}
Bank Account: {payment.Supplier?.BankAccount ?? "N/A"}

PAYMENT DETAILS
--------------
Normal Tea Leaf Weight: {payment.NormalTeaLeafWeight:F2} kg
Golden Tip Tea Leaf Weight: {payment.GoldenTipTeaLeafWeight:F2} kg
Total Weight: {totalWeight:F2} kg
Rate per kg: {payment.Rate:C}
Gross Amount: {payment.GrossAmount:C}
Incentive Addition: {payment.IncentiveAddition:C}
Net Amount: {payment.NetAmount:C}
Payment Method: {payment.PaymentMethod}

Created By: {payment.CreatedBy}
Created Date: {payment.CreatedDate:yyyy-MM-dd HH:mm}
";

            return System.Text.Encoding.UTF8.GetBytes(receiptContent);
        }

        public async Task<byte[]> ExportPaymentsAsync(string format, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Payments.Include(p => p.Supplier).AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(p => p.PaymentDate >= startDate.Value && p.PaymentDate <= endDate.Value);
            }

            var payments = await query.ToListAsync();

            if (format.ToLower() == "csv")
            {
                var csv = new StringBuilder();
                csv.AppendLine("PaymentId,SupplierId,SupplierName,BankAccount,NormalTeaLeafWeight,GoldenTipTeaLeafWeight,TotalWeight,Rate,GrossAmount,IncentiveAddition,NetAmount,PaymentMethod,PaymentDate,CreatedBy,CreatedDate");

                foreach (var payment in payments)
                {
                    var totalWeight = payment.NormalTeaLeafWeight + payment.GoldenTipTeaLeafWeight;
                    csv.AppendLine($"{payment.PaymentId},{payment.SupplierId},\"{payment.Supplier?.Name ?? ""}\",\"{payment.Supplier?.BankAccount ?? ""}\",{payment.NormalTeaLeafWeight},{payment.GoldenTipTeaLeafWeight},{totalWeight},{payment.Rate},{payment.GrossAmount},{payment.IncentiveAddition},{payment.NetAmount},\"{payment.PaymentMethod}\",{payment.PaymentDate:yyyy-MM-dd},\"{payment.CreatedBy}\",{payment.CreatedDate:yyyy-MM-dd HH:mm}");
                }

                return System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            }
            else if (format.ToLower() == "excel")
            {
                // For Excel export, you'll need to install EPPlus NuGet package
                // Install-Package EPPlus
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Payments");

                    // Headers
                    worksheet.Cells[1, 1].Value = "Payment ID";
                    worksheet.Cells[1, 2].Value = "Supplier ID";
                    worksheet.Cells[1, 3].Value = "Supplier Name";
                    worksheet.Cells[1, 4].Value = "Bank Account";
                    worksheet.Cells[1, 5].Value = "Normal Tea Leaf Weight (kg)";
                    worksheet.Cells[1, 6].Value = "Golden Tip Tea Leaf Weight (kg)";
                    worksheet.Cells[1, 7].Value = "Total Weight (kg)";
                    worksheet.Cells[1, 8].Value = "Rate (LKR)";
                    worksheet.Cells[1, 9].Value = "Gross Amount (LKR)";
                    worksheet.Cells[1, 10].Value = "Incentive Addition (LKR)";
                    worksheet.Cells[1, 11].Value = "Net Amount (LKR)";
                    worksheet.Cells[1, 12].Value = "Payment Method";
                    worksheet.Cells[1, 13].Value = "Payment Date";
                    worksheet.Cells[1, 14].Value = "Created By";
                    worksheet.Cells[1, 15].Value = "Created Date";

                    // Data
                    for (int i = 0; i < payments.Count; i++)
                    {
                        var payment = payments[i];
                        var row = i + 2;
                        var totalWeight = payment.NormalTeaLeafWeight + payment.GoldenTipTeaLeafWeight;

                        worksheet.Cells[row, 1].Value = payment.PaymentId;
                        worksheet.Cells[row, 2].Value = payment.SupplierId;
                        worksheet.Cells[row, 3].Value = payment.Supplier?.Name ?? "";
                        worksheet.Cells[row, 4].Value = payment.Supplier?.BankAccount ?? "";
                        worksheet.Cells[row, 5].Value = payment.NormalTeaLeafWeight;
                        worksheet.Cells[row, 6].Value = payment.GoldenTipTeaLeafWeight;
                        worksheet.Cells[row, 7].Value = totalWeight;
                        worksheet.Cells[row, 8].Value = payment.Rate;
                        worksheet.Cells[row, 9].Value = payment.GrossAmount;
                        worksheet.Cells[row, 10].Value = payment.IncentiveAddition;
                        worksheet.Cells[row, 11].Value = payment.NetAmount;
                        worksheet.Cells[row, 12].Value = payment.PaymentMethod;
                        worksheet.Cells[row, 13].Value = payment.PaymentDate.ToString("yyyy-MM-dd");
                        worksheet.Cells[row, 14].Value = payment.CreatedBy ?? "";
                        worksheet.Cells[row, 15].Value = payment.CreatedDate.ToString("yyyy-MM-dd HH:mm");
                    }

                    // Auto-fit columns
                    worksheet.Cells.AutoFitColumns();

                    // Style headers
                    using (var range = worksheet.Cells[1, 1, 1, 15])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    }

                    return package.GetAsByteArray();
                }
            }

            return null;
        }

        public async Task<IEnumerable<PaymentHistory>> GetPaymentHistoryAsync()
        {
            return await _context.PaymentHistory
                .OrderByDescending(h => h.ActionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<SupplierTotalPaymentDTO>> GetTotalPaymentsBySupplierAsync()
        {
            return await _context.Payments
                .Include(p => p.Supplier)
                .GroupBy(p => p.SupplierId)
                .Select(g => new SupplierTotalPaymentDTO
                {
                    SupplierId = g.Key,
                    SupplierName = g.First().Supplier.Name,
                    TotalAmountPaid = g.Sum(p => p.NetAmount)
                })
                .OrderBy(s => s.SupplierName)
                .ToListAsync();
        }

        Task<IEnumerable<object>> IPaymentService.GetPaymentHistoryAsync(int paymentId)
        {
            throw new NotImplementedException();
        }
    }
}
