using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Application.Availabilities.ReadModels;
using BookingSystem.Application.AvailabilityExceptions.ReadModels;
using BookingSystem.Application.Customers.ReadModels;
using BookingSystem.Application.Services.ReadModels;
using BookingSystem.Application.StaffUsers.ReadModels;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Persistence;

// Holds the read models, kept in sync with WriteDbContext's tables by PostgreSQL
// logical replication. Query-only: never call SaveChanges on this context from
// application code.
public class ReadDbContext : DbContext
{
    public DbSet<StaffUserReadModel> StaffUsers { get; set; }
    public DbSet<CustomerReadModel> Customers { get; set; }
    public DbSet<ServiceReadModel> Services { get; set; }
    public DbSet<AvailabilityReadModel> Availabilities { get; set; }
    public DbSet<AvailabilityExceptionReadModel> AvailabilityExceptions { get; set; }
    public DbSet<AppointmentReadModel> Appointments { get; set; }

    public ReadDbContext(DbContextOptions<ReadDbContext> options)
        : base(options)
    {
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
    }

    // No foreign keys here, unlike WriteDbContext: this schema is populated by
    // PostgreSQL logical replication, not EF SaveChanges. Replication applies
    // rows per transaction, but there is no guarantee a parent table's row lands
    // before a child table's — an FK on this side could transiently reject a
    // valid row. Unique indexes are safe to mirror: no cross-table ordering is
    // involved, and the same constraint already holds upstream on WriteDbContext.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<StaffUserReadModel>(entity =>
        {
            entity.ToTable("StaffUsers");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Role).IsRequired().HasConversion<string>().HasMaxLength(30);

            // No PasswordHash here, unlike WriteDbContext's "StaffUsers": the replication
            // publication (docker/write-init/01-create-publication.sql) uses an explicit
            // column list for this table that excludes it, so the hash never leaves the
            // write database — this table genuinely has one fewer column, not a mapping
            // choice on an identical schema.
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<CustomerReadModel>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Surname).IsRequired().HasMaxLength(100);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(30);
            entity.Property(e => e.DeletedAt);

            // No PasswordHash here either, same reasoning as StaffUserReadModel above.
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<ServiceReadModel>(entity =>
        {
            entity.ToTable("Services");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.DurationInMinutes).IsRequired();
            entity.Property(e => e.Price).IsRequired().HasPrecision(10, 2);
            entity.Property(e => e.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<AvailabilityReadModel>(entity =>
        {
            entity.ToTable("Availabilities");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Weekday).IsRequired().HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.EndTime).IsRequired();
        });

        modelBuilder.Entity<AvailabilityExceptionReadModel>(entity =>
        {
            entity.ToTable("AvailabilityExceptions");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Date).IsRequired();
            entity.Property(e => e.Reason).HasMaxLength(500);
        });

        modelBuilder.Entity<AppointmentReadModel>(entity =>
        {
            entity.ToTable("Appointments");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.StaffUserId).IsRequired();
            entity.Property(e => e.CustomerId).IsRequired();
            entity.Property(e => e.ServiceId).IsRequired();
            entity.Property(e => e.Date).IsRequired();
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.EndTime).IsRequired();
            entity.Property(e => e.Status).IsRequired().HasConversion<string>().HasMaxLength(20);

            entity.HasIndex(e => new { e.Date, e.StartTime }).IsUnique();
        });
    }
}
