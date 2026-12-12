using BookingSystem.Application.Auth.Commands.LogoutCustomer;
using BookingSystem.Application.Common;
using BookingSystem.Application.CustomerRefreshTokens.Repositories;
using BookingSystem.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Auth;

public class LogoutCustomerCommandHandlerTests
{
    private readonly Mock<ICustomerRefreshTokenWriteRepository> _customerRefreshTokenWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly LogoutCustomerCommandHandler _handler;

    public LogoutCustomerCommandHandlerTests()
    {
        _handler = new LogoutCustomerCommandHandler(
            _customerRefreshTokenWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<LogoutCustomerCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ActiveToken_RevokesIt()
    {
        var token = CustomerRefreshToken.Create(Guid.NewGuid(), CustomerRefreshToken.HashToken("raw-refresh-token"), DateTime.UtcNow.AddDays(7));

        _customerRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(CustomerRefreshToken.HashToken("raw-refresh-token"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(token);

        await _handler.Handle(new LogoutCustomerCommand("raw-refresh-token"), CancellationToken.None);

        Assert.False(token.IsActive);
        _customerRefreshTokenWriteRepository.Verify(r => r.UpdateAsync(token, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownToken_DoesNotThrow()
    {
        _customerRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerRefreshToken?)null);

        await _handler.Handle(new LogoutCustomerCommand("unknown-token"), CancellationToken.None);

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
