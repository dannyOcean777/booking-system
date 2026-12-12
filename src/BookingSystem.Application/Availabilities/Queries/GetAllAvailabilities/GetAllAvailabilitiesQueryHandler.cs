using BookingSystem.Application.Availabilities.ReadModels;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Availabilities.Queries.GetAllAvailabilities;


public class GetAllAvailabilitiesQueryHandler : IRequestHandler<GetAllAvailabilitiesQuery, IEnumerable<AvailabilityReadModel>>
{
    private readonly IAvailabilityReadRepository _availabilityReadRepository;

    public GetAllAvailabilitiesQueryHandler(IAvailabilityReadRepository availabilityReadRepository)
    {
        _availabilityReadRepository = availabilityReadRepository ?? throw new ArgumentNullException(nameof(availabilityReadRepository));
    }

    public async Task<IEnumerable<AvailabilityReadModel>> Handle(GetAllAvailabilitiesQuery request, CancellationToken cancellationToken)
    {
        return await _availabilityReadRepository.GetAllAsync(cancellationToken);
    }
}