using BookingSystem.Application.Auth.Commands.RefreshStaffToken;
using BookingSystem.Application.Common;
using BookingSystem.Application.StaffRefreshTokens.Repositories;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Auth;

public class RefreshStaffTokenCommandHandlerTests
{
    private readonly Mock<IStaffUserWriteRepository> _staffUserWriteRepository = new();
    private readonly Mock<IStaffRefreshTokenWriteRepository> _staffRefreshTokenWriteRepository = new();
    private readonly Mock<IJwtTokenService> _jwtTokenService = new();
    private readonly Mock<IRefreshTokenGenerator> _refreshTokenGenerator = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly RefreshStaffTokenCommandHandler _handler;

    public RefreshStaffTokenCommandHandlerTests()
    {
        _handler = new RefreshStaffTokenCommandHandler(
            _staffUserWriteRepository.Object,
            _staffRefreshTokenWriteRepository.Object,
            _jwtTokenService.Object,
            _refreshTokenGenerator.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<RefreshStaffTokenCommandHandler>>());
    }

    private static StaffUser CreateStaffUser() => StaffUser.Create("owner@studiorossi.it", "hashed-password");

    private static StaffRefreshToken CreateActiveToken(Guid staffUserId) =>
        StaffRefreshToken.Create(staffUserId, StaffRefreshToken.HashToken("raw-refresh-token"), DateTime.UtcNow.AddDays(7));

    [Fact]
    public async Task Handle_ValidActiveToken_ReturnsNewAccessAndRefreshToken()
    {
        var staffUser = CreateStaffUser();
        var existingToken = CreateActiveToken(staffUser.Id);
        var accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);

        _staffRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(StaffRefreshToken.HashToken("raw-refresh-token"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingToken);
        _staffUserWriteRepository
            .Setup(r => r.GetByIdAsync(staffUser.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);
        _jwtTokenService
            .Setup(s => s.GenerateStaffAccessToken(staffUser.Id, staffUser.Email, StaffRole.Owner))
            .Returns(new AccessToken("new-access-token", accessTokenExpiresAt));
        _refreshTokenGenerator.Setup(g => g.GenerateToken()).Returns("new-raw-refresh-token");

        var result = await _handler.Handle(new RefreshStaffTokenCommand("raw-refresh-token"), CancellationToken.None);

        Assert.Equal("new-access-token", result.AccessToken);
        Assert.Equal("new-raw-refresh-token", result.RefreshToken);
    }

    [Fact]
    public async Task Handle_ValidActiveToken_RevokesThePresentedToken()
    {
        var staffUser = CreateStaffUser();
        var existingToken = CreateActiveToken(staffUser.Id);

        _staffRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingToken);
        _staffUserWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);
        _jwtTokenService
            .Setup(s => s.GenerateStaffAccessToken(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<StaffRole>()))
            .Returns(new AccessToken("new-access-token", DateTime.UtcNow.AddMinutes(15)));
        _refreshTokenGenerator.Setup(g => g.GenerateToken()).Returns("new-raw-refresh-token");

        await _handler.Handle(new RefreshStaffTokenCommand("raw-refresh-token"), CancellationToken.None);

        Assert.False(existingToken.IsActive);
        _staffRefreshTokenWriteRepository.Verify(r => r.UpdateAsync(existingToken, It.IsAny<CancellationToken>()), Times.Once);
        _staffRefreshTokenWriteRepository.Verify(r => r.AddAsync(It.IsAny<StaffRefreshToken>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownToken_ThrowsUnauthorizedException()
    {
        _staffRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffRefreshToken?)null);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new RefreshStaffTokenCommand("unknown-token"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RevokedToken_ThrowsUnauthorizedException()
    {
        var existingToken = CreateActiveToken(Guid.NewGuid());
        existingToken.Revoke();

        _staffRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingToken);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new RefreshStaffTokenCommand("raw-refresh-token"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_StaffUserNoLongerExists_ThrowsUnauthorizedException()
    {
        var existingToken = CreateActiveToken(Guid.NewGuid());

        _staffRefreshTokenWriteRepository
            .Setup(r => r.GetByTokenHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingToken);
        _staffUserWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffUser?)null);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new RefreshStaffTokenCommand("raw-refresh-token"), CancellationToken.None));
    }
}
