using BookingSystem.Application.AvailabilityExceptions.Queries.GetAllAvailabilityExceptions;
using BookingSystem.Application.AvailabilityExceptions.ReadModels;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using Moq;

namespace BookingSystem.Application.Tests.AvailabilityExceptions;

public class GetAllAvailabilityExceptionsQueryHandlerTests
{
    private readonly Mock<IAvailabilityExceptionReadRepository> _availabilityExceptionReadRepository = new();
    private readonly GetAllAvailabilityExceptionsQueryHandler _handler;

    public GetAllAvailabilityExceptionsQueryHandlerTests()
    {
        _handler = new GetAllAvailabilityExceptionsQueryHandler(_availabilityExceptionReadRepository.Object);
    }

    [Fact]
    public async Task Handle_RepositoryHasAvailabilityExceptions_ReturnsThem()
    {
        var readModels = new List<AvailabilityExceptionReadModel>
        {
            new() { Id = Guid.NewGuid() },
            new() { Id = Guid.NewGuid() }
        };
        _availabilityExceptionReadRepository
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModels);

        var result = await _handler.Handle(new GetAllAvailabilityExceptionsQuery(), CancellationToken.None);

        Assert.Equal(readModels, result);
    }

    [Fact]
    public async Task Handle_RepositoryHasNoAvailabilityExceptions_ReturnsEmpty()
    {
        _availabilityExceptionReadRepository
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<AvailabilityExceptionReadModel>());

        var result = await _handler.Handle(new GetAllAvailabilityExceptionsQuery(), CancellationToken.None);

        Assert.Empty(result);
    }
}
