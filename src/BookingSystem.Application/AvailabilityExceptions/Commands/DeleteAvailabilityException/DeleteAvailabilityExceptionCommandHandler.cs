using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.AvailabilityExceptions.Commands.DeleteAvailabilityException;

public class DeleteAvailabilityExceptionCommandHandler : IRequestHandler<DeleteAvailabilityExceptionCommand>
{
    private readonly IAvailabilityExceptionWriteRepository _availabilityExceptionWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeleteAvailabilityExceptionCommandHandler> _logger;

    public DeleteAvailabilityExceptionCommandHandler(
        IAvailabilityExceptionWriteRepository availabilityExceptionWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteAvailabilityExceptionCommandHandler> logger
    )
    {
        _availabilityExceptionWriteRepository = availabilityExceptionWriteRepository ?? throw new ArgumentNullException(nameof(availabilityExceptionWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(DeleteAvailabilityExceptionCommand request, CancellationToken cancellationToken)
    {
        var availabilityException = await _availabilityExceptionWriteRepository.GetByIdAsync(request.AvailabilityExceptionId, cancellationToken);

        if(availabilityException is null)
        {
            _logger.LogWarning("AvailabilityException with Id {AvailabilityExceptionId} not found.", request.AvailabilityExceptionId);
            throw new NotFoundException($"AvailabilityException with Id {request.AvailabilityExceptionId} not found.");
        }

        await _availabilityExceptionWriteRepository.DeleteAsync(request.AvailabilityExceptionId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("AvailabilityException {AvailabilityExceptionId} deleted successfully.", request.AvailabilityExceptionId);
    }
}
