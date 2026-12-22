using Microsoft.EntityFrameworkCore;
using paymentManager.Data;
using paymentManager.DTOs;
using paymentManager.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace paymentManager.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ApplicationDbContext _context;

        public SupplierService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SupplierDTO>> GetAllSuppliersAsync()
        {
            return await _context.Suppliers
                .OrderBy(s => s.Name)
                .Select(s => MapToDTO(s))
                .ToListAsync();
        }

        public async Task<IEnumerable<SupplierDTO>> GetActiveSuppliersAsync()
        {
            return await _context.Suppliers
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .Select(s => MapToDTO(s))
                .ToListAsync();
        }

        public async Task<SupplierDTO> GetSupplierByIdAsync(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            return supplier == null ? null : MapToDTO(supplier);
        }

        public async Task<IEnumerable<SupplierDTO>> SearchSuppliersAsync(string term)
        {
            if (string.IsNullOrEmpty(term))
            {
                return await GetActiveSuppliersAsync();
            }

            return await _context.Suppliers
                .Where(s => s.IsActive && s.Name.Contains(term))
                .OrderBy(s => s.Name)
                .Select(s => MapToDTO(s))
                .ToListAsync();
        }

        public async Task<SupplierDTO> CreateSupplierAsync(SupplierDTO supplierDto)
        {
            var supplier = new Supplier
            {
                Name = supplierDto.Name,
                BankAccount = supplierDto.BankAccount,
                IsActive = true // New suppliers are active by default
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            return MapToDTO(supplier);
        }

        public async Task<SupplierDTO> UpdateSupplierAsync(int id, SupplierDTO supplierDto)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null)
            {
                return null; // Or throw KeyNotFoundException
            }

            supplier.Name = supplierDto.Name;
            supplier.BankAccount = supplierDto.BankAccount;
            supplier.IsActive = supplierDto.IsActive;

            await _context.SaveChangesAsync();
            return MapToDTO(supplier);
        }

        public async Task<bool> DeleteSupplierAsync(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null)
            {
                return false;
            }

            // Soft delete
            supplier.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        // Private helper method for consistent mapping
        private static SupplierDTO MapToDTO(Supplier supplier)
        {
            return new SupplierDTO
            {
                SupplierId = supplier.SupplierId,
                Name = supplier.Name,
                BankAccount = supplier.BankAccount,
                IsActive = supplier.IsActive
            };
        }
    }
}