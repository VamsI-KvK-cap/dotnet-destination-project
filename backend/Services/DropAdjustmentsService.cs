package backend.Services;

using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    public class DropAdjustmentsService
    {
        private readonly AdjustmentsDbContext _dbContext;

        public DropAdjustmentsService(AdjustmentsDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<DropAdjustment> GetDropAdjustments()
        {
            var query = "SELECT Id, Motif FROM Adjustments WHERE sens = 0 AND actif = 1;";
            return _dbContext.DropAdjustments
                             .FromSqlRaw(query)
                             .Select(da => new DropAdjustment
                             {
                                 Id = da.Id,
                                 Motif = da.Motif
                             })
                             .ToList();
        }
    }

    public class DropAdjustment
    {
        public int Id { get; set; }
        public string Motif { get; set; }
    }

    public class AdjustmentsDbContext : DbContext
    {
        public DbSet<DropAdjustment> DropAdjustments { get; set; }

        public AdjustmentsDbContext(DbContextOptions<AdjustmentsDbContext> options) : base(options) { }
    }
}