using BookingSystem.Application.Customers.Queries.GetAllCustomers;
using BookingSystem.Application.Customers.ReadModels;
using BookingSystem.Application.Customers.Repositories;
using Moq;

namespace BookingSystem.Application.Tests.Customers;

public class GetAllCustomersQueryHandlerTests
{
    private readonly Mock<ICustomerReadRepository> _customerReadRepository = new();
    private readonly GetAllCustomersQueryHandler _handler;

    public GetAllCustomersQueryHandlerTests()
    {
        _handler = new GetAllCustomersQueryHandler(_customerReadRepository.Object);
    }

    [Fact]
    public async Task Handle_RepositoryHasCustomers_ReturnsThem()
    {
        var readModels = new List<CustomerReadModel>
        {
            new() { Id = Guid.NewGuid() },
            new() { Id = Guid.NewGuid() }
        };
        _customerReadRepository
            .Setup(r => r.GetAllAsync(It.IsAny<bool?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModels);

        var result = await _handler.Handle(new GetAllCustomersQuery(), CancellationToken.None);

        Assert.Equal(readModels, result);
    }

    [Fact]
    public async Task Handle_RepositoryHasNoCustomers_ReturnsEmpty()
    {
        _customerReadRepository
            .Setup(r => r.GetAllAsync(It.IsAny<bool?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<CustomerReadModel>());

        var result = await _handler.Handle(new GetAllCustomersQuery(), CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_IncludeDeletedTrue_ForwardsFlagToRepository()
    {
        _customerReadRepository
            .Setup(r => r.GetAllAsync(true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<CustomerReadModel>());

        await _handler.Handle(new GetAllCustomersQuery(true), CancellationToken.None);

        _customerReadRepository.Verify(r => r.GetAllAsync(true, It.IsAny<CancellationToken>()), Times.Once);
    }
}
