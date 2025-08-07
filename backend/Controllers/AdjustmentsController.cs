using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdjustmentsController : ControllerBase
    {
        private readonly IAdjustmentService _adjustmentService;

        public AdjustmentsController(IAdjustmentService adjustmentService)
        {
            _adjustmentService = adjustmentService;
        }

        [HttpGet("sortie")]
        public async Task<IActionResult> GetSortieAdjustments()
        {
            try
            {
                var adjustments = await _adjustmentService.GetSortieAdjustments();
                return Ok(adjustments);
            }
            catch (DatabaseConnectionException dbEx)
            {
                return StatusCode(500, new { message = "Database connection error occurred.", details = dbEx.Message });
            }
            catch (QueryExecutionException queryEx)
            {
                return StatusCode(500, new { message = "Error executing database query.", details = queryEx.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred.", details = ex.Message });
            }
        }
    }
}