using BookingSystem.Application.Common;
using BookingSystem.Application.Services.Commands.UpdateServiceDescription;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Services;

public class UpdateServiceDescriptionCommandHandlerTests
{
    private readonly Mock<IServiceWriteRepository> _serviceWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly UpdateServiceDescriptionCommandHandler _handler;

    public UpdateServiceDescriptionCommandHandlerTests()
    {
        _handler = new UpdateServiceDescriptionCommandHandler(
            _serviceWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<UpdateServiceDescriptionCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ExistingService_UpdatesDescriptionAndSavesChanges()
    {
        var service = Service.Create("Taglio", 30, 25.00m, "Vecchia descrizione");
        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);

        await _handler.Handle(new UpdateServiceDescriptionCommand(service.Id, "Nuova descrizione"), CancellationToken.None);

        Assert.Equal("Nuova descrizione", service.Description);
        _serviceWriteRepository.Verify(r => r.UpdateAsync(service, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NullDescription_ClearsDescription()
    {
        var service = Service.Create("Taglio", 30, 25.00m, "Vecchia descrizione");
        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);

        await _handler.Handle(new UpdateServiceDescriptionCommand(service.Id, null), CancellationToken.None);

        Assert.Null(service.Description);
    }

    [Fact]
    public async Task Handle_ServiceNotFound_ThrowsNotFoundException()
    {
        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Service?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new UpdateServiceDescriptionCommand(Guid.NewGuid(), "Nuova descrizione"), CancellationToken.None));

        _serviceWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Service>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
