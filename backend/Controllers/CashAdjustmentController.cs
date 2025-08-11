package backend.Controllers;

using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using backend.Models;
using backend.Services;
using Microsoft.Extensions.Logging;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/cash-adjustment")]
    public class CashAdjustmentController : ControllerBase
    {
        private readonly ICashAdjustmentService _cashAdjustmentService;
        private readonly ILoggingService _loggingService;

        public CashAdjustmentController(ICashAdjustmentService cashAdjustmentService, ILoggingService loggingService)
        {
            _cashAdjustmentService = cashAdjustmentService;
            _loggingService = loggingService;
        }

        [HttpGet("types")]
        public async Task<IActionResult> GetAdjustmentTypes()
        {
            try
            {
                var types = await _cashAdjustmentService.GetAdjustmentTypesAsync();
                _loggingService.LogInfo("Retrieved adjustment types successfully.");
                return Ok(types);
            }
            catch (Exception ex)
            {
                _loggingService.LogCritical("Error retrieving adjustment types", ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("cash-desks")]
        public async Task<IActionResult> GetCashDesks()
        {
            try
            {
                var cashDesks = await _cashAdjustmentService.GetCashDesksAsync();
                _loggingService.LogInfo("Retrieved cash desks successfully.");
                return Ok(cashDesks);
            }
            catch (Exception ex)
            {
                _loggingService.LogCritical("Error retrieving cash desks", ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("terminals")]
        public async Task<IActionResult> GetTerminals()
        {
            try
            {
                var terminals = await _cashAdjustmentService.GetTerminalsAsync();
                _loggingService.LogInfo("Retrieved terminals successfully.");
                return Ok(terminals);
            }
            catch (Exception ex)
            {
                _loggingService.LogCritical("Error retrieving terminals", ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("slots")]
        public async Task<IActionResult> GetSlots()
        {
            try
            {
                var slots = await _cashAdjustmentService.GetSlotsAsync();
                _loggingService.LogInfo("Retrieved slots successfully.");
                return Ok(slots);
            }
            catch (Exception ex)
            {
                _loggingService.LogCritical("Error retrieving slots", ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("activate-dialog")]
        public async Task<IActionResult> ActivateDialog([FromBody] CashAdjustmentRequest request)
        {
            if (!ModelState.IsValid)
            {
                _loggingService.LogWarning("Invalid request for activating dialog.");
                return BadRequest("Invalid request data.");
            }

            try
            {
                var result = await _cashAdjustmentService.ActivateDialogAsync(request);
                _loggingService.LogInfo("Activated dialog successfully.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _loggingService.LogCritical("Error activating dialog", ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("close-dialog")]
        public async Task<IActionResult> CloseDialog([FromBody] CashAdjustmentRequest request)
        {
            if (!ModelState.IsValid)
            {
                _loggingService.LogWarning("Invalid request for closing dialog.");
                return BadRequest("Invalid request data.");
            }

            try
            {
                var result = await _cashAdjustmentService.CloseDialogAsync(request);
                _loggingService.LogInfo("Closed dialog successfully.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _loggingService.LogCritical("Error closing dialog", ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> ConfirmAdjustment([FromBody] CashAdjustmentRequest request)
        {
            if (!ModelState.IsValid)
            {
                _loggingService.LogWarning("Invalid request for confirming adjustment.");
                return BadRequest("Invalid request data.");
            }

            try
            {
                var result = await _cashAdjustmentService.ConfirmAdjustmentAsync(request);
                _loggingService.LogInfo("Confirmed adjustment successfully.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _loggingService.LogCritical("Error confirming adjustment", ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("destroy")]
        public async Task<IActionResult> DestroyDialog([FromBody] CashAdjustmentRequest request)
        {
            if (!ModelState.IsValid)
            {
                _loggingService.LogWarning("Invalid request for destroying dialog.");
                return BadRequest("Invalid request data.");
            }

            try
            {
                var result = await _cashAdjustmentService.DestroyDialogAsync(request);
                _loggingService.LogInfo("Destroyed dialog successfully.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _loggingService.LogCritical("Error destroying dialog", ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("on-show")]
        public IActionResult OnShow()
        {
            try
            {
                _cashAdjustmentService.InitializeDialog();
                _loggingService.LogInfo("Dialog initialized on show.");
                return Ok("Dialog initialized.");
            }
            catch (Exception ex)
            {
                _loggingService.LogCritical("Error during OnShow event", ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("on-close-query")]
        public IActionResult OnCloseQuery()
        {
            try
            {
                var isValid = _cashAdjustmentService.ValidateBeforeClose();
                if (!isValid)
                {
                    _loggingService.LogWarning("Validation failed during OnCloseQuery.");
                    return BadRequest("Validation failed.");
                }

                _loggingService.LogInfo("Dialog validated successfully on close query.");
                return Ok("Validation successful.");
            }
            catch (Exception ex)
            {
                _loggingService.LogCritical("Error during OnCloseQuery event", ex);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("on-destroy")]
        public IActionResult OnDestroy()
        {
            try
            {
                _cashAdjustmentService.CleanupResources();
                _loggingService.LogInfo("Resources cleaned up on destroy.");
                return Ok("Resources cleaned up.");
            }
            catch (Exception ex)
            {
                _loggingService.LogCritical("Error during OnDestroy event", ex);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}