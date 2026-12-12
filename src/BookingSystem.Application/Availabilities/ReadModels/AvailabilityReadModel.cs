using BookingSystem.Domain.Enums;

namespace BookingSystem.Application.Availabilities.ReadModels;

public class AvailabilityReadModel
{
    public Guid Id { get; set; }
    public Weekday Weekday { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}
