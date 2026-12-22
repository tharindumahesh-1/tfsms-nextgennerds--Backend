using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using paymentManager.Data;
using paymentManager.Models;

namespace paymentManager.Services
{
    public class GreenLeafService
    {
        private readonly ApplicationDbContext _context;

        public GreenLeafService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves the latest green leaf weights (both normal and golden tip) for a given supplier.
        /// "Latest" is determined by the most recent CreatedDate.
        /// </summary>
        /// <param name="supplierId">The ID of the supplier.</param>
        /// <returns>An object containing both normal and golden tip weights, or zeros if no data is found.</returns>
        public async Task<(decimal NormalWeight, decimal GoldenTipWeight)> GetLatestGreenLeafWeightsBySupplierId(int supplierId)
        {
            var latestGreenLeafData = await _context.GreenLeafData
                .Where(gl => gl.SupplierId == supplierId)
                .OrderByDescending(gl => gl.CreatedDate)
                .Select(gl => new { gl.NormalTeaLeafWeight, gl.GoldenTipTeaLeafWeight })
                .FirstOrDefaultAsync();

            if (latestGreenLeafData != null)
            {
                return (latestGreenLeafData.NormalTeaLeafWeight, latestGreenLeafData.GoldenTipTeaLeafWeight);
            }

            return (0, 0); // Return zeros if no data found
        }

        /// <summary>
        /// Retrieves the latest green leaf weight for a given supplier (backward compatibility).
        /// This method returns the sum of normal and golden tip weights.
        /// </summary>
        /// <param name="supplierId">The ID of the supplier.</param>
        /// <returns>The latest total green leaf weight, or 0 if no data is found.</returns>
        public async Task<decimal> GetLatestGreenLeafWeightBySupplierId(int supplierId)
        {
            var latestGreenLeafWeight = await _context.GreenLeafData
                .Where(gl => gl.SupplierId == supplierId)
                .OrderByDescending(gl => gl.CreatedDate) // Order by date to get the latest
                .Select(gl => gl.NormalTeaLeafWeight + gl.GoldenTipTeaLeafWeight)
                .FirstOrDefaultAsync();
            return latestGreenLeafWeight; // Returns 0 if no entry is found for the supplier
        }

        /// <summary>
        /// Retrieves the latest normal tea leaf weight for a given supplier.
        /// </summary>
        /// <param name="supplierId">The ID of the supplier.</param>
        /// <returns>The latest normal tea leaf weight, or 0 if no data is found.</returns>
        public async Task<decimal> GetLatestNormalTeaLeafWeightBySupplierId(int supplierId)
        {
            var weights = await GetLatestGreenLeafWeightsBySupplierId(supplierId);
            return weights.NormalWeight;
        }

        /// <summary>
        /// Retrieves the latest golden tip tea leaf weight for a given supplier.
        /// </summary>
        /// <param name="supplierId">The ID of the supplier.</param>
        /// <returns>The latest golden tip tea leaf weight, or 0 if no data is found.</returns>
        public async Task<decimal> GetLatestGoldenTipTeaLeafWeightBySupplierId(int supplierId)
        {
            var weights = await GetLatestGreenLeafWeightsBySupplierId(supplierId);
            return weights.GoldenTipWeight;
        }

        /// <summary>
        /// Retrieves all green leaf data for a specific supplier.
        /// </summary>
        /// <param name="supplierId">The ID of the supplier.</param>
        /// <returns>List of GreenLeafData for the supplier.</returns>
        public async Task<List<GreenLeafData>> GetGreenLeafDataBySupplier(int supplierId)
        {
            return await _context.GreenLeafData
                .Include(gl => gl.Supplier)
                .Where(gl => gl.SupplierId == supplierId)
                .OrderByDescending(gl => gl.CreatedDate)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves all green leaf data.
        /// </summary>
        /// <returns>List of all GreenLeafData.</returns>
        public async Task<List<GreenLeafData>> GetAllGreenLeafData()
        {
            return await _context.GreenLeafData
                .Include(gl => gl.Supplier)
                .OrderByDescending(gl => gl.CreatedDate)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves total green leaf weights for a supplier within a date range.
        /// </summary>
        /// <param name="supplierId">The ID of the supplier.</param>
        /// <param name="startDate">Start date for the range.</param>
        /// <param name="endDate">End date for the range.</param>
        /// <returns>An object containing total normal and golden tip weights within the date range.</returns>
        public async Task<(decimal TotalNormalWeight, decimal TotalGoldenTipWeight, decimal TotalWeight)> GetTotalGreenLeafWeightsBySupplier(int supplierId, DateTime startDate, DateTime endDate)
        {
            var greenLeafData = await _context.GreenLeafData
                .Where(gl => gl.SupplierId == supplierId &&
                           gl.CreatedDate >= startDate &&
                           gl.CreatedDate <= endDate)
                .ToListAsync();

            var totalNormalWeight = greenLeafData.Sum(gl => gl.NormalTeaLeafWeight);
            var totalGoldenTipWeight = greenLeafData.Sum(gl => gl.GoldenTipTeaLeafWeight);
            var totalWeight = totalNormalWeight + totalGoldenTipWeight;

            return (totalNormalWeight, totalGoldenTipWeight, totalWeight);
        }

        /// <summary>
        /// Retrieves total green leaf weight for a supplier within a date range (backward compatibility).
        /// This method returns the sum of normal and golden tip weights.
        /// </summary>
        /// <param name="supplierId">The ID of the supplier.</param>
        /// <param name="startDate">Start date for the range.</param>
        /// <param name="endDate">End date for the range.</param>
        /// <returns>Total weight within the date range.</returns>
        public async Task<decimal> GetTotalGreenLeafBySupplier(int supplierId, DateTime startDate, DateTime endDate)
        {
            var totalWeight = await _context.GreenLeafData
                .Where(gl => gl.SupplierId == supplierId &&
                           gl.CreatedDate >= startDate &&
                           gl.CreatedDate <= endDate)
                .SumAsync(gl => gl.NormalTeaLeafWeight + gl.GoldenTipTeaLeafWeight);
            return totalWeight;
        }

        /// <summary>
        /// Creates a new green leaf data entry.
        /// </summary>
        /// <param name="greenLeafData">The green leaf data to create.</param>
        /// <returns>The created green leaf data.</returns>
        public async Task<GreenLeafData> CreateGreenLeafData(GreenLeafData greenLeafData)
        {
            greenLeafData.CreatedDate = DateTime.Now;

            // For backward compatibility, set Weight to the sum if it's not already set
            

            _context.GreenLeafData.Add(greenLeafData);
            await _context.SaveChangesAsync();

            return greenLeafData;
        }

        /// <summary>
        /// Updates an existing green leaf data entry.
        /// </summary>
        /// <param name="greenLeafData">The green leaf data to update.</param>
        /// <returns>The updated green leaf data, or null if not found.</returns>
        public async Task<GreenLeafData> UpdateGreenLeafData(GreenLeafData greenLeafData)
        {
            var existingData = await _context.GreenLeafData.FindAsync(greenLeafData.Id);
            if (existingData == null)
                return null;

            existingData.SupplierId = greenLeafData.SupplierId;
            existingData.NormalTeaLeafWeight = greenLeafData.NormalTeaLeafWeight;
            existingData.GoldenTipTeaLeafWeight = greenLeafData.GoldenTipTeaLeafWeight;
            existingData.CreatedBy = greenLeafData.CreatedBy;

            // Update Weight for backward compatibility
            await _context.SaveChangesAsync();
            return existingData;
        }

        /// <summary>
        /// Deletes a green leaf data entry.
        /// </summary>
        /// <param name="id">The ID of the green leaf data to delete.</param>
        /// <returns>True if deleted successfully, false if not found.</returns>
        public async Task<bool> DeleteGreenLeafData(int id)
        {
            var greenLeafData = await _context.GreenLeafData.FindAsync(id);
            if (greenLeafData == null)
                return false;

            _context.GreenLeafData.Remove(greenLeafData);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Gets green leaf data by ID.
        /// </summary>
        /// <param name="id">The ID of the green leaf data.</param>
        /// <returns>The green leaf data, or null if not found.</returns>
        public async Task<GreenLeafData> GetGreenLeafDataById(int id)
        {
            return await _context.GreenLeafData
                .Include(gl => gl.Supplier)
                .FirstOrDefaultAsync(gl => gl.Id == id);
        }

        /// <summary>
        /// Gets green leaf summary for a date range.
        /// </summary>
        /// <param name="startDate">Start date for the range.</param>
        /// <param name="endDate">End date for the range.</param>
        /// <returns>Summary object with totals and averages.</returns>
        public async Task<object> GetGreenLeafSummary(DateTime startDate, DateTime endDate)
        {
            var greenLeafData = await _context.GreenLeafData
                .Where(gl => gl.CreatedDate >= startDate && gl.CreatedDate <= endDate)
                .Include(gl => gl.Supplier)
                .ToListAsync();

            if (!greenLeafData.Any())
            {
                return new
                {
                    TotalEntries = 0,
                    TotalNormalWeight = 0m,
                    TotalGoldenTipWeight = 0m,
                    TotalWeight = 0m,
                    AverageNormalWeight = 0m,
                    AverageGoldenTipWeight = 0m,
                    AverageWeight = 0m,
                    UniqueSuppliers = 0,
                    SupplierBreakdown = new List<object>()
                };
            }

            var totalNormalWeight = greenLeafData.Sum(gl => gl.NormalTeaLeafWeight);
            var totalGoldenTipWeight = greenLeafData.Sum(gl => gl.GoldenTipTeaLeafWeight);
            var totalWeight = totalNormalWeight + totalGoldenTipWeight;

            var supplierBreakdown = greenLeafData
                .GroupBy(gl => gl.SupplierId)
                .Select(g => new
                {
                    SupplierId = g.Key,
                    SupplierName = g.First().Supplier?.Name ?? "Unknown",
                    TotalNormalWeight = g.Sum(gl => gl.NormalTeaLeafWeight),
                    TotalGoldenTipWeight = g.Sum(gl => gl.GoldenTipTeaLeafWeight),
                    TotalWeight = g.Sum(gl => gl.NormalTeaLeafWeight + gl.GoldenTipTeaLeafWeight),
                    EntryCount = g.Count()
                })
                .OrderByDescending(s => s.TotalWeight)
                .ToList();

            return new
            {
                TotalEntries = greenLeafData.Count,
                TotalNormalWeight = totalNormalWeight,
                TotalGoldenTipWeight = totalGoldenTipWeight,
                TotalWeight = totalWeight,
                AverageNormalWeight = greenLeafData.Average(gl => gl.NormalTeaLeafWeight),
                AverageGoldenTipWeight = greenLeafData.Average(gl => gl.GoldenTipTeaLeafWeight),
                AverageWeight = greenLeafData.Average(gl => gl.NormalTeaLeafWeight + gl.GoldenTipTeaLeafWeight),
                UniqueSuppliers = supplierBreakdown.Count,
                SupplierBreakdown = supplierBreakdown
            };
        }
    }
}
