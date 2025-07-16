//using Microsoft.AspNetCore.Mvc;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using paymentManager.Models;
//using paymentManager.Services;
//using paymentManager.DTOs;
//using Microsoft.Extensions.Logging; // Added for logging

//namespace paymentManager.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class PaymentsController : ControllerBase
//    {
//        private readonly IPaymentService _paymentService;
//        private readonly ILogger<PaymentsController> _logger; // Added for logging

//        public PaymentsController(IPaymentService paymentService, ILogger<PaymentsController> logger) // Injected ILogger
//        {
//            _paymentService = paymentService;
//            _logger = logger; // Assigned logger
//        }

//        // GET: api/payments
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<PaymentDTO>>> GetPayments()
//        {
//            try
//            {
//                _logger.LogInformation("Fetching all payments.");
//                var payments = await _paymentService.GetPaymentsAsync();
//                var paymentDTOs = payments.Select(p => MapToPaymentDTO(p)).ToList();
//                return Ok(paymentDTOs);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching all payments.");
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // GET: api/payments/5
//        [HttpGet("{id}")]
//        public async Task<ActionResult<PaymentDTO>> GetPayment(int id)
//        {
//            try
//            {
//                _logger.LogInformation("Fetching payment with ID: {PaymentId}", id);
//                var payment = await _paymentService.GetPaymentByIdAsync(id);
//                if (payment == null)
//                {
//                    _logger.LogWarning("Payment with ID: {PaymentId} not found.", id);
//                    return NotFound(new { message = "Payment not found" });
//                }
//                var paymentDTO = MapToPaymentDTO(payment);
//                return Ok(paymentDTO);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching payment with ID: {PaymentId}", id);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // GET: api/payments/supplier/5 - Match frontend service call
//        [HttpGet("supplier/{supplierId}")]
//        public async Task<ActionResult<IEnumerable<PaymentDTO>>> GetPaymentsBySupplier(int supplierId)
//        {
//            try
//            {
//                _logger.LogInformation("Fetching payments for supplier ID: {SupplierId}", supplierId);
//                var payments = await _paymentService.GetPaymentsBySupplierAsync(supplierId);
//                var paymentDTOs = payments.Select(p => MapToPaymentDTO(p)).ToList();
//                return Ok(paymentDTOs);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching payments for supplier ID: {SupplierId}", supplierId);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // GET: api/payments/method/Cash - Match frontend service call
//        [HttpGet("method/{method}")]
//        public async Task<ActionResult<IEnumerable<PaymentDTO>>> GetPaymentsByMethod(string method)
//        {
//            try
//            {
//                _logger.LogInformation("Fetching payments by method: {PaymentMethod}", method);
//                var payments = await _paymentService.GetPaymentsByMethodAsync(method);
//                var paymentDTOs = payments.Select(p => MapToPaymentDTO(p)).ToList();
//                return Ok(paymentDTOs);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching payments by method: {PaymentMethod}", method);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // GET: api/payments/date-range?startDate=2023-01-01&endDate=2023-12-31
//        [HttpGet("date-range")]
//        public async Task<ActionResult<IEnumerable<PaymentDTO>>> GetPaymentsByDateRange(
//            [FromQuery] DateTime startDate,
//            [FromQuery] DateTime endDate)
//        {
//            try
//            {
//                _logger.LogInformation("Fetching payments by date range: {StartDate} to {EndDate}", startDate, endDate);
//                var payments = await _paymentService.GetPaymentsByDateRangeAsync(startDate, endDate);
//                var paymentDTOs = payments.Select(p => MapToPaymentDTO(p)).ToList();
//                return Ok(paymentDTOs);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching payments by date range: {StartDate} to {EndDate}", startDate, endDate);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // POST: api/payments - Accept Payment object directly like frontend sends
//        [HttpPost]
//        public async Task<ActionResult<PaymentDTO>> CreatePayment(PaymentCreateRequest request)
//        {
//            try
//            {
//                if (!ModelState.IsValid)
//                {
//                    _logger.LogWarning("Invalid model state for CreatePayment: {@ModelState}", ModelState);
//                    return BadRequest(ModelState);
//                }
//                // Map request to Payment entity
//                var payment = MapToPaymentEntity(request);
//                // Get username from claims (in a real app with auth)
//                string username = User.Identity?.Name ?? "System";
//                _logger.LogInformation("Creating payment for supplier {SupplierId} by {Username}", request.SupplierId, username);
//                var createdPayment = await _paymentService.CreatePaymentAsync(payment, username);
//                var paymentDto = MapToPaymentDTO(createdPayment);
//                _logger.LogInformation("Payment created successfully with ID: {PaymentId}", createdPayment.PaymentId);
//                return CreatedAtAction(nameof(GetPayment), new { id = createdPayment.PaymentId }, paymentDto);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error creating payment for request: {@Request}", request);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // PUT: api/payments/5
//        [HttpPut("{id}")]
//        public async Task<IActionResult> UpdatePayment(int id, PaymentCreateRequest request)
//        {
//            try
//            {
//                if (!ModelState.IsValid)
//                {
//                    _logger.LogWarning("Invalid model state for UpdatePayment (ID: {PaymentId}): {@ModelState}", id, ModelState);
//                    return BadRequest(ModelState);
//                }
//                var payment = MapToPaymentEntity(request);
//                payment.PaymentId = id;
//                // Get username from claims (in a real app with auth)
//                string username = User.Identity?.Name ?? "System";
//                _logger.LogInformation("Updating payment with ID: {PaymentId} by {Username}", id, username);
//                var updatedPayment = await _paymentService.UpdatePaymentAsync(payment, username);
//                if (updatedPayment == null)
//                {
//                    _logger.LogWarning("Payment with ID: {PaymentId} not found for update.", id);
//                    return NotFound(new { message = "Payment not found" });
//                }
//                _logger.LogInformation("Payment with ID: {PaymentId} updated successfully.", id);
//                return NoContent();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error updating payment with ID: {PaymentId} for request: {@Request}", id, request);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // DELETE: api/payments/5
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> DeletePayment(int id)
//        {
//            try
//            {
//                // Get username from claims (in a real app with auth)
//                string username = User.Identity?.Name ?? "System";
//                _logger.LogInformation("Deleting payment with ID: {PaymentId} by {Username}", id, username);
//                var result = await _paymentService.DeletePaymentAsync(id, username);
//                if (!result)
//                {
//                    _logger.LogWarning("Payment with ID: {PaymentId} not found for deletion.", id);
//                    return NotFound(new { message = "Payment not found" });
//                }
//                _logger.LogInformation("Payment with ID: {PaymentId} deleted successfully.", id);
//                return NoContent();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting payment with ID: {PaymentId}", id);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // GET: api/payments/count - Match frontend service call
//        [HttpGet("count")]
//        public async Task<ActionResult<int>> GetTotalPaymentsCount()
//        {
//            try
//            {
//                _logger.LogInformation("Fetching total payments count.");
//                var count = await _paymentService.GetTotalPaymentsCountAsync();
//                return Ok(count);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching total payments count.");
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // GET: api/payments/totalAmount - Match frontend service call
//        [HttpGet("totalAmount")]
//        public async Task<ActionResult<decimal>> GetTotalPaymentsAmount()
//        {
//            try
//            {
//                _logger.LogInformation("Fetching total payments amount.");
//                var total = await _paymentService.GetTotalPaymentsAmountAsync();
//                return Ok(total);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching total payments amount.");
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // GET: api/payments/totalByMethod/Cash - Match frontend service call
//        [HttpGet("totalByMethod/{method}")]
//        public async Task<ActionResult<decimal>> GetTotalPaymentsByMethod(string method)
//        {
//            try
//            {
//                _logger.LogInformation("Fetching total payments by method: {PaymentMethod}", method);
//                var total = await _paymentService.GetTotalPaymentsByMethodAsync(method);
//                return Ok(total);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching total payments by method: {PaymentMethod}", method);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // GET: api/payments/summary - Match frontend service call
//        [HttpGet("summary")]
//        public async Task<ActionResult<object>> GetPaymentSummary(
//            [FromQuery] DateTime? startDate = null,
//            [FromQuery] DateTime? endDate = null)
//        {
//            try
//            {
//                _logger.LogInformation("Fetching payment summary for date range: {StartDate} to {EndDate}", startDate, endDate);
//                var summary = await _paymentService.GetPaymentSummaryAsync(startDate, endDate);
//                return Ok(summary);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching payment summary for date range: {StartDate} to {EndDate}", startDate, endDate);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // POST: api/payments/validate - Match frontend service call
//        [HttpPost("validate")]
//        public async Task<ActionResult<object>> ValidatePayment(PaymentCreateRequest request)
//        {
//            try
//            {
//                _logger.LogInformation("Validating payment request for supplier {SupplierId}", request.SupplierId);
//                var validation = await _paymentService.ValidatePaymentAsync(request);
//                return Ok(validation);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error validating payment request for supplier {SupplierId}", request.SupplierId);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // GET: api/payments/5/history - Match frontend service call
//        [HttpGet("{id}/history")]
//        public async Task<ActionResult<IEnumerable<object>>> GetPaymentHistory(int id)
//        {
//            try
//            {
//                _logger.LogInformation("Fetching payment history for payment ID: {PaymentId}", id);
//                var history = await _paymentService.GetPaymentHistoryAsync(id);
//                return Ok(history);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching payment history for payment ID: {PaymentId}", id);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // GET: api/payments/5/receipt - Match frontend service call
//        [HttpGet("{id}/receipt")]
//        public async Task<ActionResult> GeneratePaymentReceipt(int id)
//        {
//            try
//            {
//                _logger.LogInformation("Generating payment receipt for payment ID: {PaymentId}", id);
//                var receipt = await _paymentService.GeneratePaymentReceiptAsync(id);
//                if (receipt == null)
//                {
//                    _logger.LogWarning("Payment with ID: {PaymentId} not found for receipt generation.", id);
//                    return NotFound(new { message = "Payment not found" });
//                }
//                return File(receipt, "application/pdf", $"payment-receipt-{id}.pdf");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error generating payment receipt for payment ID: {PaymentId}", id);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        // GET: api/payments/export - Match frontend service call
//        [HttpGet("export")]
//        public async Task<ActionResult> ExportPayments(
//            [FromQuery] string format = "csv",
//            [FromQuery] DateTime? startDate = null,
//            [FromQuery] DateTime? endDate = null)
//        {
//            try
//            {
//                _logger.LogInformation("Exporting payments in format: {Format} for date range: {StartDate} to {EndDate}", format, startDate, endDate);
//                var exportData = await _paymentService.ExportPaymentsAsync(format, startDate, endDate);
//                if (exportData == null)
//                {
//                    _logger.LogWarning("Invalid export format requested: {Format}", format);
//                    return BadRequest(new { message = "Invalid export format" });
//                }
//                var contentType = format.ToLower() == "excel" ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" : "text/csv";
//                var fileName = $"payments-export.{(format.ToLower() == "excel" ? "xlsx" : "csv")}";
//                return File(exportData, contentType, fileName);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error exporting payments in format: {Format}", format);
//                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
//            }
//        }

//        /// <summary>
//        /// GET: api/payments/supplier-totals
//        /// Retrieves the total amount paid for each supplier.
//        /// </summary>
//        [HttpGet("supplier-totals")]
//        public async Task<ActionResult<IEnumerable<SupplierTotalPaymentDTO>>> GetSupplierTotalPayments()
//        {
//            try
//            {
//                _logger.LogInformation("Fetching total payments by supplier.");
//                var supplierTotals = await _paymentService.GetTotalPaymentsBySupplierAsync();
//                return Ok(supplierTotals);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching total payments by supplier.");
//                return StatusCode(500, $"Internal server error: {ex.Message}");
//            }
//        }

//        // GET: api/payments/history (for all history, not just for a specific payment ID)
//        [HttpGet("history")]
//        public async Task<ActionResult<IEnumerable<PaymentHistory>>> GetAllPaymentHistory()
//        {
//            try
//            {
//                _logger.LogInformation("Getting all payment history records.");
//                var history = await _paymentService.GetPaymentHistoryAsync();
//                return Ok(history);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting all payment history records.");
//                return StatusCode(500, $"Internal server error: {ex.Message}");
//            }
//        }

//        // Updated mapping methods to match your existing Supplier model structure
//        private PaymentDTO MapToPaymentDTO(Payment payment)
//        {
//            return new PaymentDTO
//            {
//                PaymentId = payment.PaymentId,
//                SupplierId = payment.SupplierId,
//                LeafWeight = payment.LeafWeight,
//                Rate = payment.Rate,
//                GrossAmount = payment.GrossAmount,
//                AdvanceDeduction = payment.AdvanceDeduction,
//                DebtDeduction = payment.DebtDeduction,
//                IncentiveAddition = payment.IncentiveAddition,
//                NetAmount = payment.NetAmount,
//                PaymentMethod = payment.PaymentMethod,
//                PaymentDate = payment.PaymentDate,
//                CreatedBy = payment.CreatedBy ?? "System",
//                CreatedDate = payment.CreatedDate,
//                Supplier = payment.Supplier != null ? new SupplierDTO
//                {
//                    SupplierId = payment.Supplier.SupplierId,
//                    Name = payment.Supplier.Name ?? "",
//                    Contact = payment.Supplier.Contact ?? "",
//                    Area = payment.Supplier.Area ?? "",
//                    JoinDate = payment.Supplier.JoinDate,
//                    IsActive = payment.Supplier.IsActive
//                } : null,
//                Receipts = new List<PaymentReceiptDTO>()
//            };
//        }

//        private Payment MapToPaymentEntity(PaymentCreateRequest request)
//        {
//            return new Payment
//            {
//                PaymentId = request.PaymentId,
//                SupplierId = request.SupplierId,
//                LeafWeight = request.LeafWeight,
//                Rate = request.Rate,
//                GrossAmount = request.GrossAmount,
//                AdvanceDeduction = request.AdvanceDeduction,
//                DebtDeduction = request.DebtDeduction,
//                IncentiveAddition = request.IncentiveAddition,
//                NetAmount = request.NetAmount,
//                PaymentMethod = request.PaymentMethod,
//                PaymentDate = request.PaymentDate,
//                CreatedBy = request.CreatedBy,
//                CreatedDate = request.CreatedDate
//            };
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using paymentManager.Models;
using paymentManager.Services;
using paymentManager.DTOs;
using Microsoft.Extensions.Logging;

namespace paymentManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(IPaymentService paymentService, ILogger<PaymentsController> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        // GET: api/payments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentDTO>>> GetPayments()
        {
            try
            {
                _logger.LogInformation("Fetching all payments.");
                var payments = await _paymentService.GetPaymentsAsync();
                var paymentDTOs = payments.Select(p => MapToPaymentDTO(p)).ToList();
                return Ok(paymentDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all payments.");
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/payments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentDTO>> GetPayment(int id)
        {
            try
            {
                _logger.LogInformation("Fetching payment with ID: {PaymentId}", id);
                var payment = await _paymentService.GetPaymentByIdAsync(id);
                if (payment == null)
                {
                    _logger.LogWarning("Payment with ID: {PaymentId} not found.", id);
                    return NotFound(new { message = "Payment not found" });
                }
                var paymentDTO = MapToPaymentDTO(payment);
                return Ok(paymentDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payment with ID: {PaymentId}", id);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/payments/supplier/5
        [HttpGet("supplier/{supplierId}")]
        public async Task<ActionResult<IEnumerable<PaymentDTO>>> GetPaymentsBySupplier(int supplierId)
        {
            try
            {
                _logger.LogInformation("Fetching payments for supplier ID: {SupplierId}", supplierId);
                var payments = await _paymentService.GetPaymentsBySupplierAsync(supplierId);
                var paymentDTOs = payments.Select(p => MapToPaymentDTO(p)).ToList();
                return Ok(paymentDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payments for supplier ID: {SupplierId}", supplierId);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/payments/method/Cash
        [HttpGet("method/{method}")]
        public async Task<ActionResult<IEnumerable<PaymentDTO>>> GetPaymentsByMethod(string method)
        {
            try
            {
                _logger.LogInformation("Fetching payments by method: {PaymentMethod}", method);
                var payments = await _paymentService.GetPaymentsByMethodAsync(method);
                var paymentDTOs = payments.Select(p => MapToPaymentDTO(p)).ToList();
                return Ok(paymentDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payments by method: {PaymentMethod}", method);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/payments/date-range?startDate=2023-01-01&endDate=2023-12-31
        [HttpGet("date-range")]
        public async Task<ActionResult<IEnumerable<PaymentDTO>>> GetPaymentsByDateRange(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                _logger.LogInformation("Fetching payments by date range: {StartDate} to {EndDate}", startDate, endDate);
                var payments = await _paymentService.GetPaymentsByDateRangeAsync(startDate, endDate);
                var paymentDTOs = payments.Select(p => MapToPaymentDTO(p)).ToList();
                return Ok(paymentDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payments by date range: {StartDate} to {EndDate}", startDate, endDate);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // POST: api/payments
        [HttpPost]
        public async Task<ActionResult<PaymentDTO>> CreatePayment(PaymentCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for CreatePayment: {@ModelState}", ModelState);
                    return BadRequest(ModelState);
                }
                var payment = MapToPaymentEntity(request);
                string username = User.Identity?.Name ?? "System";
                _logger.LogInformation("Creating payment for supplier {SupplierId} by {Username}", request.SupplierId, username);
                var createdPayment = await _paymentService.CreatePaymentAsync(payment, username);
                var paymentDto = MapToPaymentDTO(createdPayment);
                _logger.LogInformation("Payment created successfully with ID: {PaymentId}", createdPayment.PaymentId);
                return CreatedAtAction(nameof(GetPayment), new { id = createdPayment.PaymentId }, paymentDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment for request: {@Request}", request);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // PUT: api/payments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePayment(int id, PaymentCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for UpdatePayment (ID: {PaymentId}): {@ModelState}", id, ModelState);
                    return BadRequest(ModelState);
                }
                var payment = MapToPaymentEntity(request);
                payment.PaymentId = id;
                string username = User.Identity?.Name ?? "System";
                _logger.LogInformation("Updating payment with ID: {PaymentId} by {Username}", id, username);
                var updatedPayment = await _paymentService.UpdatePaymentAsync(payment, username);
                if (updatedPayment == null)
                {
                    _logger.LogWarning("Payment with ID: {PaymentId} not found for update.", id);
                    return NotFound(new { message = "Payment not found" });
                }
                _logger.LogInformation("Payment with ID: {PaymentId} updated successfully.", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment with ID: {PaymentId} for request: {@Request}", id, request);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // DELETE: api/payments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePayment(int id)
        {
            try
            {
                string username = User.Identity?.Name ?? "System";
                _logger.LogInformation("Deleting payment with ID: {PaymentId} by {Username}", id, username);
                var result = await _paymentService.DeletePaymentAsync(id, username);
                if (!result)
                {
                    _logger.LogWarning("Payment with ID: {PaymentId} not found for deletion.", id);
                    return NotFound(new { message = "Payment not found" });
                }
                _logger.LogInformation("Payment with ID: {PaymentId} deleted successfully.", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting payment with ID: {PaymentId}", id);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/payments/count
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetTotalPaymentsCount()
        {
            try
            {
                _logger.LogInformation("Fetching total payments count.");
                var count = await _paymentService.GetTotalPaymentsCountAsync();
                return Ok(count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching total payments count.");
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/payments/totalAmount
        [HttpGet("totalAmount")]
        public async Task<ActionResult<decimal>> GetTotalPaymentsAmount()
        {
            try
            {
                _logger.LogInformation("Fetching total payments amount.");
                var total = await _paymentService.GetTotalPaymentsAmountAsync();
                return Ok(total);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching total payments amount.");
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/payments/totalByMethod/Cash
        [HttpGet("totalByMethod/{method}")]
        public async Task<ActionResult<decimal>> GetTotalPaymentsByMethod(string method)
        {
            try
            {
                _logger.LogInformation("Fetching total payments by method: {PaymentMethod}", method);
                var total = await _paymentService.GetTotalPaymentsByMethodAsync(method);
                return Ok(total);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching total payments by method: {PaymentMethod}", method);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/payments/summary
        [HttpGet("summary")]
        public async Task<ActionResult<object>> GetPaymentSummary(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                _logger.LogInformation("Fetching payment summary for date range: {StartDate} to {EndDate}", startDate, endDate);
                var summary = await _paymentService.GetPaymentSummaryAsync(startDate, endDate);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payment summary for date range: {StartDate} to {EndDate}", startDate, endDate);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // POST: api/payments/validate
        [HttpPost("validate")]
        public async Task<ActionResult<object>> ValidatePayment(PaymentCreateRequest request)
        {
            try
            {
                _logger.LogInformation("Validating payment request for supplier {SupplierId}", request.SupplierId);
                var validation = await _paymentService.ValidatePaymentAsync(request);
                return Ok(validation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating payment request for supplier {SupplierId}", request.SupplierId);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/payments/5/history
        [HttpGet("{id}/history")]
        public async Task<ActionResult<IEnumerable<object>>> GetPaymentHistory(int id)
        {
            try
            {
                _logger.LogInformation("Fetching payment history for payment ID: {PaymentId}", id);
                var history = await _paymentService.GetPaymentHistoryAsync(id);
                return Ok(history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payment history for payment ID: {PaymentId}", id);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/payments/5/receipt
        [HttpGet("{id}/receipt")]
        public async Task<ActionResult> GeneratePaymentReceipt(int id)
        {
            try
            {
                _logger.LogInformation("Generating payment receipt for payment ID: {PaymentId}", id);
                var receipt = await _paymentService.GeneratePaymentReceiptAsync(id);
                if (receipt == null)
                {
                    _logger.LogWarning("Payment with ID: {PaymentId} not found for receipt generation.", id);
                    return NotFound(new { message = "Payment not found" });
                }
                return File(receipt, "application/pdf", $"payment-receipt-{id}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating payment receipt for payment ID: {PaymentId}", id);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // GET: api/payments/export
        [HttpGet("export")]
        public async Task<ActionResult> ExportPayments(
            [FromQuery] string format = "csv",
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                _logger.LogInformation("Exporting payments in format: {Format} for date range: {StartDate} to {EndDate}", format, startDate, endDate);
                var exportData = await _paymentService.ExportPaymentsAsync(format, startDate, endDate);
                if (exportData == null)
                {
                    _logger.LogWarning("Invalid export format requested: {Format}", format);
                    return BadRequest(new { message = "Invalid export format" });
                }
                var contentType = format.ToLower() == "excel" ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" : "text/csv";
                var fileName = $"payments-export.{(format.ToLower() == "excel" ? "xlsx" : "csv")}";
                return File(exportData, contentType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting payments in format: {Format}", format);
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        /// <summary>
        /// GET: api/payments/supplier-totals
        /// Retrieves the total amount paid for each supplier. (This is a summary, not the managed record)
        /// </summary>
        [HttpGet("supplier-totals")]
        public async Task<ActionResult<IEnumerable<SupplierTotalPaymentDTO>>> GetSupplierTotalPayments()
        {
            try
            {
                _logger.LogInformation("Fetching total payments by supplier (summary).");
                var supplierTotals = await _paymentService.GetTotalPaymentsBySupplierAsync();
                return Ok(supplierTotals);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching total payments by supplier (summary).");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/payments/history (for all history, not just for a specific payment ID)
        [HttpGet("history")]
        public async Task<ActionResult<IEnumerable<PaymentHistory>>> GetAllPaymentHistory()
        {
            try
            {
                _logger.LogInformation("Getting all payment history records.");
                var history = await _paymentService.GetPaymentHistoryAsync();
                return Ok(history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all payment history records.");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        private PaymentDTO MapToPaymentDTO(Payment payment)
        {
            return new PaymentDTO
            {
                PaymentId = payment.PaymentId,
                SupplierId = payment.SupplierId,
                LeafWeight = payment.LeafWeight,
                Rate = payment.Rate,
                GrossAmount = payment.GrossAmount,
                AdvanceDeduction = payment.AdvanceDeduction,
                DebtDeduction = payment.DebtDeduction,
                IncentiveAddition = payment.IncentiveAddition,
                NetAmount = payment.NetAmount,
                PaymentMethod = payment.PaymentMethod,
                PaymentDate = payment.PaymentDate,
                CreatedBy = payment.CreatedBy ?? "System",
                CreatedDate = payment.CreatedDate,
                Supplier = payment.Supplier != null ? new SupplierDTO
                {
                    SupplierId = payment.Supplier.SupplierId,
                    Name = payment.Supplier.Name ?? "",
                    Contact = payment.Supplier.Contact ?? "",
                    Area = payment.Supplier.Area ?? "",
                    JoinDate = payment.Supplier.JoinDate,
                    IsActive = payment.Supplier.IsActive
                } : null,
                Receipts = new List<PaymentReceiptDTO>()
            };
        }

        private Payment MapToPaymentEntity(PaymentCreateRequest request)
        {
            return new Payment
            {
                PaymentId = request.PaymentId,
                SupplierId = request.SupplierId,
                LeafWeight = request.LeafWeight,
                Rate = request.Rate,
                GrossAmount = request.GrossAmount,
                AdvanceDeduction = request.AdvanceDeduction,
                DebtDeduction = request.DebtDeduction,
                IncentiveAddition = request.IncentiveAddition,
                NetAmount = request.NetAmount,
                PaymentMethod = request.PaymentMethod,
                PaymentDate = request.PaymentDate,
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate
            };
        }
    }
}
