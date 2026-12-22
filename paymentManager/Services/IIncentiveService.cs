using paymentManager.Models;
using paymentManager.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace paymentManager.Services
{
    /// <summary>
    /// Defines the contract for managing supplier incentives.
    /// This service handles the creation, retrieval, and deletion of incentives,
    /// and enforces the business rule that used incentives cannot be deleted.
    /// </summary>
    public interface IIncentiveService
    {
        // --- Core CRUD and List Methods ---

        /// <summary>
        /// Gets a list of all incentives, including their usage status.
        /// </summary>
        Task<IEnumerable<IncentiveDTO>> GetAllIncentivesAsync();

        /// <summary>
        /// Gets a single incentive by its primary key.
        /// </summary>
        Task<IncentiveDTO> GetIncentiveByIdAsync(int id);

        /// <summary>
        /// Gets all incentives for a specific supplier.
        /// </summary>
        Task<IEnumerable<IncentiveDTO>> GetIncentivesBySupplierAsync(int supplierId);

        /// <summary>
        //* Creates a new incentive record.
        /// </summary>
        Task<Incentive> CreateIncentiveAsync(Incentive incentive);

        /// <summary>
        /// Deletes an incentive record if it has not been used.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">Thrown if the incentive has already been used.</exception>
        /// <exception cref="System.Collections.Generic.KeyNotFoundException">Thrown if the incentive does not exist.</exception>
        Task DeleteIncentiveAsync(int id);


        // --- Payment Integration and Business Logic Methods ---

        /// <summary>
        /// Gets the latest available (unused) incentive for a specific supplier.
        /// Used by the payment module to determine if an incentive can be applied.
        /// </summary>
        Task<IncentiveDTO> GetLatestAvailableIncentiveForSupplierAsync(int supplierId);

        /// <summary>
        /// Checks if an incentive already exists for a given supplier and month to prevent duplicates.
        /// </summary>
        Task<IncentiveDTO> GetIncentiveByMonthAsync(int supplierId, string month);


        // --- Summary/Dashboard Methods ---

        /// <summary>
        /// Gets the total count of all incentive records.
        /// </summary>
        Task<int> GetTotalIncentivesCountAsync();

        /// <summary>
        /// Gets the sum of all QualityBonus amounts.
        /// </summary>
        Task<decimal> GetTotalQualityBonusAmountAsync();


        Task<decimal> GetTotalLoyaltyBonusAmountAsync();

        // Payment integration methods
        Task<bool> MarkIncentiveAsUsedAsync(int supplierId);


        /// <summary>
        /// Gets the sum of all LoyaltyBonus amounts.
    }   /// </summary>
    
}

