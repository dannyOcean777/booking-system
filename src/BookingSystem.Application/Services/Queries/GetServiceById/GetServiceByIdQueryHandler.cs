using BookingSystem.Application.Common;
using BookingSystem.Application.Services.ReadModels;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Services.Queries.GetServiceById;

public class GetServiceByIdQueryHandler : IRequestHandler<GetServiceByIdQuery, ServiceReadModel>
{
    private readonly IServiceReadRepository _serviceReadRepository;
    private readonly ILogger<GetServiceByIdQueryHandler> _logger;

    public GetServiceByIdQueryHandler(
        IServiceReadRepository serviceReadRepository,
        ILogger<GetServiceByIdQueryHandler> logger
    )
    {
        _serviceReadRepository = serviceReadRepository ?? throw new ArgumentNullException(nameof(serviceReadRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    public async Task<ServiceReadModel> Handle(GetServiceByIdQuery request, CancellationToken cancellationToken)
    {
        var serviceReadModel = await _serviceReadRepository.GetByIdAsync(request.Id, cancellationToken);
        if(serviceReadModel is null)
        {
            _logger.LogWarning("Service with Id {ServiceId} not found.", request.Id);
            throw new NotFoundException($"Service with Id {request.Id} not found.");
        }

        return serviceReadModel;
    }
}