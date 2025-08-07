package backend.Services;

using System;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

public class UserInputValidationService : IUserInputValidationService
{
    private readonly string _connectionString;
    private readonly ILogger<UserInputValidationService> _logger;

    public UserInputValidationService(IConfiguration configuration, ILogger<UserInputValidationService> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
        _logger = logger;
    }

    public (bool isValid, string errorMessage) ValidateUserInput(int cashDeskId, int slotMachineId)
    {
        try
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                var query = "SELECT COUNT(*) FROM CashDesks WHERE Id = @CashDeskId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CashDeskId", cashDeskId);
                    var cashDeskExists = (int)command.ExecuteScalar() > 0;

                    if (!cashDeskExists)
                    {
                        _logger.LogWarning($"Validation failed for CashDeskId: {cashDeskId}");
                        return (false, "Invalid CashDeskId.");
                    }
                }

                query = "SELECT COUNT(*) FROM SlotMachines WHERE Id = @SlotMachineId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SlotMachineId", slotMachineId);
                    var slotMachineExists = (int)command.ExecuteScalar() > 0;

                    if (!slotMachineExists)
                    {
                        _logger.LogWarning($"Validation failed for SlotMachineId: {slotMachineId}");
                        return (false, "Invalid SlotMachineId.");
                    }
                }
            }

            return (true, null);
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Database connection error during validation.");
            return (false, "Database connection error.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during validation.");
            return (false, "Unexpected error occurred.");
        }
    }
}

public interface IUserInputValidationService
{
    (bool isValid, string errorMessage) ValidateUserInput(int cashDeskId, int slotMachineId);
}