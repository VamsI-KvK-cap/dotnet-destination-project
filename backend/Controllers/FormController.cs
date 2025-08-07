using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/form")]
    public class FormController : ControllerBase
    {
        private readonly ILogger<FormController> _logger;
        private readonly IResourceCleanupService _resourceCleanupService;

        public FormController(ILogger<FormController> logger, IResourceCleanupService resourceCleanupService)
        {
            _logger = logger;
            _resourceCleanupService = resourceCleanupService;
        }

        [HttpDelete("destroy")]
        public IActionResult DestroyForm([FromQuery] Guid? formId)
        {
            if (formId == null || formId == Guid.Empty)
            {
                _logger.LogWarning("Invalid formId provided for form destruction.");
                return BadRequest(new { Message = "Invalid formId. Please provide a valid formId." });
            }

            _logger.LogInformation("Initiating form destruction process for FormId: {FormId}", formId);

            try
            {
                if (!_resourceCleanupService.DoesFormExist(formId.Value))
                {
                    _logger.LogWarning("Form with FormId: {FormId} does not exist.", formId);
                    return NotFound(new { Message = "Form not found. Destruction process aborted." });
                }

                _resourceCleanupService.CleanupResources(formId.Value);
                _logger.LogInformation("Successfully completed resource cleanup for FormId: {FormId}", formId);
                return Ok(new { Message = "Form destruction completed successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while destroying the form with FormId: {FormId}", formId);
                return StatusCode(500, new { Message = "An error occurred during form destruction." });
            }
        }
    }

    public interface IResourceCleanupService
    {
        void CleanupResources(Guid formId);
        bool DoesFormExist(Guid formId);
    }
}