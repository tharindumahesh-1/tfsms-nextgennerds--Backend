using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using paymentManager.Data;
using paymentManager.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace paymentManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GreenLeafController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GreenLeafController> _logger;

        public GreenLeafController(ApplicationDbContext context, ILogger<GreenLeafController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/greenleaf
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GreenLeafData>>> GetGreenLeafData()
        {
            try
            {
                var greenLeafData = await _context.GreenLeafData
                    .Include(g => g.Supplier)
                    .OrderByDescending(g => g.CreatedDate)
                    .ToListAsync();

                return Ok(greenLeafData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching green leaf data");
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/greenleaf/supplier/5
        [HttpGet("supplier/{supplierId}")]
        public async Task<ActionResult<IEnumerable<GreenLeafData>>> GetGreenLeafDataBySupplier(int supplierId)
        {
            try
            {
                var greenLeafData = await _context.GreenLeafData
                    .Where(g => g.SupplierId == supplierId)
                    .Include(g => g.Supplier)
                    .OrderByDescending(g => g.CreatedDate)
                    .ToListAsync();

                return Ok(greenLeafData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching green leaf data for supplier {SupplierId}", supplierId);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/greenleaf/supplier/5/latest-weights
        [HttpGet("supplier/{supplierId}/latest-weights")]
        public async Task<ActionResult<object>> GetLatestGreenLeafWeights(int supplierId)
        {
            try
            {
                var latestGreenLeaf = await _context.GreenLeafData
                    .Where(g => g.SupplierId == supplierId)
                    .OrderByDescending(g => g.CreatedDate)
                    .FirstOrDefaultAsync();

                if (latestGreenLeaf == null)
                {
                    return Ok(new { NormalTeaLeafWeight = 0, GoldenTipTeaLeafWeight = 0 });
                }

                return Ok(new
                {
                    NormalTeaLeafWeight = latestGreenLeaf.NormalTeaLeafWeight,
                    GoldenTipTeaLeafWeight = latestGreenLeaf.GoldenTipTeaLeafWeight
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching latest green leaf weights for supplier {SupplierId}", supplierId);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/greenleaf/supplier/5/total
        [HttpGet("supplier/{supplierId}/total")]
        public async Task<ActionResult<decimal>> GetTotalGreenLeafBySupplier(
            int supplierId,
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                var totalNormalWeight = await _context.GreenLeafData
                    .Where(g => g.SupplierId == supplierId &&
                               g.CreatedDate >= startDate &&
                               g.CreatedDate <= endDate)
                    .SumAsync(g => g.NormalTeaLeafWeight);

                var totalGoldenTipWeight = await _context.GreenLeafData
                    .Where(g => g.SupplierId == supplierId &&
                               g.CreatedDate >= startDate &&
                               g.CreatedDate <= endDate)
                    .SumAsync(g => g.GoldenTipTeaLeafWeight);

                return Ok(totalNormalWeight + totalGoldenTipWeight);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching total green leaf for supplier {SupplierId}", supplierId);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // POST: api/greenleaf
        [HttpPost]
        public async Task<ActionResult<GreenLeafData>> CreateGreenLeafData(GreenLeafData greenLeafData)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                greenLeafData.CreatedDate = DateTime.Now;
                greenLeafData.CreatedBy = User.Identity?.Name ?? "System";

                _context.GreenLeafData.Add(greenLeafData);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetGreenLeafDataBySupplier),
                    new { supplierId = greenLeafData.SupplierId }, greenLeafData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating green leaf data");
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }
    }
}
