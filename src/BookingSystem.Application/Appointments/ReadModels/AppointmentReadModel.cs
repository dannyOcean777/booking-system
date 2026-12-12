using BookingSystem.Domain.Enums;

namespace BookingSystem.Application.Appointments.ReadModels;

public class AppointmentReadModel
{
    public Guid Id { get; set; }
    public Guid StaffUserId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ServiceId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public AppointmentStatus Status { get; set; }
}
