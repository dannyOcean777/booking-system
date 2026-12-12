using BookingSystem.Application.Common;
using BookingSystem.Application.Customers.Commands.UpdateCustomerContactInfo;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Customers;

public class UpdateCustomerContactInfoCommandHandlerTests
{
    private readonly Mock<ICustomerWriteRepository> _customerWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly UpdateCustomerContactInfoCommandHandler _handler;

    public UpdateCustomerContactInfoCommandHandlerTests()
    {
        _handler = new UpdateCustomerContactInfoCommandHandler(
            _customerWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<UpdateCustomerContactInfoCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ExistingCustomer_UpdatesContactInfoAndSavesChanges()
    {
        var customer = Customer.Create("Mario", "Rossi", "mario.rossi@example.com", "3331234567", "some-hash");
        _customerWriteRepository
            .Setup(r => r.GetByIdAsync(customer.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        await _handler.Handle(new UpdateCustomerContactInfoCommand(customer.Id, "nuova@example.com", "3339876543"), CancellationToken.None);

        Assert.Equal("nuova@example.com", customer.Email);
        Assert.Equal("3339876543", customer.Phone);
        _customerWriteRepository.Verify(r => r.UpdateAsync(customer, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CustomerNotFound_ThrowsNotFoundException()
    {
        _customerWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new UpdateCustomerContactInfoCommand(Guid.NewGuid(), "nuova@example.com", "3339876543"), CancellationToken.None));

        _customerWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
