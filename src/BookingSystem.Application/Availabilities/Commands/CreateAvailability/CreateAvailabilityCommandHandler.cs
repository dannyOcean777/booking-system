using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Availabilities.Commands.CreateAvailability;

public class CreateAvailabilityCommandHandler : IRequestHandler<CreateAvailabilityCommand, Guid>
{
    private readonly IAvailabilityWriteRepository _availabilityWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateAvailabilityCommandHandler> _logger;

    public CreateAvailabilityCommandHandler(
        IAvailabilityWriteRepository availabilityWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateAvailabilityCommandHandler> logger
    )
    {
        _availabilityWriteRepository = availabilityWriteRepository ?? throw new ArgumentNullException(nameof(availabilityWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Guid> Handle(CreateAvailabilityCommand request, CancellationToken cancellationToken)
    {
        var siblings = await _availabilityWriteRepository.GetByWeekdayAsync(request.Weekday, cancellationToken);
        if(siblings.Any(a => a.OverlapsWith(request.Weekday, request.StartTime, request.EndTime)))
        {
            _logger.LogWarning("New availability on {Weekday} overlaps an existing one.", request.Weekday);
            throw new ConflictException("Availability overlaps an existing one for the same weekday.");
        }

        var availability = Availability.Create(
            request.Weekday,
            request.StartTime,
            request.EndTime
        );

        await _availabilityWriteRepository.AddAsync(availability, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("Availability created successfully.");
        return availability.Id;
    }
}