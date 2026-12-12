using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BookingSystem.Infrastructure.Persistence;

public class ReadDbContextDesignTimeFactory : IDesignTimeDbContextFactory<ReadDbContext>
{
    public ReadDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ReadDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Port=55434;Database=booking_read;Username=postgres;Password=postgres");

        return new ReadDbContext(optionsBuilder.Options);
    }
}
