using BookingSystem.Application.Common;
using BookingSystem.Application.Customers.Commands.CreateCustomer;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Customers;

public class CreateCustomerCommandHandlerTests
{
    private readonly Mock<ICustomerWriteRepository> _customerWriteRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly CreateCustomerCommandHandler _handler;

    public CreateCustomerCommandHandlerTests()
    {
        _handler = new CreateCustomerCommandHandler(
            _customerWriteRepository.Object,
            _passwordHasher.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<CreateCustomerCommandHandler>>());
    }

    [Fact]
    public async Task Handle_EmailNotTaken_AddsCustomerWithHashedPassword()
    {
        _customerWriteRepository
            .Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);
        _passwordHasher.Setup(h => h.Hash("plain-password")).Returns("hashed-password");

        Customer? added = null;
        _customerWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()))
            .Callback<Customer, CancellationToken>((customer, _) => added = customer)
            .ReturnsAsync(Guid.NewGuid());

        var command = new CreateCustomerCommand("Mario", "Rossi", "mario.rossi@example.com", "3331234567", "plain-password");

        await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(added);
        Assert.Equal(command.Name, added!.Name);
        Assert.Equal(command.Surname, added.Surname);
        Assert.Equal(command.Email, added.Email);
        Assert.Equal(command.Phone, added.Phone);
        Assert.Equal("hashed-password", added.PasswordHash);
    }

    [Fact]
    public async Task Handle_EmailNotTaken_ReturnsNewCustomerId()
    {
        _customerWriteRepository
            .Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);
        _passwordHasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed-password");

        Customer? added = null;
        _customerWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()))
            .Callback<Customer, CancellationToken>((customer, _) => added = customer)
            .ReturnsAsync(Guid.NewGuid());

        var command = new CreateCustomerCommand("Mario", "Rossi", "mario.rossi@example.com", "3331234567", "plain-password");

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(added!.Id, result);
    }

    [Fact]
    public async Task Handle_EmailAlreadyTaken_ThrowsConflictException()
    {
        var existing = Customer.Create("Mario", "Rossi", "mario.rossi@example.com", "3331234567", "some-hash");
        _customerWriteRepository
            .Setup(r => r.GetByEmailAsync("mario.rossi@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(new CreateCustomerCommand("Mario", "Rossi", "mario.rossi@example.com", "3331234567", "plain-password"), CancellationToken.None));

        _customerWriteRepository.Verify(r => r.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
