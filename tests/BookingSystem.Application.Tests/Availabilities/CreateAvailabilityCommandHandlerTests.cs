using BookingSystem.Application.Availabilities.Commands.CreateAvailability;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Availabilities;

public class CreateAvailabilityCommandHandlerTests
{
    private readonly Mock<IAvailabilityWriteRepository> _availabilityWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly CreateAvailabilityCommandHandler _handler;

    public CreateAvailabilityCommandHandlerTests()
    {
        _availabilityWriteRepository
            .Setup(r => r.GetByWeekdayAsync(It.IsAny<Weekday>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<Availability>());

        _handler = new CreateAvailabilityCommandHandler(
            _availabilityWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<CreateAvailabilityCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ValidCommand_AddsAvailabilityWithGivenData()
    {
        Availability? addedAvailability = null;
        _availabilityWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<Availability>(), It.IsAny<CancellationToken>()))
            .Callback<Availability, CancellationToken>((availability, _) => addedAvailability = availability)
            .ReturnsAsync(Guid.NewGuid());

        var command = new CreateAvailabilityCommand(Weekday.Monday, new TimeOnly(9, 0), new TimeOnly(17, 0));

        await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(addedAvailability);
        Assert.Equal(command.Weekday, addedAvailability!.Weekday);
        Assert.Equal(command.StartTime, addedAvailability.StartTime);
        Assert.Equal(command.EndTime, addedAvailability.EndTime);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsNewAvailabilityId()
    {
        Availability? addedAvailability = null;
        _availabilityWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<Availability>(), It.IsAny<CancellationToken>()))
            .Callback<Availability, CancellationToken>((availability, _) => addedAvailability = availability)
            .ReturnsAsync(Guid.NewGuid());

        var command = new CreateAvailabilityCommand(Weekday.Monday, new TimeOnly(9, 0), new TimeOnly(17, 0));

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(addedAvailability!.Id, result);
    }

    [Fact]
    public async Task Handle_ValidCommand_SavesChanges()
    {
        _availabilityWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<Availability>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Guid.NewGuid());

        var command = new CreateAvailabilityCommand(Weekday.Monday, new TimeOnly(9, 0), new TimeOnly(17, 0));

        await _handler.Handle(command, CancellationToken.None);

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_OverlapsExistingAvailability_ThrowsConflictException()
    {
        var existing = Availability.Create(Weekday.Monday, new TimeOnly(9, 0), new TimeOnly(13, 0));
        _availabilityWriteRepository
            .Setup(r => r.GetByWeekdayAsync(Weekday.Monday, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { existing });

        var command = new CreateAvailabilityCommand(Weekday.Monday, new TimeOnly(12, 0), new TimeOnly(17, 0));

        await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(command, CancellationToken.None));

        _availabilityWriteRepository.Verify(r => r.AddAsync(It.IsAny<Availability>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
