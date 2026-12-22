using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using paymentManager.DTOs;
using paymentManager.Services;

namespace paymentManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncentivesController : ControllerBase
    {
        private readonly IIncentiveService _incentiveService;
        private readonly ILogger<IncentivesController> _logger;

        public IncentivesController(IIncentiveService incentiveService, ILogger<IncentivesController> logger)
        {
            _incentiveService = incentiveService;
            _logger = logger;
        }

        // GET: api/incentives
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IncentiveDTO>>> GetIncentives()
        {
            var incentives = await _incentiveService.GetAllIncentivesAsync();
            return Ok(incentives);
        }

        // GET: api/incentives/5
        [HttpGet("{id}")]
        public async Task<ActionResult<IncentiveDTO>> GetIncentive(int id)
        {
            var incentive = await _incentiveService.GetIncentiveByIdAsync(id);
            if (incentive == null)
            {
                return NotFound();
            }
            return Ok(incentive);
        }

        // GET: api/incentives/supplier/5
        [HttpGet("supplier/{supplierId}")]
        public async Task<ActionResult<IEnumerable<IncentiveDTO>>> GetIncentivesBySupplier(int supplierId)
        {
            var incentives = await _incentiveService.GetIncentivesBySupplierAsync(supplierId);
            return Ok(incentives);
        }

        // GET: api/incentives/supplier/5/available
        [HttpGet("supplier/{supplierId}/available")]
        public async Task<ActionResult<IncentiveDTO>> GetAvailableIncentiveForSupplier(int supplierId)
        {
            var incentive = await _incentiveService.GetLatestAvailableIncentiveForSupplierAsync(supplierId);
            if (incentive == null)
            {
                return NotFound(new { message = "No available incentive found for this supplier." });
            }
            return Ok(incentive);
        }

        // GET: api/incentives/supplier/5/latest - ADD THIS ENDPOINT
        [HttpGet("supplier/{supplierId}/latest")]
        public async Task<ActionResult> GetLatestIncentive(int supplierId)
        {
            try
            {
                _logger.LogInformation("Getting latest incentive for supplier {SupplierId}", supplierId);
                var incentive = await _incentiveService.GetLatestAvailableIncentiveForSupplierAsync(supplierId);
                
                if (incentive == null)
                {
                    return Ok(new { 
                        TotalAmount = 0, 
                        Month = "", 
                        QualityBonus = 0, 
                        LoyaltyBonus = 0,
                        IncentiveId = 0,
                        SupplierId = supplierId,
                        IsUsed = true
                    });
                }

                return Ok(new
                {
                    incentive.TotalAmount,
                    incentive.Month,
                    incentive.QualityBonus,
                    incentive.LoyaltyBonus,
                    incentive.IncentiveId,
                    incentive.SupplierId,
                    incentive.IsUsed
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving latest incentive for supplier {SupplierId}", supplierId);
                return StatusCode(500, $"Error retrieving latest incentive: {ex.Message}");
            }
        }

        // GET: api/incentives/supplier/5/current-amount - ADD THIS ENDPOINT
        [HttpGet("supplier/{supplierId}/current-amount")]
        public async Task<ActionResult<decimal>> GetCurrentIncentiveAmount(int supplierId)
        {
            try
            {
                _logger.LogInformation("Getting current incentive amount for supplier {SupplierId}", supplierId);
                var incentive = await _incentiveService.GetLatestAvailableIncentiveForSupplierAsync(supplierId);
                var amount = incentive?.TotalAmount ?? 0;
                return Ok(amount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving current incentive amount for supplier {SupplierId}", supplierId);
                return StatusCode(500, $"Error retrieving current incentive amount: {ex.Message}");
            }
        }

        // POST: api/incentives/supplier/5/update-usage - ADD THIS ENDPOINT
        [HttpPost("supplier/{supplierId}/update-usage")]
        public async Task<ActionResult<bool>> UpdateIncentiveUsage(int supplierId, [FromBody] IncentiveUsageRequest request)
        {
            try
            {
                _logger.LogInformation("Marking incentive as used for supplier {SupplierId}", supplierId);
                var success = await _incentiveService.MarkIncentiveAsUsedAsync(supplierId);
                return Ok(success);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking incentive as used for supplier {SupplierId}", supplierId);
                return StatusCode(500, $"Error updating incentive usage: {ex.Message}");
            }
        }

        // POST: api/incentives
        [HttpPost]
        public async Task<ActionResult<IncentiveDTO>> CreateIncentive([FromBody] IncentiveCreateDTO incentiveDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _incentiveService.GetIncentiveByMonthAsync(incentiveDto.SupplierId, incentiveDto.Month);
            if (existing != null)
            {
                return Conflict(new { message = $"An incentive already exists for supplier {incentiveDto.SupplierId} for the month {incentiveDto.Month}." });
            }

            var incentiveToCreate = new Models.Incentive
            {
                SupplierId = incentiveDto.SupplierId,
                QualityBonus = incentiveDto.QualityBonus,
                LoyaltyBonus = incentiveDto.LoyaltyBonus,
                Month = incentiveDto.Month,
            };

            var createdIncentive = await _incentiveService.CreateIncentiveAsync(incentiveToCreate);
            var resultDto = await _incentiveService.GetIncentiveByIdAsync(createdIncentive.IncentiveId);
            return CreatedAtAction(nameof(GetIncentive), new { id = createdIncentive.IncentiveId }, resultDto);
        }

        // DELETE: api/incentives/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIncentive(int id)
        {
            try
            {
                await _incentiveService.DeleteIncentiveAsync(id); // Fix: Removed assignment to a variable since the method returns void.
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Attempted to delete a used incentive with id {Id}", id);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Generic error deleting incentive with id {Id}", id);
                return StatusCode(500, new { message = "An unexpected error occurred." });
            }
        }

        // --- Summary Endpoints ---
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetTotalIncentivesCount()
        {
            return Ok(await _incentiveService.GetTotalIncentivesCountAsync());
        }

        [HttpGet("totalQualityBonus")]
        public async Task<ActionResult<decimal>> GetTotalQualityBonusAmount()
        {
            return Ok(await _incentiveService.GetTotalQualityBonusAmountAsync());
        }

        [HttpGet("totalLoyaltyBonus")]
        public async Task<ActionResult<decimal>> GetTotalLoyaltyBonusAmount()
        {
            return Ok(await _incentiveService.GetTotalLoyaltyBonusAmountAsync());
        }
    }

    public class IncentiveUsageRequest
    {
        public decimal UsedAmount { get; set; }
    }
}
