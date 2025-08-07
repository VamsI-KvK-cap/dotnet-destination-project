package Backend.Services;

using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class ResourceCleanupService
    {
        private readonly ILogger<ResourceCleanupService> _logger;
        private readonly ResourceCleanupDbContext _dbContext;

        public ResourceCleanupService(ILogger<ResourceCleanupService> logger, ResourceCleanupDbContext dbContext = null)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        public void CleanupResources(string formId)
        {
            List<int> DropIDs = new List<int>();
            List<string> DropMotifs = new List<string>();
            List<int> SortieIDs = new List<int>();
            List<string> SortieMotifs = new List<string>();

            try
            {
                _logger.LogInformation("Cleanup process initiated for formId: {FormId} at {Timestamp}", formId, DateTime.UtcNow);

                DropIDs.Clear();
                DropMotifs.Clear();
                SortieIDs.Clear();
                SortieMotifs.Clear();

                _logger.LogInformation("Cleanup process completed for formId: {FormId} at {Timestamp}", formId, DateTime.UtcNow);

                if (_dbContext != null)
                {
                    LogCleanupToDatabase(formId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during the cleanup process for formId: {FormId}", formId);
                throw;
            }
        }

        public void PerformCleanup()
        {
            try
            {
                _logger.LogInformation("Performing general cleanup process at {Timestamp}", DateTime.UtcNow);

                CleanupResources(null);

                _logger.LogInformation("General cleanup process completed at {Timestamp}", DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during the general cleanup process");
                throw;
            }
        }

        private void LogCleanupToDatabase(string formId)
        {
            try
            {
                var logEntry = new ResourceCleanupLog
                {
                    FormId = formId,
                    Timestamp = DateTime.UtcNow,
                    Status = "Completed"
                };

                _dbContext.ResourceCleanupLogs.Add(logEntry);
                _dbContext.SaveChanges();

                _logger.LogInformation("Cleanup event logged to database for formId: {FormId} at {Timestamp}", formId, DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while logging cleanup event to database for formId: {FormId}", formId);
                throw;
            }
        }
    }

    public class ResourceCleanupLog
    {
        public int Id { get; set; }
        public string FormId { get; set; }
        public DateTime Timestamp { get; set; }
        public string Status { get; set; }
    }

    public class ResourceCleanupDbContext : DbContext
    {
        public DbSet<ResourceCleanupLog> ResourceCleanupLogs { get; set; }

        public ResourceCleanupDbContext(DbContextOptions<ResourceCleanupDbContext> options) : base(options) { }
    }
}