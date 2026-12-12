using BookingSystem.Application.Availabilities.Commands.UpdateAvailabilityTimeRange;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Availabilities;

public class UpdateAvailabilityTimeRangeCommandHandlerTests
{
    private readonly Mock<IAvailabilityWriteRepository> _availabilityWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly UpdateAvailabilityTimeRangeCommandHandler _handler;

    public UpdateAvailabilityTimeRangeCommandHandlerTests()
    {
        _availabilityWriteRepository
            .Setup(r => r.GetByWeekdayAsync(It.IsAny<Weekday>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<Availability>());

        _handler = new UpdateAvailabilityTimeRangeCommandHandler(
            _availabilityWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<UpdateAvailabilityTimeRangeCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ExistingAvailability_UpdatesTimeRangeAndSavesChanges()
    {
        var availability = Availability.Create(Weekday.Monday, new TimeOnly(9, 0), new TimeOnly(17, 0));
        _availabilityWriteRepository
            .Setup(r => r.GetByIdAsync(availability.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(availability);

        var newStart = new TimeOnly(10, 0);
        var newEnd = new TimeOnly(18, 0);

        await _handler.Handle(new UpdateAvailabilityTimeRangeCommand(availability.Id, newStart, newEnd), CancellationToken.None);

        Assert.Equal(newStart, availability.StartTime);
        Assert.Equal(newEnd, availability.EndTime);
        _availabilityWriteRepository.Verify(r => r.UpdateAsync(availability, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AvailabilityNotFound_ThrowsNotFoundException()
    {
        _availabilityWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Availability?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new UpdateAvailabilityTimeRangeCommand(Guid.NewGuid(), new TimeOnly(10, 0), new TimeOnly(18, 0)), CancellationToken.None));

        _availabilityWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Availability>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_OverlapsExistingAvailability_ThrowsConflictException()
    {
        var availability = Availability.Create(Weekday.Monday, new TimeOnly(9, 0), new TimeOnly(17, 0));
        var sibling = Availability.Create(Weekday.Monday, new TimeOnly(18, 0), new TimeOnly(20, 0));
        _availabilityWriteRepository
            .Setup(r => r.GetByIdAsync(availability.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(availability);
        _availabilityWriteRepository
            .Setup(r => r.GetByWeekdayAsync(Weekday.Monday, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { sibling });

        var newStart = new TimeOnly(19, 0);
        var newEnd = new TimeOnly(21, 0);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(new UpdateAvailabilityTimeRangeCommand(availability.Id, newStart, newEnd), CancellationToken.None));

        _availabilityWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Availability>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
