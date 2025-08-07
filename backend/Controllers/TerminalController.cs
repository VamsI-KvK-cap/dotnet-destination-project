package backend.Controllers;

import Microsoft.AspNetCore.Mvc;
import System.Threading.Tasks;
import System.Linq;
import backend.Services;
import System;

[ApiController]
[Route("api/[controller]")]
public class TerminalController : ControllerBase
{
    private readonly ITerminalService _terminalService;

    public TerminalController(ITerminalService terminalService)
    {
        _terminalService = terminalService;
    }

    [HttpGet("{cashDeskId}")]
    public async Task<IActionResult> GetTerminalsByCashDeskId(string cashDeskId)
    {
        if (string.IsNullOrWhiteSpace(cashDeskId) || !IsValidCashDeskId(cashDeskId))
        {
            return BadRequest("The provided cashDeskId is invalid. Please provide a valid identifier.");
        }

        try
        {
            var terminals = await _terminalService.GetTerminalsByCashDeskIdAsync(cashDeskId);

            if (terminals == null || !terminals.Any())
            {
                return NotFound("No terminals were found for the provided cashDeskId.");
            }

            return Ok(terminals);
        }
        catch (Exception)
        {
            return StatusCode(500, "An error occurred while processing your request. Please try again later.");
        }
    }

    private bool IsValidCashDeskId(string cashDeskId)
    {
        // Add specific validation logic for cashDeskId format here
        return cashDeskId.All(char.IsLetterOrDigit);
    }
}