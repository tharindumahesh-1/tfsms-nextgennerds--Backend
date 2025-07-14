using paymentManager.Data;
using paymentManager.Models;
using paymentManager.DTOs;
using Microsoft.EntityFrameworkCore;

namespace paymentManager.Services
{
    public class IncentiveService : IIncentiveService
    {
        private readonly ApplicationDbContext _context;
        public IncentiveService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<IncentiveDTO>> GetAllIncentivesAsync()
        {
            var incentives = await _context.Incentives
                .Include(i => i.Supplier)
                .OrderByDescending(i => i.CreatedDate)
                .ToListAsync();

            return incentives.Select(i => new IncentiveDTO
            {
                IncentiveId = i.IncentiveId,
                SupplierId = i.SupplierId,
                SupplierName = i.Supplier?.Name ?? "Unknown",
                QualityBonus = i.QualityBonus,
                LoyaltyBonus = i.LoyaltyBonus,
                TotalAmount = i.TotalAmount,
                Month = i.Month,
                CreatedDate = i.CreatedDate,
                // Include new fields in DTO if you have them, otherwise they won't be exposed
                // For now, assuming IncentiveDTO doesn't have these, but you might want to add them
            });
        }

        public async Task<IncentiveDTO> GetIncentiveByIdAsync(int id)
        {
            var incentive = await _context.Incentives
                .Include(i => i.Supplier)
                .FirstOrDefaultAsync(i => i.IncentiveId == id);

            if (incentive == null)
                return null;

            return new IncentiveDTO
            {
                IncentiveId = incentive.IncentiveId,
                SupplierId = incentive.SupplierId,
                SupplierName = incentive.Supplier?.Name ?? "Unknown",
                QualityBonus = incentive.QualityBonus,
                LoyaltyBonus = incentive.LoyaltyBonus,
                TotalAmount = incentive.TotalAmount,
                Month = incentive.Month,
                CreatedDate = incentive.CreatedDate,
            };
        }

        public async Task<Incentive> GetIncentiveEntityByIdAsync(int id)
        {
            return await _context.Incentives
                .FirstOrDefaultAsync(i => i.IncentiveId == id);
        }

        public async Task<IEnumerable<IncentiveDTO>> GetIncentivesBySupplierAsync(int supplierId)
        {
            var incentives = await _context.Incentives
                .Include(i => i.Supplier)
                .Where(i => i.SupplierId == supplierId)
                .OrderByDescending(i => i.CreatedDate)
                .ToListAsync();

            return incentives.Select(i => new IncentiveDTO
            {
                IncentiveId = i.IncentiveId,
                SupplierId = i.SupplierId,
                SupplierName = i.Supplier?.Name ?? "Unknown",
                QualityBonus = i.QualityBonus,
                LoyaltyBonus = i.LoyaltyBonus,
                TotalAmount = i.TotalAmount,
                Month = i.Month,
                CreatedDate = i.CreatedDate,
            });
        }

        public async Task<IncentiveDTO> GetCurrentIncentiveForSupplierAsync(int supplierId)
        {
            string currentMonth = DateTime.Now.ToString("yyyy-MM");
            var incentive = await _context.Incentives
                .Include(i => i.Supplier)
                .FirstOrDefaultAsync(i =>
                    i.SupplierId == supplierId &&
                    i.Month == currentMonth);

            if (incentive == null)
                return null;

            return new IncentiveDTO
            {
                IncentiveId = incentive.IncentiveId,
                SupplierId = incentive.SupplierId,
                SupplierName = incentive.Supplier?.Name ?? "Unknown",
                QualityBonus = incentive.QualityBonus,
                LoyaltyBonus = incentive.LoyaltyBonus,
                TotalAmount = incentive.TotalAmount,
                Month = incentive.Month,
                CreatedDate = incentive.CreatedDate,
            };
        }

        public async Task<Incentive> CreateIncentiveAsync(Incentive incentive)
        {
            try
            {
                // Ensure the supplier exists
                var supplierExists = await _context.Suppliers
                    .AnyAsync(s => s.SupplierId == incentive.SupplierId);
                if (!supplierExists)
                {
                    throw new ArgumentException($"Supplier with ID {incentive.SupplierId} does not exist.");
                }

                // Check if incentive already exists for this supplier and month
                var existingIncentive = await _context.Incentives
                    .FirstOrDefaultAsync(i => i.SupplierId == incentive.SupplierId && i.Month == incentive.Month);
                if (existingIncentive != null)
                {
                    throw new InvalidOperationException($"Incentive already exists for supplier {incentive.SupplierId} for month {incentive.Month}");
                }

                // Calculate total amount and set initial balance
                incentive.TotalAmount = incentive.QualityBonus + incentive.LoyaltyBonus;
                incentive.UsedAmount = 0; // Initially, no amount is used
                incentive.BalanceAmount = incentive.TotalAmount; // Balance is initially the total amount
                incentive.CreatedDate = DateTime.Now;

                _context.Incentives.Add(incentive);
                await _context.SaveChangesAsync();
                return incentive;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating incentive: {ex.Message}", ex);
            }
        }

        public async Task<Incentive> UpdateIncentiveAsync(Incentive incentive)
        {
            try
            {
                var existingIncentive = await _context.Incentives.FindAsync(incentive.IncentiveId);
                if (existingIncentive == null)
                {
                    throw new ArgumentException($"Incentive with ID {incentive.IncentiveId} not found.");
                }

                // Update fields from the incoming incentive
                existingIncentive.SupplierId = incentive.SupplierId;
                existingIncentive.QualityBonus = incentive.QualityBonus;
                existingIncentive.LoyaltyBonus = incentive.LoyaltyBonus;
                existingIncentive.Month = incentive.Month;

                // Recalculate TotalAmount based on updated bonuses
                existingIncentive.TotalAmount = existingIncentive.QualityBonus + existingIncentive.LoyaltyBonus;

                // Ensure UsedAmount doesn't exceed new TotalAmount
                if (existingIncentive.UsedAmount > existingIncentive.TotalAmount)
                {
                    existingIncentive.UsedAmount = existingIncentive.TotalAmount;
                }

                // Recalculate BalanceAmount
                existingIncentive.BalanceAmount = existingIncentive.TotalAmount - existingIncentive.UsedAmount;
                if (existingIncentive.BalanceAmount < 0) existingIncentive.BalanceAmount = 0; // Ensure non-negative balance

                _context.Entry(existingIncentive).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return existingIncentive;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating incentive: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteIncentiveAsync(int id)
        {
            try
            {
                var incentive = await _context.Incentives.FindAsync(id);
                if (incentive == null)
                    return false;

                _context.Incentives.Remove(incentive);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting incentive: {ex.Message}", ex);
            }
        }

        public async Task<int> GetTotalIncentivesCountAsync()
        {
            return await _context.Incentives.CountAsync();
        }

        public async Task<decimal> GetTotalQualityBonusAmountAsync()
        {
            return await _context.Incentives.SumAsync(i => i.QualityBonus);
        }

        public async Task<decimal> GetTotalLoyaltyBonusAmountAsync()
        {
            return await _context.Incentives.SumAsync(i => i.LoyaltyBonus);
        }

        /// <summary>
        /// Gets the current month's *available* incentive amount for a supplier.
        /// </summary>
        /// <param name="supplierId">The supplier ID</param>
        /// <returns>Available incentive amount for current month (TotalAmount - UsedAmount)</returns>
        public async Task<decimal> GetCurrentIncentiveAmountForSupplier(int supplierId)
        {
            string currentMonth = DateTime.Now.ToString("yyyy-MM");
            var incentive = await _context.Incentives
                .Where(i => i.SupplierId == supplierId && i.Month == currentMonth)
                .FirstOrDefaultAsync();

            return incentive?.BalanceAmount ?? 0; // Return the remaining balance
        }

        /// <summary>
        /// Gets the latest incentive record for a supplier (most recent month)
        /// </summary>
        /// <param name="supplierId">The supplier ID</param>
        /// <returns>Latest incentive record</returns>
        public async Task<Incentive?> GetLatestIncentiveForSupplier(int supplierId)
        {
            return await _context.Incentives
                .Where(i => i.SupplierId == supplierId)
                .OrderByDescending(i => i.CreatedDate)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Updates incentive usage when a payment is made.
        /// Deducts the used amount from the incentive's balance.
        /// </summary>
        /// <param name="supplierId">The supplier ID</param>
        /// <param name="usedAmount">Amount of incentive used in payment</param>
        /// <returns>Success status</returns>
        public async Task<bool> UpdateIncentiveUsage(int supplierId, decimal usedAmount)
        {
            try
            {
                string currentMonth = DateTime.Now.ToString("yyyy-MM");
                var incentive = await _context.Incentives
                    .Where(i => i.SupplierId == supplierId && i.Month == currentMonth)
                    .FirstOrDefaultAsync();

                if (incentive != null && usedAmount > 0)
                {
                    // Ensure usedAmount does not exceed available balance
                    decimal actualUsed = Math.Min(usedAmount, incentive.BalanceAmount);

                    incentive.UsedAmount += actualUsed;
                    incentive.BalanceAmount -= actualUsed;

                    // Ensure balance doesn't go negative
                    if (incentive.BalanceAmount < 0)
                    {
                        incentive.BalanceAmount = 0;
                    }

                    _context.Entry(incentive).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                Console.WriteLine($"Error updating incentive usage: {ex.Message}");
                return false;
            }
        }
    }
}
