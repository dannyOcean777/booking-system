using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Entities;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.AvailabilityExceptions.Commands.CreateAvailabilityException;

public class CreateAvailabilityExceptionCommandHandler : IRequestHandler<CreateAvailabilityExceptionCommand, Guid>
{
    private readonly IAvailabilityExceptionWriteRepository _availabilityExceptionWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateAvailabilityExceptionCommandHandler> _logger;

    public CreateAvailabilityExceptionCommandHandler(
        IAvailabilityExceptionWriteRepository availabilityExceptionWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateAvailabilityExceptionCommandHandler> logger
    )
    {
        _availabilityExceptionWriteRepository = availabilityExceptionWriteRepository ?? throw new ArgumentNullException(nameof(availabilityExceptionWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Guid> Handle(CreateAvailabilityExceptionCommand request, CancellationToken cancellationToken)
    {
        var availabilityException = AvailabilityException.Create(
            request.Date,
            request.Reason
        );
        await _availabilityExceptionWriteRepository.AddAsync(availabilityException, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return availabilityException.Id;
    }
}