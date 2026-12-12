using BookingSystem.Application.Services.Queries.GetServiceById;
using BookingSystem.Application.Services.ReadModels;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Services;

public class GetServiceByIdQueryHandlerTests
{
    private readonly Mock<IServiceReadRepository> _serviceReadRepository = new();
    private readonly GetServiceByIdQueryHandler _handler;

    public GetServiceByIdQueryHandlerTests()
    {
        _handler = new GetServiceByIdQueryHandler(
            _serviceReadRepository.Object,
            Mock.Of<ILogger<GetServiceByIdQueryHandler>>());
    }

    [Fact]
    public async Task Handle_ExistingService_ReturnsReadModel()
    {
        var readModel = new ServiceReadModel { Id = Guid.NewGuid(), Name = "Taglio" };
        _serviceReadRepository
            .Setup(r => r.GetByIdAsync(readModel.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModel);

        var result = await _handler.Handle(new GetServiceByIdQuery(readModel.Id), CancellationToken.None);

        Assert.Same(readModel, result);
    }

    [Fact]
    public async Task Handle_ServiceNotFound_ThrowsNotFoundException()
    {
        _serviceReadRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ServiceReadModel?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new GetServiceByIdQuery(Guid.NewGuid()), CancellationToken.None));
    }
}
