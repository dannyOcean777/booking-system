using BookingSystem.Application.AvailabilityExceptions.ReadModels;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.AvailabilityExceptions.Queries.GetAllAvailabilityExceptions;

public class GetAllAvailabilityExceptionsQueryHandler : IRequestHandler<GetAllAvailabilityExceptionsQuery, IEnumerable<AvailabilityExceptionReadModel>>
{
    private readonly IAvailabilityExceptionReadRepository _availabilityExceptionReadRepository;

    public GetAllAvailabilityExceptionsQueryHandler(IAvailabilityExceptionReadRepository availabilityExceptionReadRepository)
    {
        _availabilityExceptionReadRepository = availabilityExceptionReadRepository ?? throw new ArgumentNullException(nameof(availabilityExceptionReadRepository));
    }

    public async Task<IEnumerable<AvailabilityExceptionReadModel>> Handle(GetAllAvailabilityExceptionsQuery request, CancellationToken cancellationToken)
    {
        return await _availabilityExceptionReadRepository.GetAllAsync(cancellationToken);
    }
}
