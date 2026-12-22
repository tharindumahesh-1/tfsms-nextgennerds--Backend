using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using paymentManager.Models;
using paymentManager.Services;
using Microsoft.Extensions.Logging;

namespace paymentManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierTotalPaymentRecordsController : ControllerBase
    {
        private readonly ISupplierTotalPaymentRecordService _service;
        private readonly ILogger<SupplierTotalPaymentRecordsController> _logger;

        public SupplierTotalPaymentRecordsController(ISupplierTotalPaymentRecordService service, ILogger<SupplierTotalPaymentRecordsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: api/SupplierTotalPaymentRecords
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplierTotalPaymentRecord>>> GetSupplierTotalPaymentRecords()
        {
            try
            {
                _logger.LogInformation("Fetching all supplier total payment records.");
                var records = await _service.GetSupplierTotalPaymentRecordsAsync();
                return Ok(records);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all supplier total payment records.");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/SupplierTotalPaymentRecords/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SupplierTotalPaymentRecord>> GetSupplierTotalPaymentRecord(int id)
        {
            try
            {
                _logger.LogInformation("Fetching supplier total payment record with ID: {RecordId}", id);
                var record = await _service.GetSupplierTotalPaymentRecordByIdAsync(id);
                if (record == null)
                {
                    _logger.LogWarning("Supplier total payment record with ID: {RecordId} not found.", id);
                    return NotFound();
                }
                return Ok(record);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching supplier total payment record with ID: {RecordId}", id);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: api/SupplierTotalPaymentRecords
        [HttpPost]
        public async Task<ActionResult<SupplierTotalPaymentRecord>> CreateSupplierTotalPaymentRecord(SupplierTotalPaymentRecord record)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for CreateSupplierTotalPaymentRecord: {@ModelState}", ModelState);
                    return BadRequest(ModelState);
                }
                string username = User.Identity?.Name ?? "System"; // Replace with actual user context
                _logger.LogInformation("Creating supplier total payment record for supplier {SupplierId} by {Username}", record.SupplierId, username);
                var createdRecord = await _service.CreateSupplierTotalPaymentRecordAsync(record, username);
                return CreatedAtAction(nameof(GetSupplierTotalPaymentRecord), new { id = createdRecord.Id }, createdRecord);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating supplier total payment record for request: {@Record}", record);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT: api/SupplierTotalPaymentRecords/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplierTotalPaymentRecord(int id, SupplierTotalPaymentRecord record)
        {
            try
            {
                if (id != record.Id)
                {
                    _logger.LogWarning("Mismatched ID in URL and request body for update. URL ID: {UrlId}, Request ID: {RequestId}", id, record.Id);
                    return BadRequest("ID mismatch");
                }
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for UpdateSupplierTotalPaymentRecord (ID: {RecordId}): {@ModelState}", id, ModelState);
                    return BadRequest(ModelState);
                }
                string username = User.Identity?.Name ?? "System"; // Replace with actual user context
                _logger.LogInformation("Updating supplier total payment record with ID: {RecordId} by {Username}", id, username);
                var updatedRecord = await _service.UpdateSupplierTotalPaymentRecordAsync(record, username);
                if (updatedRecord == null)
                {
                    _logger.LogWarning("Supplier total payment record with ID: {RecordId} not found for update.", id);
                    return NotFound();
                }
                _logger.LogInformation("Supplier total payment record {RecordId} updated successfully.", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating supplier total payment record with ID: {RecordId} for request: {@Record}", id, record);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // DELETE: api/SupplierTotalPaymentRecords/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplierTotalPaymentRecord(int id)
        {
            try
            {
                string username = User.Identity?.Name ?? "System"; // Replace with actual user context
                _logger.LogInformation("Deleting supplier total payment record with ID: {RecordId} by {Username}", id, username);
                var result = await _service.DeleteSupplierTotalPaymentRecordAsync(id, username);
                if (!result)
                {
                    _logger.LogWarning("Supplier total payment record with ID: {RecordId} not found for deletion.", id);
                    return NotFound();
                }
                _logger.LogInformation("Supplier total payment record {RecordId} deleted successfully.", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting supplier total payment record with ID: {RecordId}", id);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/SupplierTotalPaymentRecords/export?format=csv
        [HttpGet("export")]
        public async Task<ActionResult> ExportSupplierTotalPaymentRecords([FromQuery] string format = "csv")
        {
            try
            {
                _logger.LogInformation("Exporting supplier total payment records in format: {Format}", format);
                var exportData = await _service.ExportSupplierTotalPaymentRecordsAsync(format);
                if (exportData == null)
                {
                    _logger.LogWarning("Invalid export format requested: {Format}", format);
                    return BadRequest(new { message = "Invalid export format" });
                }

                var contentType = "text/csv";
                var fileName = $"supplier-total-payments-export.csv"; // Always CSV for Excel compatibility

                return File(exportData, contentType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting supplier total payment records in format: {Format}", format);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }
    }
}
