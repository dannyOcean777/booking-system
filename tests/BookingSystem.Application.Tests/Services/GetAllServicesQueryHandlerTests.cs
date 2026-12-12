using BookingSystem.Application.Services.Queries.GetAllServices;
using BookingSystem.Application.Services.ReadModels;
using BookingSystem.Application.Services.Repositories;
using Moq;

namespace BookingSystem.Application.Tests.Services;

public class GetAllServicesQueryHandlerTests
{
    private readonly Mock<IServiceReadRepository> _serviceReadRepository = new();
    private readonly GetAllServicesQueryHandler _handler;

    public GetAllServicesQueryHandlerTests()
    {
        _handler = new GetAllServicesQueryHandler(_serviceReadRepository.Object);
    }

    [Fact]
    public async Task Handle_RepositoryHasServices_ReturnsThem()
    {
        var readModels = new List<ServiceReadModel>
        {
            new() { Id = Guid.NewGuid(), Name = "Taglio" },
            new() { Id = Guid.NewGuid(), Name = "Barba" }
        };
        _serviceReadRepository
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModels);

        var result = await _handler.Handle(new GetAllServicesQuery(), CancellationToken.None);

        Assert.Equal(readModels, result);
    }

    [Fact]
    public async Task Handle_RepositoryHasNoServices_ReturnsEmpty()
    {
        _serviceReadRepository
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<ServiceReadModel>());

        var result = await _handler.Handle(new GetAllServicesQuery(), CancellationToken.None);

        Assert.Empty(result);
    }
}
