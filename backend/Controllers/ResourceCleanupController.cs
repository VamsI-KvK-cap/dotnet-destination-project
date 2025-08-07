package backend.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using backend.Services;
using backend.Models;

[ApiController]
[Route("api/[controller]")]
public class ResourceCleanupController : ControllerBase
{
    private readonly ILogger<ResourceCleanupController> _logger;
    private readonly ResourceCleanupService _resourceCleanupService;

    public ResourceCleanupController(ILogger<ResourceCleanupController> logger, ResourceCleanupService resourceCleanupService)
    {
        _logger = logger;
        _resourceCleanupService = resourceCleanupService;
    }

    [HttpPost("resource-cleanup")]
    public async Task<IActionResult> TriggerResourceCleanup([FromBody] ResourceCleanupRequest request)
    {
        if (request == null || !ModelState.IsValid)
        {
            _logger.LogWarning("Invalid request payload received for resource cleanup at {Timestamp}", DateTime.UtcNow);
            return BadRequest(new { Message = "Invalid request payload." });
        }

        try
        {
            _logger.LogInformation("Resource cleanup process started at {Timestamp} with RequestId: {RequestId}", DateTime.UtcNow, request.RequestId);

            var cleanupResult = await _resourceCleanupService.PerformCleanupAsync(request);

            _logger.LogInformation("Resource cleanup process completed at {Timestamp}. RequestId: {RequestId}, Details: {Details}", DateTime.UtcNow, request.RequestId, cleanupResult);

            return Ok(new { Message = "Resource cleanup completed successfully.", Details = cleanupResult });
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning("Validation error during resource cleanup at {Timestamp}. RequestId: {RequestId}, Error: {Error}", DateTime.UtcNow, request.RequestId, ex.Message);
            return BadRequest(new { Message = "Validation error occurred during the resource cleanup process.", Error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during the resource cleanup process at {Timestamp}. RequestId: {RequestId}", DateTime.UtcNow, request.RequestId);
            return StatusCode(500, new { Message = "An error occurred during the resource cleanup process.", Error = ex.Message });
        }
    }
}