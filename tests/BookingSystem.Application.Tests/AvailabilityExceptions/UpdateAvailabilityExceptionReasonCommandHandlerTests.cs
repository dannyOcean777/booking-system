using BookingSystem.Application.AvailabilityExceptions.Commands.UpdateAvailabilityExceptionReason;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.AvailabilityExceptions;

public class UpdateAvailabilityExceptionReasonCommandHandlerTests
{
    private readonly Mock<IAvailabilityExceptionWriteRepository> _availabilityExceptionWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly UpdateAvailabilityExceptionReasonCommandHandler _handler;

    public UpdateAvailabilityExceptionReasonCommandHandlerTests()
    {
        _handler = new UpdateAvailabilityExceptionReasonCommandHandler(
            _availabilityExceptionWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<UpdateAvailabilityExceptionReasonCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ExistingAvailabilityException_UpdatesReasonAndSavesChanges()
    {
        var availabilityException = AvailabilityException.Create(new DateOnly(2026, 12, 25), "Natale");
        _availabilityExceptionWriteRepository
            .Setup(r => r.GetByIdAsync(availabilityException.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(availabilityException);

        await _handler.Handle(new UpdateAvailabilityExceptionReasonCommand(availabilityException.Id, "Festivita"), CancellationToken.None);

        Assert.Equal("Festivita", availabilityException.Reason);
        _availabilityExceptionWriteRepository.Verify(r => r.UpdateAsync(availabilityException, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AvailabilityExceptionNotFound_ThrowsNotFoundException()
    {
        _availabilityExceptionWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AvailabilityException?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new UpdateAvailabilityExceptionReasonCommand(Guid.NewGuid(), "Festivita"), CancellationToken.None));

        _availabilityExceptionWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<AvailabilityException>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
