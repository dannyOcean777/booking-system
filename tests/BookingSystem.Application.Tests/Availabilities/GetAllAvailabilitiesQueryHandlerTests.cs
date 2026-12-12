using BookingSystem.Application.Availabilities.Queries.GetAllAvailabilities;
using BookingSystem.Application.Availabilities.ReadModels;
using BookingSystem.Application.Availabilities.Repositories;
using Moq;

namespace BookingSystem.Application.Tests.Availabilities;

public class GetAllAvailabilitiesQueryHandlerTests
{
    private readonly Mock<IAvailabilityReadRepository> _availabilityReadRepository = new();
    private readonly GetAllAvailabilitiesQueryHandler _handler;

    public GetAllAvailabilitiesQueryHandlerTests()
    {
        _handler = new GetAllAvailabilitiesQueryHandler(_availabilityReadRepository.Object);
    }

    [Fact]
    public async Task Handle_RepositoryHasAvailabilities_ReturnsThem()
    {
        var readModels = new List<AvailabilityReadModel>
        {
            new() { Id = Guid.NewGuid() },
            new() { Id = Guid.NewGuid() }
        };
        _availabilityReadRepository
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModels);

        var result = await _handler.Handle(new GetAllAvailabilitiesQuery(), CancellationToken.None);

        Assert.Equal(readModels, result);
    }

    [Fact]
    public async Task Handle_RepositoryHasNoAvailabilities_ReturnsEmpty()
    {
        _availabilityReadRepository
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<AvailabilityReadModel>());

        var result = await _handler.Handle(new GetAllAvailabilitiesQuery(), CancellationToken.None);

        Assert.Empty(result);
    }
}
