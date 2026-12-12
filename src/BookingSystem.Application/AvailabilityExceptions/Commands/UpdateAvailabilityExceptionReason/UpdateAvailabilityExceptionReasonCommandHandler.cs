using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.AvailabilityExceptions.Commands.UpdateAvailabilityExceptionReason;

public class UpdateAvailabilityExceptionReasonCommandHandler : IRequestHandler<UpdateAvailabilityExceptionReasonCommand>
{
    private readonly IAvailabilityExceptionWriteRepository _availabilityExceptionWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateAvailabilityExceptionReasonCommandHandler> _logger;

    public UpdateAvailabilityExceptionReasonCommandHandler(
        IAvailabilityExceptionWriteRepository availabilityExceptionWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateAvailabilityExceptionReasonCommandHandler> logger
    )
    {
        _availabilityExceptionWriteRepository = availabilityExceptionWriteRepository ?? throw new ArgumentNullException(nameof(availabilityExceptionWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(UpdateAvailabilityExceptionReasonCommand request, CancellationToken cancellationToken)
    {
        var availabilityException = await _availabilityExceptionWriteRepository.GetByIdAsync(request.AvailabilityId, cancellationToken);

        if(availabilityException is null)
        {
            _logger.LogWarning("AvailabilityException with Id {AvailabilityExceptionId} not found.", request.AvailabilityId);
            throw new NotFoundException($"AvailabilityException with Id {request.AvailabilityId} not found.");
        }

        availabilityException.UpdateReason(request.Reason);
        await _availabilityExceptionWriteRepository.UpdateAsync(availabilityException, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("AvailabilityException {AvailabilityExceptionId} updated successfully.", availabilityException.Id);
    }
}