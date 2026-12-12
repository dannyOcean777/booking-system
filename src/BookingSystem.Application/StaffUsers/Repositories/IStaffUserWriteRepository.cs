using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.StaffUsers.Repositories;

public interface IStaffUserWriteRepository
{
    Task<StaffUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<StaffUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    // There is only ever one StaffUser in the whole platform.
    Task<StaffUser?> GetSingleAsync(CancellationToken cancellationToken = default);
    Task<Guid> AddAsync(StaffUser staffUser, CancellationToken cancellationToken = default);
    Task UpdateAsync(StaffUser staffUser, CancellationToken cancellationToken = default);
}
