using BookingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Persistence;

// Holds the domain entities (write model). Replicated into the read database
// via native PostgreSQL logical replication (see docker/write-init/) —
// no application code is involved in that sync.
public class WriteDbContext : DbContext
{
    public DbSet<StaffUser> StaffUsers { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Availability> Availabilities { get; set; }
    public DbSet<AvailabilityException> AvailabilityExceptions { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<StaffRefreshToken> StaffRefreshTokens { get; set; }
    public DbSet<CustomerRefreshToken> CustomerRefreshTokens { get; set; }

    public WriteDbContext(DbContextOptions<WriteDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<StaffUser>(entity =>
        {
            entity.ToTable("StaffUsers");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Role).IsRequired().HasConversion<string>().HasMaxLength(30);

            // There is only ever one StaffUser account in the whole platform, but the
            // unique index is what actually enforces that, not application code alone.
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Surname).IsRequired().HasMaxLength(100);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(30);
            entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(500);
            entity.Property(e => e.DeletedAt);

            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.ToTable("Services");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.DurationInMinutes).IsRequired();
            entity.Property(e => e.Price).IsRequired().HasPrecision(10, 2);
            entity.Property(e => e.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<Availability>(entity =>
        {
            entity.ToTable("Availabilities");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Weekday).IsRequired().HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.EndTime).IsRequired();
        });

        modelBuilder.Entity<AvailabilityException>(entity =>
        {
            entity.ToTable("AvailabilityExceptions");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Date).IsRequired();
            entity.Property(e => e.Reason).HasMaxLength(500);
        });

        modelBuilder.Entity<Appointment>(entity =>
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

            // Optimistic read (free-slot calculation) + this constraint as the real guard
            // against two bookings at the same instant: the slot computation can race, but
            // the DB rejects the second concurrent INSERT regardless.
            entity.HasIndex(e => new { e.Date, e.StartTime }).IsUnique();

            entity.HasOne<StaffUser>()
                .WithMany()
                .HasForeignKey(e => e.StaffUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Service>()
                .WithMany()
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Never replicated (see docker/write-init/01-create-publication.sql):
        // no DbSet for either on ReadDbContext at all, not just an excluded
        // column — a session token has no reason to exist
        // on a database meant to be query-only.
        modelBuilder.Entity<StaffRefreshToken>(entity =>
        {
            entity.ToTable("StaffRefreshTokens");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.StaffUserId).IsRequired();
            entity.Property(e => e.TokenHash).IsRequired().HasMaxLength(64);
            entity.Property(e => e.ExpiresAt).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.RevokedAt);

            entity.HasIndex(e => e.TokenHash).IsUnique();

            entity.HasOne<StaffUser>()
                .WithMany()
                .HasForeignKey(e => e.StaffUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CustomerRefreshToken>(entity =>
        {
            entity.ToTable("CustomerRefreshTokens");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.CustomerId).IsRequired();
            entity.Property(e => e.TokenHash).IsRequired().HasMaxLength(64);
            entity.Property(e => e.ExpiresAt).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.RevokedAt);

            entity.HasIndex(e => e.TokenHash).IsUnique();

            entity.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
