using BookingSystem.Application.Availabilities.ReadModels;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Availabilities.Queries.GetAvailabilityById;


public class GetAvailabilityByIdQueryHandler : IRequestHandler<GetAvailabilityByIdQuery, AvailabilityReadModel>
{
    private readonly IAvailabilityReadRepository _availabilityReadRepository;

    public GetAvailabilityByIdQueryHandler(IAvailabilityReadRepository availabilityReadRepository)
    {
        _availabilityReadRepository = availabilityReadRepository ?? throw new ArgumentNullException(nameof(availabilityReadRepository));
    }

    public async Task<AvailabilityReadModel> Handle(GetAvailabilityByIdQuery request, CancellationToken cancellationToken)
    {
        var availability = await _availabilityReadRepository.GetByIdAsync(request.AvailabilityId,cancellationToken);

        if(availability is null)
            throw new NotFoundException($"Availability with Id {request.AvailabilityId} not found.");
        
        return availability;
    }
}