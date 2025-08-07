using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/validate-user-input")]
    public class UserInputValidationController : ControllerBase
    {
        private readonly UserInputValidationService _validationService;

        public UserInputValidationController(UserInputValidationService validationService)
        {
            _validationService = validationService;
        }

        public class UserInputRequest
        {
            [Required]
            public int CashDeskId { get; set; }

            [Required]
            public int SlotMachineId { get; set; }
        }

        public class UserInputResponse
        {
            public bool IsValid { get; set; }
            public string Message { get; set; }
        }

        [HttpPost]
        public IActionResult ValidateUserInput([FromBody] UserInputRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new UserInputResponse
                {
                    IsValid = false,
                    Message = "Invalid input data. Ensure both CashDeskId and SlotMachineId are provided and valid integers."
                });
            }

            try
            {
                var isValid = _validationService.Validate(request.CashDeskId, request.SlotMachineId);
                return Ok(new UserInputResponse
                {
                    IsValid = isValid,
                    Message = isValid ? "Validation successful." : "Validation failed. Please check the provided CashDeskId and SlotMachineId."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new UserInputResponse
                {
                    IsValid = false,
                    Message = $"An error occurred while processing the request: {ex.Message}"
                });
            }
        }
    }

    public class UserInputValidationService
    {
        public bool Validate(int cashDeskId, int slotMachineId)
        {
            // Example validation logic
            if (cashDeskId <= 0 || slotMachineId <= 0)
            {
                return false;
            }

            // Additional business rules can be added here
            return true;
        }
    }
}