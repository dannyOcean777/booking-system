using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using BookingSystem.Api.Auth;
using BookingSystem.Api.Middleware;
using BookingSystem.Api.RateLimiting;
using BookingSystem.Application;
using BookingSystem.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using NpgsqlTypes;
using Serilog;
using Serilog.Sinks.PostgreSQL.ColumnWriters;

// Bootstrap logger: only used to catch failures that happen before the host
// (and therefore the real, fully configured logger) is up.
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

try
{
    Log.Information("Starting BookingSystem.Api...");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, loggerConfiguration) =>
    {
        var columnWriters = new Dictionary<string, ColumnWriterBase>
        {
            { "message", new RenderedMessageColumnWriter(NpgsqlDbType.Text) },
            { "message_template", new MessageTemplateColumnWriter(NpgsqlDbType.Text) },
            { "level", new LevelColumnWriter(true, NpgsqlDbType.Varchar) },
            { "raise_date", new TimestampColumnWriter(NpgsqlDbType.Timestamp) },
            { "exception", new ExceptionColumnWriter(NpgsqlDbType.Text) },
            { "properties", new LogEventSerializedColumnWriter(NpgsqlDbType.Jsonb) }
        };

        loggerConfiguration
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File(
                path: "logs/log-.txt",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30)
            .WriteTo.PostgreSQL(
                connectionString: context.Configuration.GetConnectionString("WriteDb")
                    ?? throw new InvalidOperationException("Connection string 'WriteDb' is missing."),
                tableName: "Logs",
                columnOptions: columnWriters,
                schemaName: "logging",
                needAutoCreateTable: true,
                needAutoCreateSchema: true);
    });

    // Add services to the container.

    // String enums over the wire (Weekday, AppointmentStatus, StaffRole), not
    // integers: same readability trade-off already made for the EF column
    // mapping (HasConversion<string>()), now extended to JSON since this is
    // the first time these enums are actually exposed over HTTP.
    builder.Services.AddControllers()
        .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services.AddOpenApi();
    builder.Services.AddHttpContextAccessor();

    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddApplication();

    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    // Two JWT schemes: staff log in against the backoffice, customers against the
    // public API. Different signing keys so a token issued for one can never be
    // replayed against the other.
    builder.Services.AddAuthentication()
        .AddJwtBearer(JwtSchemes.Backoffice, options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Backoffice:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Backoffice:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Backoffice:Key"]!))
            };
        })
        .AddJwtBearer(JwtSchemes.Public, options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Public:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Public:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Public:Key"]!))
            };
        });

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy(JwtSchemes.Backoffice, policy =>
            policy.AddAuthenticationSchemes(JwtSchemes.Backoffice).RequireAuthenticatedUser());

        options.AddPolicy(JwtSchemes.Public, policy =>
            policy.AddAuthenticationSchemes(JwtSchemes.Public).RequireAuthenticatedUser());
    });

    // Only the login endpoints are rate-limited: fixed window, partitioned
    // by caller IP, so one IP hammering /login can't brute-force a password
    // — refresh/logout require a valid cookie already,
    // which is a much stronger gate than this. The request path is part of
    // the partition key, not just the IP: backoffice and public login are
    // two separate auth surfaces (separate JWT schemes, separate signing
    // keys), so a burst against one must not eat into the other's quota for
    // every other caller behind the same IP (e.g. a shared office network).
    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

        options.AddPolicy(RateLimiterPolicies.Login, httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: $"{httpContext.Connection.RemoteIpAddress}:{httpContext.Request.Path}",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    Window = TimeSpan.FromMinutes(1),
                    PermitLimit = 5,
                    QueueLimit = 0
                }));
    });

    var app = builder.Build();

    app.UseSerilogRequestLogging();

    app.UseExceptionHandler();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseAuthorization();
    app.UseRateLimiter();

    app.MapControllers();

    // Used by the docker-compose healthcheck (checks Write/Read DB reachability).
    app.MapHealthChecks("/health").AllowAnonymous();

    app.Run();
}
catch (Microsoft.Extensions.Hosting.HostAbortedException)
{
    // Thrown internally by WebApplicationFactory<Program> right after Build(), to
    // intercept the host without actually calling Run() — must propagate unchanged,
    // or WebApplicationFactory never sees a built host.
    throw;
}
catch (Exception ex)
{
    Log.Fatal(ex, "BookingSystem.Api terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Exposes the otherwise-internal top-level-statements Program class to
// WebApplicationFactory<Program> in BookingSystem.Api.Tests.
public partial class Program { }
