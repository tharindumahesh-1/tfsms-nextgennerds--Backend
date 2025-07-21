using Microsoft.EntityFrameworkCore;
using paymentManager.Data;
using paymentManager.DTOs;
using paymentManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
            return await _context.Incentives
                .Include(i => i.Supplier)
                .OrderByDescending(i => i.CreatedDate)
                .Select(i => MapToDTO(i))
                .ToListAsync();
        }

        public async Task<IncentiveDTO> GetIncentiveByIdAsync(int id)
        {
            var incentive = await _context.Incentives
                .Include(i => i.Supplier)
                .FirstOrDefaultAsync(i => i.IncentiveId == id);

            return incentive == null ? null : MapToDTO(incentive);
        }

        public async Task<IEnumerable<IncentiveDTO>> GetIncentivesBySupplierAsync(int supplierId)
        {
            return await _context.Incentives
                .Include(i => i.Supplier)
                .Where(i => i.SupplierId == supplierId)
                .OrderByDescending(i => i.CreatedDate)
                .Select(i => MapToDTO(i))
                .ToListAsync();
        }

        public async Task<IncentiveDTO> GetLatestAvailableIncentiveForSupplierAsync(int supplierId)
        {
            var incentive = await _context.Incentives
                .Include(i => i.Supplier)
                .Where(i => i.SupplierId == supplierId && !i.IsUsed) // Find one that is NOT used
                .OrderByDescending(i => i.CreatedDate)
                .FirstOrDefaultAsync();

            return incentive == null ? null : MapToDTO(incentive);
        }

        public async Task<IncentiveDTO> GetIncentiveByMonthAsync(int supplierId, string month)
        {
            var incentive = await _context.Incentives
                .Include(i => i.Supplier)
                .FirstOrDefaultAsync(i => i.SupplierId == supplierId && i.Month == month);

            return incentive == null ? null : MapToDTO(incentive);
        }

        public async Task<Incentive> CreateIncentiveAsync(Incentive incentive)
        {
            // Calculate total amount and set initial state
            incentive.TotalAmount = incentive.QualityBonus + incentive.LoyaltyBonus;
            incentive.IsUsed = false;
            incentive.CreatedDate = DateTime.Now;

            _context.Incentives.Add(incentive);
            await _context.SaveChangesAsync();
            return incentive;
        }

        public async Task DeleteIncentiveAsync(int id)
        {
            var incentive = await _context.Incentives.FindAsync(id);
            if (incentive == null)
            {
                throw new KeyNotFoundException("Incentive not found.");
            }

            if (incentive.IsUsed)
            {
                throw new InvalidOperationException("This incentive has been applied to a payment and cannot be deleted.");
            }

            _context.Incentives.Remove(incentive);
            await _context.SaveChangesAsync();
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

        // Helper method to map entity to DTO, ensuring consistency.
        private static IncentiveDTO MapToDTO(Incentive incentive)
        {
            return new IncentiveDTO
            {
                IncentiveId = incentive.IncentiveId,
                SupplierId = incentive.SupplierId,
                SupplierName = incentive.Supplier?.Name ?? "N/A",
                QualityBonus = incentive.QualityBonus,
                LoyaltyBonus = incentive.LoyaltyBonus,
                TotalAmount = incentive.TotalAmount,
                Month = incentive.Month,
                CreatedDate = incentive.CreatedDate,
                IsUsed = incentive.IsUsed
            };
        }

        public Task<bool> MarkIncentiveAsUsedAsync(int supplierId)
        {
            throw new NotImplementedException();
        }
    }
}