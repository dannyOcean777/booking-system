using BookingSystem.Shared.Mediator;
using BookingSystem.Application.Services.Repositories;
using Microsoft.Extensions.Logging;
using BookingSystem.Domain.Entities;
using BookingSystem.Application.Common;

namespace BookingSystem.Application.Services.Commands.CreateService;

public class CreateServiceCommandHandler : IRequestHandler<CreateServiceCommand, Guid>
{
    private readonly IServiceWriteRepository _serviceWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateServiceCommandHandler> _logger;

    public CreateServiceCommandHandler(
        IServiceWriteRepository serviceWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateServiceCommandHandler> logger
    )
    {
        _serviceWriteRepository = serviceWriteRepository ?? throw new ArgumentNullException(nameof(serviceWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Guid> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
    {
        var service = Service.Create(
            request.Name,
            request.DurationInMinutes,
            request.Price,
            request.Description
        );

        await _serviceWriteRepository.AddAsync(service, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Service {ServiceId} ({Name}) created successfully.", service.Id, service.Name);

        return service.Id;
    }
} 