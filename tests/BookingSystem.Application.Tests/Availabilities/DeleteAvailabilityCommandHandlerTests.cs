using BookingSystem.Application.Availabilities.Commands.DeleteAvailability;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Availabilities;

public class DeleteAvailabilityCommandHandlerTests
{
    private readonly Mock<IAvailabilityWriteRepository> _availabilityWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly DeleteAvailabilityCommandHandler _handler;

    public DeleteAvailabilityCommandHandlerTests()
    {
        _handler = new DeleteAvailabilityCommandHandler(
            _availabilityWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<DeleteAvailabilityCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ExistingAvailability_DeletesAndSavesChanges()
    {
        var availability = Availability.Create(Weekday.Monday, new TimeOnly(9, 0), new TimeOnly(17, 0));
        _availabilityWriteRepository
            .Setup(r => r.GetByIdAsync(availability.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(availability);

        await _handler.Handle(new DeleteAvailabilityCommand(availability.Id), CancellationToken.None);

        _availabilityWriteRepository.Verify(r => r.DeleteAsync(availability.Id, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AvailabilityNotFound_ThrowsNotFoundException()
    {
        _availabilityWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Availability?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new DeleteAvailabilityCommand(Guid.NewGuid()), CancellationToken.None));

        _availabilityWriteRepository.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
