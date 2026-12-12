using BookingSystem.Application.Appointments.ReadModels;

namespace BookingSystem.Application.Appointments.Repositories;

public interface IAppointmentReadRepository
{
    Task<AppointmentReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<AppointmentReadModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<AppointmentReadModel>> GetByDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<IEnumerable<AppointmentReadModel>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
}
