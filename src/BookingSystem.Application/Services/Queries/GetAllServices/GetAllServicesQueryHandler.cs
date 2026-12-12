using BookingSystem.Application.Services.ReadModels;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Services.Queries.GetAllServices;

// No null-check/NotFoundException here unlike the other Service handlers:
// an empty result is a valid list, not an error case.
public class GetAllServicesQueryHandler : IRequestHandler<GetAllServicesQuery, IEnumerable<ServiceReadModel>>
{
    private readonly IServiceReadRepository _serviceReadRepository;

    public GetAllServicesQueryHandler(IServiceReadRepository serviceReadRepository)
    {
        _serviceReadRepository = serviceReadRepository ?? throw new ArgumentNullException(nameof(serviceReadRepository));
    }

    public async Task<IEnumerable<ServiceReadModel>> Handle(GetAllServicesQuery request, CancellationToken cancellationToken) =>
        await _serviceReadRepository.GetAllAsync(cancellationToken);
}
