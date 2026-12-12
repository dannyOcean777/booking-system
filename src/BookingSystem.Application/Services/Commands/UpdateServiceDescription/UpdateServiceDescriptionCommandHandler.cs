using BookingSystem.Application.Common;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Services.Commands.UpdateServiceDescription;

public class UpdateServiceDescriptionCommandHandler : IRequestHandler<UpdateServiceDescriptionCommand>
{
    private readonly IServiceWriteRepository _serviceWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateServiceDescriptionCommandHandler> _logger;

    public UpdateServiceDescriptionCommandHandler(
        IServiceWriteRepository serviceWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateServiceDescriptionCommandHandler> logger
    )
    {
        _serviceWriteRepository = serviceWriteRepository ?? throw new ArgumentNullException(nameof(serviceWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(UpdateServiceDescriptionCommand request, CancellationToken cancellationToken)
    {
        var service = await _serviceWriteRepository.GetByIdAsync(request.Id, cancellationToken);
        if (service == null)
        {
            _logger.LogWarning("Service with Id {ServiceId} not found. Impossible to update.", request.Id);
            throw new NotFoundException($"Service with Id {request.Id} not found.");
        }

        service.UpdateDescription(request.Description);
        await _serviceWriteRepository.UpdateAsync(service, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Service {ServiceId} updated successfully.", service.Id);
    }
}
