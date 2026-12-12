using BookingSystem.Application.Common;
using BookingSystem.Application.Services.Commands.CreateService;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Services;

public class CreateServiceCommandHandlerTests
{
    private readonly Mock<IServiceWriteRepository> _serviceWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly CreateServiceCommandHandler _handler;

    public CreateServiceCommandHandlerTests()
    {
        _handler = new CreateServiceCommandHandler(
            _serviceWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<CreateServiceCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ValidCommand_AddsServiceWithGivenData()
    {
        Service? addedService = null;
        _serviceWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<Service>(), It.IsAny<CancellationToken>()))
            .Callback<Service, CancellationToken>((service, _) => addedService = service)
            .ReturnsAsync(Guid.NewGuid());

        var command = new CreateServiceCommand("Taglio", 30, 25.00m, "Taglio capelli uomo");

        await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(addedService);
        Assert.Equal(command.Name, addedService!.Name);
        Assert.Equal(command.DurationInMinutes, addedService.DurationInMinutes);
        Assert.Equal(command.Price, addedService.Price);
        Assert.Equal(command.Description, addedService.Description);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsNewServiceId()
    {
        Service? addedService = null;
        _serviceWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<Service>(), It.IsAny<CancellationToken>()))
            .Callback<Service, CancellationToken>((service, _) => addedService = service)
            .ReturnsAsync(Guid.NewGuid());

        var command = new CreateServiceCommand("Taglio", 30, 25.00m, null);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(addedService!.Id, result);
    }

    [Fact]
    public async Task Handle_ValidCommand_SavesChanges()
    {
        _serviceWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<Service>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Guid.NewGuid());

        var command = new CreateServiceCommand("Taglio", 30, 25.00m, null);

        await _handler.Handle(command, CancellationToken.None);

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
