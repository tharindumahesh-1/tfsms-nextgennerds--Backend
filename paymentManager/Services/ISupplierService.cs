using paymentManager.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace paymentManager.Services
{
    /// <summary>
    /// Defines the contract for managing supplier data.
    /// </summary>
    public interface ISupplierService
    {
        /// <summary>
        /// Gets a list of all suppliers, including inactive ones.
        /// </summary>
        Task<IEnumerable<SupplierDTO>> GetAllSuppliersAsync();

        /// <summary>
        /// Gets a list of all currently active suppliers.
        /// This is the primary method used for dropdown lists in the UI.
        /// </summary>
        Task<IEnumerable<SupplierDTO>> GetActiveSuppliersAsync();

        /// <summary>
        /// Gets a single supplier by its primary key.
        /// </summary>
        Task<SupplierDTO> GetSupplierByIdAsync(int id);

        /// <summary>
        /// Searches for active suppliers by a search term.
        /// </summary>
        Task<IEnumerable<SupplierDTO>> SearchSuppliersAsync(string term);

        /// <summary>
        /// Creates a new supplier record.
        /// </summary>
        Task<SupplierDTO> CreateSupplierAsync(SupplierDTO supplierDto);

        /// <summary>
        /// Updates an existing supplier record.
        /// </summary>
        Task<SupplierDTO> UpdateSupplierAsync(int id, SupplierDTO supplierDto);

        /// <summary>
        /// Deactivates a supplier (soft delete).
        /// </summary>
        Task<bool> DeleteSupplierAsync(int id);
    }
}