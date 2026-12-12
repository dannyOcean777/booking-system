using BookingSystem.Application.AvailabilityExceptions.Queries.GetAvailabilityExceptionById;
using BookingSystem.Application.AvailabilityExceptions.ReadModels;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Domain.Exceptions;
using Moq;

namespace BookingSystem.Application.Tests.AvailabilityExceptions;

public class GetAvailabilityExceptionByIdQueryHandlerTests
{
    private readonly Mock<IAvailabilityExceptionReadRepository> _availabilityExceptionReadRepository = new();
    private readonly GetAvailabilityExceptionByIdQueryHandler _handler;

    public GetAvailabilityExceptionByIdQueryHandlerTests()
    {
        _handler = new GetAvailabilityExceptionByIdQueryHandler(_availabilityExceptionReadRepository.Object);
    }

    [Fact]
    public async Task Handle_ExistingAvailabilityException_ReturnsReadModel()
    {
        var readModel = new AvailabilityExceptionReadModel { Id = Guid.NewGuid() };
        _availabilityExceptionReadRepository
            .Setup(r => r.GetByIdAsync(readModel.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModel);

        var result = await _handler.Handle(new GetAvailabilityExceptionByIdQuery(readModel.Id), CancellationToken.None);

        Assert.Same(readModel, result);
    }

    [Fact]
    public async Task Handle_AvailabilityExceptionNotFound_ThrowsNotFoundException()
    {
        _availabilityExceptionReadRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AvailabilityExceptionReadModel?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new GetAvailabilityExceptionByIdQuery(Guid.NewGuid()), CancellationToken.None));
    }
}
