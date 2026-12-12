using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Availabilities.Commands.UpdateAvailabilityWeekday;

public class UpdateAvailabilityWeekdayCommandHandler : IRequestHandler<UpdateAvailabilityWeekdayCommand>
{
    private readonly IAvailabilityWriteRepository _availabilityWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateAvailabilityWeekdayCommandHandler> _logger;

    public UpdateAvailabilityWeekdayCommandHandler(
        IAvailabilityWriteRepository availabilityWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateAvailabilityWeekdayCommandHandler> logger
    )
    {
        _availabilityWriteRepository = availabilityWriteRepository ?? throw new ArgumentNullException(nameof(availabilityWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(UpdateAvailabilityWeekdayCommand request, CancellationToken cancellationToken)
    {
        var availability = await _availabilityWriteRepository.GetByIdAsync(request.AvailabilityId, cancellationToken);

        if(availability is null)
        {
            _logger.LogWarning("Availability with Id {AvailabilityId} not found.", request.AvailabilityId);
            throw new NotFoundException($"Impossible to update Availability with Id {request.AvailabilityId}.");
        }

        var siblings = await _availabilityWriteRepository.GetByWeekdayAsync(request.Weekday, cancellationToken);
        if(siblings.Any(a => a.Id != availability.Id && a.OverlapsWith(request.Weekday, availability.StartTime, availability.EndTime)))
        {
            _logger.LogWarning("Availability {AvailabilityId} moved to {Weekday} would overlap an existing one.", availability.Id, request.Weekday);
            throw new ConflictException("Availability overlaps an existing one for the same weekday.");
        }

        availability.UpdateWeekday(request.Weekday);
        await _availabilityWriteRepository.UpdateAsync(availability, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Availability {AvailabilityId} updated successfully.", availability.Id);
    }
}