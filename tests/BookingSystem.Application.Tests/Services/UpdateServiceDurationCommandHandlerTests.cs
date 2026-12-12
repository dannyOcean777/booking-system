using BookingSystem.Application.Common;
using BookingSystem.Application.Services.Commands.UpdateServiceDuration;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Services;

public class UpdateServiceDurationCommandHandlerTests
{
    private readonly Mock<IServiceWriteRepository> _serviceWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly UpdateServiceDurationCommandHandler _handler;

    public UpdateServiceDurationCommandHandlerTests()
    {
        _handler = new UpdateServiceDurationCommandHandler(
            _serviceWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<UpdateServiceDurationCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ExistingService_UpdatesDurationAndSavesChanges()
    {
        var service = Service.Create("Taglio", 30, 25.00m, null);
        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);

        await _handler.Handle(new UpdateServiceDurationCommand(service.Id, 45), CancellationToken.None);

        Assert.Equal(45, service.DurationInMinutes);
        _serviceWriteRepository.Verify(r => r.UpdateAsync(service, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ServiceNotFound_ThrowsNotFoundException()
    {
        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Service?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new UpdateServiceDurationCommand(Guid.NewGuid(), 45), CancellationToken.None));

        _serviceWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Service>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
