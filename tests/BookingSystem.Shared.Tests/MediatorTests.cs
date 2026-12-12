using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace BookingSystem.Shared.Tests;

public class MediatorTests
{
    private sealed record Ping(string Message) : IRequest<string>;

    private sealed class PingHandler : IRequestHandler<Ping, string>
    {
        public Task<string> Handle(Ping request, CancellationToken cancellationToken) =>
            Task.FromResult($"pong: {request.Message}");
    }

    private sealed record Touch(List<string> Calls) : IRequest;

    private sealed class TouchHandler : IRequestHandler<Touch>
    {
        public Task Handle(Touch request, CancellationToken cancellationToken)
        {
            request.Calls.Add("touched");
            return Task.CompletedTask;
        }
    }

    private sealed record Notified : INotification;

    private sealed class FirstNotifiedHandler(List<string> calls) : INotificationHandler<Notified>
    {
        public Task Handle(Notified notification, CancellationToken cancellationToken)
        {
            calls.Add("first");
            return Task.CompletedTask;
        }
    }

    private sealed class SecondNotifiedHandler(List<string> calls) : INotificationHandler<Notified>
    {
        public Task Handle(Notified notification, CancellationToken cancellationToken)
        {
            calls.Add("second");
            return Task.CompletedTask;
        }
    }

    private static IMediator BuildMediator(Action<IServiceCollection>? configure = null)
    {
        var services = new ServiceCollection();
        services.AddScoped<IMediator, BookingSystem.Shared.Mediator.Mediator>();
        configure?.Invoke(services);

        return services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    [Fact]
    public async Task Send_ResolvesRegisteredHandler_AndReturnsItsResponse()
    {
        var mediator = BuildMediator(services =>
            services.AddScoped<IRequestHandler<Ping, string>, PingHandler>());

        var response = await mediator.Send(new Ping("hello"));

        Assert.Equal("pong: hello", response);
    }

    [Fact]
    public async Task Send_WithNoRegisteredHandler_Throws()
    {
        var mediator = BuildMediator();

        await Assert.ThrowsAnyAsync<Exception>(() => mediator.Send(new Ping("hello")));
    }

    [Fact]
    public async Task Send_WithNonGenericRequest_InvokesHandlerAndReturnsUnit()
    {
        var calls = new List<string>();
        var mediator = BuildMediator(services =>
            services.AddScoped<IRequestHandler<Touch>, TouchHandler>());

        var response = await mediator.Send(new Touch(calls));

        Assert.Equal(["touched"], calls);
        Assert.Equal(Unit.Value, response);
    }

    [Fact]
    public async Task Publish_InvokesEveryRegisteredHandler()
    {
        var calls = new List<string>();
        var mediator = BuildMediator(services =>
        {
            services.AddSingleton(calls);
            services.AddScoped<INotificationHandler<Notified>, FirstNotifiedHandler>();
            services.AddScoped<INotificationHandler<Notified>, SecondNotifiedHandler>();
        });

        await mediator.Publish(new Notified());

        Assert.Equal(["first", "second"], calls);
    }

    [Fact]
    public async Task Publish_WithNoRegisteredHandlers_DoesNothing()
    {
        var mediator = BuildMediator();

        await mediator.Publish(new Notified());
    }

    [Fact]
    public void AddMediator_RegistersHandlersFoundInGivenAssembly()
    {
        // Checked against the raw service descriptors, not a built provider: some of the
        // handlers above take constructor dependencies this test never registers.
        var services = new ServiceCollection();

        services.AddMediator(typeof(MediatorTests).Assembly);

        Assert.Contains(services, d =>
            d.ServiceType == typeof(IRequestHandler<Ping, string>) && d.ImplementationType == typeof(PingHandler));
        Assert.Contains(services, d =>
            d.ServiceType == typeof(IRequestHandler<Touch>) && d.ImplementationType == typeof(TouchHandler));
        Assert.Contains(services, d =>
            d.ServiceType == typeof(INotificationHandler<Notified>) && d.ImplementationType == typeof(FirstNotifiedHandler));
        Assert.Contains(services, d =>
            d.ServiceType == typeof(INotificationHandler<Notified>) && d.ImplementationType == typeof(SecondNotifiedHandler));
    }
}
