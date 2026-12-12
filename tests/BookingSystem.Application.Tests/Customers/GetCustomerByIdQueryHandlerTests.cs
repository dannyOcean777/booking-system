using BookingSystem.Application.Customers.Queries.GetCustomerById;
using BookingSystem.Application.Customers.ReadModels;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Domain.Exceptions;
using Moq;

namespace BookingSystem.Application.Tests.Customers;

public class GetCustomerByIdQueryHandlerTests
{
    private readonly Mock<ICustomerReadRepository> _customerReadRepository = new();
    private readonly GetCustomerByIdQueryHandler _handler;

    public GetCustomerByIdQueryHandlerTests()
    {
        _handler = new GetCustomerByIdQueryHandler(_customerReadRepository.Object);
    }

    [Fact]
    public async Task Handle_ExistingCustomer_ReturnsReadModel()
    {
        var readModel = new CustomerReadModel { Id = Guid.NewGuid() };
        _customerReadRepository
            .Setup(r => r.GetByIdAsync(readModel.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModel);

        var result = await _handler.Handle(new GetCustomerByIdQuery(readModel.Id), CancellationToken.None);

        Assert.Same(readModel, result);
    }

    [Fact]
    public async Task Handle_CustomerNotFound_ThrowsNotFoundException()
    {
        _customerReadRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerReadModel?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new GetCustomerByIdQuery(Guid.NewGuid()), CancellationToken.None));
    }
}
