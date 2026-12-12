using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;

namespace BookingSystem.Api.Tests;

// Boots the real Program.cs host end to end: DI wiring, both JWT schemes, the
// GlobalExceptionHandler and the middleware pipeline. No controllers exist yet, so
// there's nothing business-specific to assert on — just that the host comes up and
// responds instead of blowing up at startup.
public class HostPipelineTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HostPipelineTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
    }

    [Fact]
    public async Task UnknownRoute_ReturnsNotFound_InsteadOfCrashingTheHost()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/this-route-does-not-exist");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task OpenApiEndpoint_IsAvailable_InDevelopment()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
