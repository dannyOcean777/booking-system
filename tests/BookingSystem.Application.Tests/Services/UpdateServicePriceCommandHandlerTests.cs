using BookingSystem.Application.Common;
using BookingSystem.Application.Services.Commands.UpdateServicePrice;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Services;

public class UpdateServicePriceCommandHandlerTests
{
    private readonly Mock<IServiceWriteRepository> _serviceWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly UpdateServicePriceCommandHandler _handler;

    public UpdateServicePriceCommandHandlerTests()
    {
        _handler = new UpdateServicePriceCommandHandler(
            _serviceWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<UpdateServicePriceCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ExistingService_UpdatesPriceAndSavesChanges()
    {
        var service = Service.Create("Taglio", 30, 25.00m, null);
        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);

        await _handler.Handle(new UpdateServicePriceCommand(service.Id, 30.00m), CancellationToken.None);

        Assert.Equal(30.00m, service.Price);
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
            _handler.Handle(new UpdateServicePriceCommand(Guid.NewGuid(), 30.00m), CancellationToken.None));

        _serviceWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Service>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
