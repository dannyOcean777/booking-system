using BookingSystem.Application.StaffUsers.ReadModels;

namespace BookingSystem.Application.StaffUsers.Repositories;

public interface IStaffUserReadRepository
{
    Task<StaffUserReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<StaffUserReadModel?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
