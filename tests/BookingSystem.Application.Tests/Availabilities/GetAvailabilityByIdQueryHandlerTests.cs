using BookingSystem.Application.Availabilities.Queries.GetAvailabilityById;
using BookingSystem.Application.Availabilities.ReadModels;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Domain.Exceptions;
using Moq;

namespace BookingSystem.Application.Tests.Availabilities;

public class GetAvailabilityByIdQueryHandlerTests
{
    private readonly Mock<IAvailabilityReadRepository> _availabilityReadRepository = new();
    private readonly GetAvailabilityByIdQueryHandler _handler;

    public GetAvailabilityByIdQueryHandlerTests()
    {
        _handler = new GetAvailabilityByIdQueryHandler(_availabilityReadRepository.Object);
    }

    [Fact]
    public async Task Handle_ExistingAvailability_ReturnsReadModel()
    {
        var readModel = new AvailabilityReadModel { Id = Guid.NewGuid() };
        _availabilityReadRepository
            .Setup(r => r.GetByIdAsync(readModel.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModel);

        var result = await _handler.Handle(new GetAvailabilityByIdQuery(readModel.Id), CancellationToken.None);

        Assert.Same(readModel, result);
    }

    [Fact]
    public async Task Handle_AvailabilityNotFound_ThrowsNotFoundException()
    {
        _availabilityReadRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AvailabilityReadModel?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new GetAvailabilityByIdQuery(Guid.NewGuid()), CancellationToken.None));
    }
}
