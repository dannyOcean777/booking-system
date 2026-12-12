namespace BookingSystem.Shared.Mediator;

// Stand-in "no value" response for commands that don't return anything:
// lets IRequest (non-generic) reuse the same Send<TResponse> pipeline as
// IRequest<TResponse> instead of needing a separate code path end to end.
public readonly struct Unit
{
    public static readonly Unit Value = default;
}
