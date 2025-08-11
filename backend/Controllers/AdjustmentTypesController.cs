using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [Route("api/adjustment-types")]
    [ApiController]
    public class AdjustmentTypesController : ControllerBase
    {
        private readonly IAdjustmentTypeService _adjustmentTypeService;

        public AdjustmentTypesController(IAdjustmentTypeService adjustmentTypeService)
        {
            _adjustmentTypeService = adjustmentTypeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAdjustmentTypes()
        {
            var adjustmentTypes = await _adjustmentTypeService.GetAdjustmentTypesAsync();
            return Ok(adjustmentTypes);
        }
    }
}