package backend.Data;

import Microsoft.EntityFrameworkCore;
import Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CashAdjustmentDbContext extends DbContext {
    public DbSet<AdjustmentType> AdjustmentTypes { get; set; }
    public DbSet<CashDesk> CashDesks { get; set; }
    public DbSet<Terminal> Terminals { get; set; }
    public DbSet<Slot> Slots { get; set; }

    public CashAdjustmentDbContext(DbContextOptions<CashAdjustmentDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.Entity<AdjustmentType>(ConfigureAdjustmentType);
        modelBuilder.Entity<CashDesk>(ConfigureCashDesk);
        modelBuilder.Entity<Terminal>(ConfigureTerminal);
        modelBuilder.Entity<Slot>(ConfigureSlot);

        modelBuilder.Entity<SlotHistory>().HasNoKey().ToTable("SlotHistory");
        modelBuilder.Entity<FutureSlot>().HasNoKey().ToTable("FutureSlot");
    }

    private void ConfigureAdjustmentType(EntityTypeBuilder<AdjustmentType> builder) {
        builder.ToTable("AdjustmentTypes");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Name).IsRequired().HasMaxLength(100);
    }

    private void ConfigureCashDesk(EntityTypeBuilder<CashDesk> builder) {
        builder.ToTable("CashDesks");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Location).IsRequired().HasMaxLength(200);
    }

    private void ConfigureTerminal(EntityTypeBuilder<Terminal> builder) {
        builder.ToTable("Terminals");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Model).IsRequired().HasMaxLength(100);
    }

    private void ConfigureSlot(EntityTypeBuilder<Slot> builder) {
        builder.ToTable("Slots");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.SerialNumber).IsRequired().HasMaxLength(50);
    }

    public DbSet<SlotHistory> GetSlotHistory() {
        return Set<SlotHistory>();
    }

    public DbSet<FutureSlot> GetFutureSlots() {
        return Set<FutureSlot>();
    }
}

public class AdjustmentType {
    public int Id { get; set; }
    public string Name { get; set; }
}

public class CashDesk {
    public int Id { get; set; }
    public string Location { get; set; }
}

public class Terminal {
    public int Id { get; set; }
    public string Model { get; set; }
}

public class Slot {
    public int Id { get; set; }
    public string SerialNumber { get; set; }
}

public class SlotHistory {
    public int SlotId { get; set; }
    public DateTime HistoryDate { get; set; }
}

public class FutureSlot {
    public int SlotId { get; set; }
    public DateTime FutureDate { get; set; }
}