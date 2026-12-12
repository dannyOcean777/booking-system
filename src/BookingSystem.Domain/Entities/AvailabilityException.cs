using BookingSystem.Domain.Common;


namespace BookingSystem.Domain.Entities;

/// <summary>
/// An all-day closure for a specific <see cref="Date"/>, overriding whatever
/// <see cref="Availability"/> would otherwise say for that weekday (e.g. a
/// holiday or a one-off vacation day).
/// </summary>
public class AvailabilityException : Entity
{
    public DateOnly Date { get; private set; }

    /// <summary>
    /// Optional: <c>null</c> means "no reason given" and is accepted, but an
    /// explicitly passed empty/whitespace string is rejected — the two are
    /// treated as different inputs, not folded into one.
    /// </summary>
    public string? Reason { get; private set; }

    // Parameterless constructor required by EF Core to materialize the entity
    private AvailabilityException(){}

    private AvailabilityException(
        DateOnly date,
        string? reason
    )
    {
        if(reason is not null && string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reason cannot be empty.", nameof(reason));

        Date = date;
        Reason = reason;
    }

    public static AvailabilityException Create(
        DateOnly date,
        string? reason
    ) => new AvailabilityException(date, reason);

    public void UpdateReason(string? reason)
    {
        if(reason is not null && string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reason cannot be empty.", nameof(reason));

        Reason = reason;
    }
}