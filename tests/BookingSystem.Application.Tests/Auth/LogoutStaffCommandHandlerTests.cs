using BookingSystem.Application.Auth.Commands.LogoutStaff;
using BookingSystem.Application.Common;
using BookingSystem.Application.StaffRefreshTokens.Repositories;
using BookingSystem.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Auth;

public class LogoutStaffCommandHandlerTests
{
    private readonly Mock<IStaffRefreshTokenWriteRepository> _staffRefreshTokenWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly LogoutStaffCommandHandler _handler;

    public LogoutStaffCommandHandlerTests()
    {
        _handler = new LogoutStaffCommandHandler(
            _staffRefreshTokenWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<LogoutStaffCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ActiveToken_RevokesIt()
    {
        var token = StaffRefreshToken.Create(Guid.NewGuid(), StaffRefreshToken.HashToken("raw-refresh-token"), DateTime.UtcNow.AddDays(7));

        _staffRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(StaffRefreshToken.HashToken("raw-refresh-token"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(token);

        await _handler.Handle(new LogoutStaffCommand("raw-refresh-token"), CancellationToken.None);

        Assert.False(token.IsActive);
        _staffRefreshTokenWriteRepository.Verify(r => r.UpdateAsync(token, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownToken_DoesNotThrow()
    {
        _staffRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffRefreshToken?)null);

        await _handler.Handle(new LogoutStaffCommand("unknown-token"), CancellationToken.None);

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_AlreadyRevokedToken_DoesNotThrowOrSave()
    {
        var token = StaffRefreshToken.Create(Guid.NewGuid(), StaffRefreshToken.HashToken("raw-refresh-token"), DateTime.UtcNow.AddDays(7));
        token.Revoke();

        _staffRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(token);

        await _handler.Handle(new LogoutStaffCommand("raw-refresh-token"), CancellationToken.None);

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
