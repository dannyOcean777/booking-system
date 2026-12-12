using BookingSystem.Application.Common;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Services.Commands.UpdateServiceDuration;

public class UpdateServiceDurationCommandHandler : IRequestHandler<UpdateServiceDurationCommand>
{
    private readonly IServiceWriteRepository _serviceWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateServiceDurationCommandHandler> _logger;

    public UpdateServiceDurationCommandHandler(
        IServiceWriteRepository serviceWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateServiceDurationCommandHandler> logger
    )
    {
        _serviceWriteRepository = serviceWriteRepository ?? throw new ArgumentNullException(nameof(serviceWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(UpdateServiceDurationCommand request, CancellationToken cancellationToken)
    {
        var service = await _serviceWriteRepository.GetByIdAsync(request.Id, cancellationToken);
        if (service == null)
        {
            _logger.LogWarning("Service with Id {ServiceId} not found. Impossible to update.", request.Id);
            throw new NotFoundException($"Service with Id {request.Id} not found.");
        }

        service.UpdateDurationInMinutes(request.DurationInMinutes);
        await _serviceWriteRepository.UpdateAsync(service, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Service {ServiceId} updated successfully.", service.Id);
    }
}
