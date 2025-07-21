using Microsoft.AspNetCore.Mvc;
using paymentManager.DTOs;
using paymentManager.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace paymentManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _supplierService;
        private readonly IIncentiveService _incentiveService;
        private readonly ILogger<SuppliersController> _logger;

        public SuppliersController(
            ISupplierService supplierService,
            IIncentiveService incentiveService,
            ILogger<SuppliersController> logger)
        {
            _supplierService = supplierService;
            _incentiveService = incentiveService;
            _logger = logger;
        }

        // GET: api/suppliers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplierDTO>>> GetSuppliers()
        {
            var suppliers = await _supplierService.GetAllSuppliersAsync();
            return Ok(suppliers);
        }

        // GET: api/suppliers/active
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<SupplierDTO>>> GetActiveSuppliers()
        {
            var suppliers = await _supplierService.GetActiveSuppliersAsync();
            return Ok(suppliers);
        }

        // GET: api/suppliers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SupplierDTO>> GetSupplier(int id)
        {
            var supplier = await _supplierService.GetSupplierByIdAsync(id);
            return supplier == null ? NotFound() : Ok(supplier);
        }

        // GET: api/suppliers/5/details - NEW ENDPOINT
        [HttpGet("{id}/details")]
        public async Task<ActionResult> GetSupplierDetails(int id)
        {
            try
            {
                var supplier = await _supplierService.GetSupplierByIdAsync(id);
                if (supplier == null)
                {
                    return NotFound();
                }

                var incentive = await _incentiveService.GetLatestAvailableIncentiveForSupplierAsync(id);

                return Ok(new
                {
                    Supplier = supplier,
                    Incentive = incentive
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting supplier details for id {Id}", id);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/suppliers/search?term=value
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<SupplierDTO>>> SearchSuppliers([FromQuery] string term)
        {
            var suppliers = await _supplierService.SearchSuppliersAsync(term);
            return Ok(suppliers);
        }

        // POST: api/suppliers
        [HttpPost]
        public async Task<ActionResult<SupplierDTO>> CreateSupplier(SupplierDTO supplierDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdSupplier = await _supplierService.CreateSupplierAsync(supplierDto);
            return CreatedAtAction(nameof(GetSupplier), new { id = createdSupplier.SupplierId }, createdSupplier);
        }

        // PUT: api/suppliers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplier(int id, SupplierDTO supplierDto)
        {
            if (id != supplierDto.SupplierId)
            {
                return BadRequest("ID mismatch.");
            }
            var updatedSupplier = await _supplierService.UpdateSupplierAsync(id, supplierDto);
            return updatedSupplier == null ? NotFound() : NoContent();
        }

        // DELETE: api/suppliers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var success = await _supplierService.DeleteSupplierAsync(id);
            return !success ? NotFound() : NoContent();
        }
    }
}
