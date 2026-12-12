using BookingSystem.Application.AvailabilityExceptions.Commands.CreateAvailabilityException;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.AvailabilityExceptions;

public class CreateAvailabilityExceptionCommandHandlerTests
{
    private readonly Mock<IAvailabilityExceptionWriteRepository> _availabilityExceptionWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly CreateAvailabilityExceptionCommandHandler _handler;

    public CreateAvailabilityExceptionCommandHandlerTests()
    {
        _handler = new CreateAvailabilityExceptionCommandHandler(
            _availabilityExceptionWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<CreateAvailabilityExceptionCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ValidCommand_AddsAvailabilityExceptionWithGivenData()
    {
        AvailabilityException? added = null;
        _availabilityExceptionWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<AvailabilityException>(), It.IsAny<CancellationToken>()))
            .Callback<AvailabilityException, CancellationToken>((entity, _) => added = entity)
            .ReturnsAsync(Guid.NewGuid());

        var command = new CreateAvailabilityExceptionCommand(new DateOnly(2026, 12, 25), "Natale");

        await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(added);
        Assert.Equal(command.Date, added!.Date);
        Assert.Equal(command.Reason, added.Reason);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsNewAvailabilityExceptionId()
    {
        AvailabilityException? added = null;
        _availabilityExceptionWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<AvailabilityException>(), It.IsAny<CancellationToken>()))
            .Callback<AvailabilityException, CancellationToken>((entity, _) => added = entity)
            .ReturnsAsync(Guid.NewGuid());

        var command = new CreateAvailabilityExceptionCommand(new DateOnly(2026, 12, 25), null);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(added!.Id, result);
    }

    [Fact]
    public async Task Handle_ValidCommand_SavesChanges()
    {
        _availabilityExceptionWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<AvailabilityException>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Guid.NewGuid());

        var command = new CreateAvailabilityExceptionCommand(new DateOnly(2026, 12, 25), null);

        await _handler.Handle(command, CancellationToken.None);

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
