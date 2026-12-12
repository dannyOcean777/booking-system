namespace BookingSystem.Shared.Mediator;

// A command or query that expects a response of type TResponse.
public interface IRequest<TResponse>
{
}

// A command that doesn't return anything: modeled as IRequest<Unit> rather
// than as its own thing, so it reuses the same Send<TResponse> pipeline.
public interface IRequest : IRequest<Unit>
{
}
