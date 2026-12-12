using BookingSystem.Application.Auth.Commands.RefreshCustomerToken;
using BookingSystem.Application.Common;
using BookingSystem.Application.CustomerRefreshTokens.Repositories;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Auth;

public class RefreshCustomerTokenCommandHandlerTests
{
    private readonly Mock<ICustomerWriteRepository> _customerWriteRepository = new();
    private readonly Mock<ICustomerRefreshTokenWriteRepository> _customerRefreshTokenWriteRepository = new();
    private readonly Mock<IJwtTokenService> _jwtTokenService = new();
    private readonly Mock<IRefreshTokenGenerator> _refreshTokenGenerator = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly RefreshCustomerTokenCommandHandler _handler;

    public RefreshCustomerTokenCommandHandlerTests()
    {
        _handler = new RefreshCustomerTokenCommandHandler(
            _customerWriteRepository.Object,
            _customerRefreshTokenWriteRepository.Object,
            _jwtTokenService.Object,
            _refreshTokenGenerator.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<RefreshCustomerTokenCommandHandler>>());
    }

    private static Customer CreateCustomer() =>
        Customer.Create("Mario", "Rossi", "mario.rossi@email.it", "3331234567", "hashed-password");

    private static CustomerRefreshToken CreateActiveToken(Guid customerId) =>
        CustomerRefreshToken.Create(customerId, CustomerRefreshToken.HashToken("raw-refresh-token"), DateTime.UtcNow.AddDays(7));

    [Fact]
    public async Task Handle_ValidActiveToken_ReturnsNewAccessAndRefreshToken()
    {
        var customer = CreateCustomer();
        var existingToken = CreateActiveToken(customer.Id);
        var accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);

        _customerRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(CustomerRefreshToken.HashToken("raw-refresh-token"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingToken);
        _customerWriteRepository
            .Setup(r => r.GetByIdAsync(customer.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);
        _jwtTokenService
            .Setup(s => s.GenerateCustomerAccessToken(customer.Id, customer.Email))
            .Returns(new AccessToken("new-access-token", accessTokenExpiresAt));
        _refreshTokenGenerator.Setup(g => g.GenerateToken()).Returns("new-raw-refresh-token");

        var result = await _handler.Handle(new RefreshCustomerTokenCommand("raw-refresh-token"), CancellationToken.None);

        Assert.Equal("new-access-token", result.AccessToken);
        Assert.Equal("new-raw-refresh-token", result.RefreshToken);
    }

    [Fact]
    public async Task Handle_ValidActiveToken_RevokesThePresentedToken()
    {
        var customer = CreateCustomer();
        var existingToken = CreateActiveToken(customer.Id);

        _customerRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingToken);
        _customerWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);
        _jwtTokenService
            .Setup(s => s.GenerateCustomerAccessToken(It.IsAny<Guid>(), It.IsAny<string>()))
            .Returns(new AccessToken("new-access-token", DateTime.UtcNow.AddMinutes(15)));
        _refreshTokenGenerator.Setup(g => g.GenerateToken()).Returns("new-raw-refresh-token");

        await _handler.Handle(new RefreshCustomerTokenCommand("raw-refresh-token"), CancellationToken.None);

        Assert.False(existingToken.IsActive);
        _customerRefreshTokenWriteRepository.Verify(r => r.UpdateAsync(existingToken, It.IsAny<CancellationToken>()), Times.Once);
        _customerRefreshTokenWriteRepository.Verify(r => r.AddAsync(It.IsAny<CustomerRefreshToken>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownToken_ThrowsUnauthorizedException()
    {
        _customerRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerRefreshToken?)null);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new RefreshCustomerTokenCommand("unknown-token"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_DeletedCustomer_ThrowsUnauthorizedException()
    {
        var customer = CreateCustomer();
        customer.Delete();
        var existingToken = CreateActiveToken(customer.Id);

        _customerRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingToken);
        _customerWriteRepository
            .Setup(r => r.GetByIdAsync(customer.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new RefreshCustomerTokenCommand("raw-refresh-token"), CancellationToken.None));
    }
}
