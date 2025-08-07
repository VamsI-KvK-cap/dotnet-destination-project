using Microsoft.AspNetCore.Mvc;
using System;

namespace Backend.Controllers
{
    [Route("api/drop-adjustments")]
    [ApiController]
    public class DropAdjustmentsController : ControllerBase
    {
        private readonly IDropAdjustmentsService _dropAdjustmentsService;

        public DropAdjustmentsController(IDropAdjustmentsService dropAdjustmentsService)
        {
            _dropAdjustmentsService = dropAdjustmentsService;
        }

        [HttpGet]
        public IActionResult GetDropAdjustments()
        {
            try
            {
                var dropAdjustments = _dropAdjustmentsService.GetDropAdjustments();
                if (dropAdjustments == null)
                {
                    return NotFound();
                }
                return Ok(dropAdjustments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}