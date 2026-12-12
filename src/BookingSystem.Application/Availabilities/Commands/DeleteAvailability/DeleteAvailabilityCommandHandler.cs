using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Availabilities.Commands.DeleteAvailability;



public class DeleteAvailabilityCommandHandler : IRequestHandler<DeleteAvailabilityCommand>
{
    private readonly IAvailabilityWriteRepository _availabilityWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeleteAvailabilityCommandHandler> _logger;

    public DeleteAvailabilityCommandHandler(
        IAvailabilityWriteRepository availabilityWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteAvailabilityCommandHandler> logger
    )
    {        
        _availabilityWriteRepository = availabilityWriteRepository ?? throw new ArgumentNullException(nameof(availabilityWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(DeleteAvailabilityCommand request, CancellationToken cancellationToken)
    {

        var availability = await _availabilityWriteRepository.GetByIdAsync(request.AvailabilityId, cancellationToken);

        if(availability is null)
        {
            _logger.LogWarning("Availability with Id {AvailabilityId} not found.", request.AvailabilityId);
            throw new NotFoundException($"Impossible to delete Availability with Id {request.AvailabilityId}.");
        }

        await _availabilityWriteRepository.DeleteAsync(request.AvailabilityId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Availability {AvailabilityId} deleted successfully.", request.AvailabilityId);
    }
}