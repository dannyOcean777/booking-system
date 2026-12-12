using BookingSystem.Application.Common;
using BookingSystem.Application.Services.Commands.UpdateServiceName;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Services;

public class UpdateServiceNameCommandHandlerTests
{
    private readonly Mock<IServiceWriteRepository> _serviceWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly UpdateServiceNameCommandHandler _handler;

    public UpdateServiceNameCommandHandlerTests()
    {
        _handler = new UpdateServiceNameCommandHandler(
            _serviceWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<UpdateServiceNameCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ExistingService_UpdatesNameAndSavesChanges()
    {
        var service = Service.Create("Taglio", 30, 25.00m, null);
        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);

        await _handler.Handle(new UpdateServiceNameCommand(service.Id, "Taglio e barba"), CancellationToken.None);

        Assert.Equal("Taglio e barba", service.Name);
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
            _handler.Handle(new UpdateServiceNameCommand(Guid.NewGuid(), "Taglio e barba"), CancellationToken.None));

        _serviceWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Service>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
