using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BookingSystem.Infrastructure.Persistence;

// Lets `dotnet ef migrations add --context WriteDbContext` run without the full
// DI container. Connection string here only matters for generating migrations,
// not for the running app (that one comes from appsettings at runtime).
public class WriteDbContextDesignTimeFactory : IDesignTimeDbContextFactory<WriteDbContext>
{
    public WriteDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<WriteDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Port=55432;Database=booking_write;Username=postgres;Password=postgres");

        return new WriteDbContext(optionsBuilder.Options);
    }
}
