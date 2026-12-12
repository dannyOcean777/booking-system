using BookingSystem.Application.Auth.Commands.LoginCustomer;
using BookingSystem.Application.Common;
using BookingSystem.Application.CustomerRefreshTokens.Repositories;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Auth;

public class LoginCustomerCommandHandlerTests
{
    private readonly Mock<ICustomerWriteRepository> _customerWriteRepository = new();
    private readonly Mock<ICustomerRefreshTokenWriteRepository> _customerRefreshTokenWriteRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtTokenService> _jwtTokenService = new();
    private readonly Mock<IRefreshTokenGenerator> _refreshTokenGenerator = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly LoginCustomerCommandHandler _handler;

    public LoginCustomerCommandHandlerTests()
    {
        _handler = new LoginCustomerCommandHandler(
            _customerWriteRepository.Object,
            _customerRefreshTokenWriteRepository.Object,
            _passwordHasher.Object,
            _jwtTokenService.Object,
            _refreshTokenGenerator.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<LoginCustomerCommandHandler>>());
    }

    private static Customer CreateCustomer() =>
        Customer.Create("Mario", "Rossi", "mario.rossi@email.it", "3331234567", "hashed-password");

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsAccessAndRefreshToken()
    {
        var customer = CreateCustomer();
        var accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);

        _customerWriteRepository
            .Setup(r => r.GetByEmailAsync(customer.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);
        _passwordHasher.Setup(h => h.Verify("plain-password", customer.PasswordHash)).Returns(true);
        _jwtTokenService
            .Setup(s => s.GenerateCustomerAccessToken(customer.Id, customer.Email))
            .Returns(new AccessToken("access-token", accessTokenExpiresAt));
        _refreshTokenGenerator.Setup(g => g.GenerateToken()).Returns("raw-refresh-token");

        var result = await _handler.Handle(
            new LoginCustomerCommand(customer.Email, "plain-password"),
            CancellationToken.None);

        Assert.Equal("access-token", result.AccessToken);
        Assert.Equal(accessTokenExpiresAt, result.AccessTokenExpiresAt);
        Assert.Equal("raw-refresh-token", result.RefreshToken);
    }

    [Fact]
    public async Task Handle_UnknownEmail_ThrowsUnauthorizedException()
    {
        _customerWriteRepository
            .Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new LoginCustomerCommand("unknown@email.it", "plain-password"), CancellationToken.None));

        _customerRefreshTokenWriteRepository.Verify(r => r.AddAsync(It.IsAny<CustomerRefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WrongPassword_ThrowsUnauthorizedException()
    {
        var customer = CreateCustomer();

        _customerWriteRepository
            .Setup(r => r.GetByEmailAsync(customer.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);
        _passwordHasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new LoginCustomerCommand(customer.Email, "wrong-password"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_DeletedCustomer_ThrowsUnauthorizedException()
    {
        var customer = CreateCustomer();
        customer.Delete();

        _customerWriteRepository
            .Setup(r => r.GetByEmailAsync(customer.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);
        _passwordHasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new LoginCustomerCommand(customer.Email, "plain-password"), CancellationToken.None));
    }
}
