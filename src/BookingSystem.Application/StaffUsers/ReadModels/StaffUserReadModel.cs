using BookingSystem.Domain.Enums;

namespace BookingSystem.Application.StaffUsers.ReadModels;

public class StaffUserReadModel
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public StaffRole Role { get; set; }
}
