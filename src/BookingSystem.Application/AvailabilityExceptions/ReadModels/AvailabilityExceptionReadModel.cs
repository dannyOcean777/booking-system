namespace BookingSystem.Application.AvailabilityExceptions.ReadModels;

public class AvailabilityExceptionReadModel
{
    public Guid Id { get; set; }
    public DateOnly Date { get; set; }
    public string? Reason { get; set; }
}
