using BookingSystem.Application.Common;
using BookingSystem.Application.Customers.Commands.DeleteCustomer;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Customers;

public class DeleteCustomerCommandHandlerTests
{
    private readonly Mock<ICustomerWriteRepository> _customerWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly DeleteCustomerCommandHandler _handler;

    public DeleteCustomerCommandHandlerTests()
    {
        _handler = new DeleteCustomerCommandHandler(
            _customerWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<DeleteCustomerCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ExistingCustomer_SoftDeletesAndSavesChanges()
    {
        var customer = Customer.Create("Mario", "Rossi", "mario.rossi@example.com", "3331234567", "some-hash");
        _customerWriteRepository
            .Setup(r => r.GetByIdAsync(customer.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        await _handler.Handle(new DeleteCustomerCommand(customer.Id), CancellationToken.None);

        Assert.NotNull(customer.DeletedAt);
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
            _handler.Handle(new DeleteCustomerCommand(Guid.NewGuid()), CancellationToken.None));

        _customerWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_AlreadyDeletedCustomer_ThrowsConflictException()
    {
        var customer = Customer.Create("Mario", "Rossi", "mario.rossi@example.com", "3331234567", "some-hash");
        customer.Delete();
        _customerWriteRepository
            .Setup(r => r.GetByIdAsync(customer.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(new DeleteCustomerCommand(customer.Id), CancellationToken.None));
    }
}
