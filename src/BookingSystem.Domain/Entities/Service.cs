using BookingSystem.Domain.Common;

namespace BookingSystem.Domain.Entities;

public class Service : Entity
{
    public string Name { get; private set; } = string.Empty;
    public int DurationInMinutes { get; private set; }
    public decimal Price { get; private set; }

    /// <summary>
    /// Optional: <c>null</c> means "no description given" and is accepted,
    /// but an explicitly passed empty/whitespace string is rejected — the
    /// two are treated as different inputs, not folded into one.
    /// </summary>
    public string? Description { get; private set; }

    // Parameterless constructor required by EF Core to materialize the entity
    private Service(){}

    private Service(
        string name,
        int durationInMinutes,
        decimal price,
        string? description
    )
    {
        if(string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        if(durationInMinutes <= 0)
            throw new ArgumentException("DurationInMinutes cannot be zero or negative.", nameof(durationInMinutes));
        if(price < 0)
            throw new ArgumentException("Price cannot be negative.", nameof(price));
        if(description is not null && string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be null or empty.", nameof(description));
        Name = name;
        DurationInMinutes = durationInMinutes;
        Price = price;
        Description = description;
    }

    public static Service Create(
        string name,
        int durationInMinutes,
        decimal price,
        string? description
    ) => new Service(name, durationInMinutes, price, description);

    public void UpdateName(string name)
    {
        if(string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));

        Name = name;
    }

    /// <summary>
    /// Safe to change freely: each <c>Appointment</c> stores its own
    /// <c>StartTime</c>/<c>EndTime</c> computed at booking time, it does not
    /// reference this value live. Changing it only affects future slot
    /// calculations, never past appointments.
    /// </summary>
    public void UpdateDurationInMinutes(int durationInMinutes)
    {
        if(durationInMinutes <= 0)
            throw new ArgumentException("DurationInMinutes cannot be zero or negative.", nameof(durationInMinutes));

        DurationInMinutes = durationInMinutes;
    }

    public void UpdatePrice(decimal price)
    {
        if(price < 0)
            throw new ArgumentException("Price cannot be negative.", nameof(price));

        Price = price;
    }

    public void UpdateDescription(string? description)
    {
        if(description is not null && string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be null or empty.", nameof(description));

        Description = description;
    }

}