using BookingSystem.Shared.Mediator;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Availabilities.Commands.UpdateAvailabilityTimeRange;


public class UpdateAvailabilityTimeRangeCommandHandler : IRequestHandler<UpdateAvailabilityTimeRangeCommand>
{
    private readonly IAvailabilityWriteRepository _availabilityWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateAvailabilityTimeRangeCommandHandler> _logger;

    public UpdateAvailabilityTimeRangeCommandHandler(
        IAvailabilityWriteRepository availabilityWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateAvailabilityTimeRangeCommandHandler> logger
    )
    {
        _availabilityWriteRepository = availabilityWriteRepository ?? throw new ArgumentNullException(nameof(availabilityWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(UpdateAvailabilityTimeRangeCommand request, CancellationToken cancellationToken)
    {
        var availability = await _availabilityWriteRepository.GetByIdAsync(request.Id, cancellationToken);

        if(availability is null)
        {
            _logger.LogWarning("Availability with Id {AvailabilityId} not found.", request.Id);
            throw new NotFoundException($"Impossible to update Availability with Id {request.Id}.");
        }

        var siblings = await _availabilityWriteRepository.GetByWeekdayAsync(availability.Weekday, cancellationToken);
        if(siblings.Any(a => a.Id != availability.Id && a.OverlapsWith(availability.Weekday, request.StartTime, request.EndTime)))
        {
            _logger.LogWarning("Availability {AvailabilityId} new time range would overlap an existing one.", availability.Id);
            throw new ConflictException("Availability overlaps an existing one for the same weekday.");
        }

        availability.UpdateTimeRange(request.StartTime, request.EndTime);
        await _availabilityWriteRepository.UpdateAsync(availability, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Availability {AvailabilityId} updated successfully.", availability.Id);
    }
    
}