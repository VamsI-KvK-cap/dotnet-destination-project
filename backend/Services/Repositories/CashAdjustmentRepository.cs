package backend.Services.Repositories;

import System;
import System.Threading.Tasks;
import Microsoft.EntityFrameworkCore;

public class CashAdjustmentRepository {
    private readonly DbContext _dbContext;

    public CashAdjustmentRepository(DbContext dbContext) {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task ExecuteAdjustment(string adjustmentQuery) {
        if (string.IsNullOrWhiteSpace(adjustmentQuery)) {
            throw new ArgumentException("Adjustment query cannot be null or empty.", nameof(adjustmentQuery));
        }

        try {
            await _dbContext.Database.ExecuteSqlRawAsync(adjustmentQuery);
        } catch (Exception ex) {
            throw new InvalidOperationException("An error occurred while executing the adjustment query.", ex);
        }
    }
}