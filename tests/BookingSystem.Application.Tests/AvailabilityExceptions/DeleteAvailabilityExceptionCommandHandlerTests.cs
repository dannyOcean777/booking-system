using BookingSystem.Application.AvailabilityExceptions.Commands.DeleteAvailabilityException;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.AvailabilityExceptions;

public class DeleteAvailabilityExceptionCommandHandlerTests
{
    private readonly Mock<IAvailabilityExceptionWriteRepository> _availabilityExceptionWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly DeleteAvailabilityExceptionCommandHandler _handler;

    public DeleteAvailabilityExceptionCommandHandlerTests()
    {
        _handler = new DeleteAvailabilityExceptionCommandHandler(
            _availabilityExceptionWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<DeleteAvailabilityExceptionCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ExistingAvailabilityException_DeletesAndSavesChanges()
    {
        var availabilityException = AvailabilityException.Create(new DateOnly(2026, 12, 25), null);
        _availabilityExceptionWriteRepository
            .Setup(r => r.GetByIdAsync(availabilityException.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(availabilityException);

        await _handler.Handle(new DeleteAvailabilityExceptionCommand(availabilityException.Id), CancellationToken.None);

        _availabilityExceptionWriteRepository.Verify(r => r.DeleteAsync(availabilityException.Id, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AvailabilityExceptionNotFound_ThrowsNotFoundException()
    {
        _availabilityExceptionWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AvailabilityException?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new DeleteAvailabilityExceptionCommand(Guid.NewGuid()), CancellationToken.None));

        _availabilityExceptionWriteRepository.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
