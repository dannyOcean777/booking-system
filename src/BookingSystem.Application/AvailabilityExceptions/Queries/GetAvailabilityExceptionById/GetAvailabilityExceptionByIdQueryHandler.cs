using BookingSystem.Application.AvailabilityExceptions.ReadModels;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.AvailabilityExceptions.Queries.GetAvailabilityExceptionById;

public class GetAvailabilityExceptionByIdQueryHandler : IRequestHandler<GetAvailabilityExceptionByIdQuery, AvailabilityExceptionReadModel>
{
    private readonly IAvailabilityExceptionReadRepository _availabilityExceptionReadRepository;

    public GetAvailabilityExceptionByIdQueryHandler(IAvailabilityExceptionReadRepository availabilityExceptionReadRepository)
    {
        _availabilityExceptionReadRepository = availabilityExceptionReadRepository ?? throw new ArgumentNullException(nameof(availabilityExceptionReadRepository));
    }

    public async Task<AvailabilityExceptionReadModel> Handle(GetAvailabilityExceptionByIdQuery request, CancellationToken cancellationToken)
    {
        var availabilityException = await _availabilityExceptionReadRepository.GetByIdAsync(request.AvailabilityExceptionId, cancellationToken);

        if(availabilityException is null)
            throw new NotFoundException($"AvailabilityException with Id {request.AvailabilityExceptionId} not found.");

        return availabilityException;
    }
}
