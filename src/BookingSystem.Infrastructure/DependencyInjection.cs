using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Application.CustomerRefreshTokens.Repositories;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Application.StaffRefreshTokens.Repositories;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Infrastructure.HealthChecks;
using BookingSystem.Infrastructure.Persistence;
using BookingSystem.Infrastructure.Repositories;
using BookingSystem.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace BookingSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<WriteDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("WriteDb")));

        services.AddDbContext<ReadDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("ReadDb")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IRefreshTokenGenerator, RefreshTokenGenerator>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        services.AddScoped<IStaffUserWriteRepository, StaffUserWriteRepository>();
        services.AddScoped<IStaffUserReadRepository, StaffUserReadRepository>();

        services.AddScoped<IStaffRefreshTokenWriteRepository, StaffRefreshTokenWriteRepository>();
        services.AddScoped<ICustomerRefreshTokenWriteRepository, CustomerRefreshTokenWriteRepository>();

        services.AddScoped<ICustomerWriteRepository, CustomerWriteRepository>();
        services.AddScoped<ICustomerReadRepository, CustomerReadRepository>();

        services.AddScoped<IServiceWriteRepository, ServiceWriteRepository>();
        services.AddScoped<IServiceReadRepository, ServiceReadRepository>();

        services.AddScoped<IAvailabilityWriteRepository, AvailabilityWriteRepository>();
        services.AddScoped<IAvailabilityReadRepository, AvailabilityReadRepository>();

        services.AddScoped<IAvailabilityExceptionWriteRepository, AvailabilityExceptionWriteRepository>();
        services.AddScoped<IAvailabilityExceptionReadRepository, AvailabilityExceptionReadRepository>();

        services.AddScoped<IAppointmentWriteRepository, AppointmentWriteRepository>();
        services.AddScoped<IAppointmentReadRepository, AppointmentReadRepository>();

        services.AddHealthChecks()
            .AddCheck<WriteDatabaseHealthCheck>("write-database", failureStatus: HealthStatus.Unhealthy)
            .AddCheck<ReadDatabaseHealthCheck>("read-database", failureStatus: HealthStatus.Unhealthy);

        return services;
    }
}
