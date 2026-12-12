using BookingSystem.Application.Auth.Commands.LoginStaffUser;
using BookingSystem.Application.Common;
using BookingSystem.Application.StaffRefreshTokens.Repositories;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Auth;

public class LoginStaffUserCommandHandlerTests
{
    private readonly Mock<IStaffUserWriteRepository> _staffUserWriteRepository = new();
    private readonly Mock<IStaffRefreshTokenWriteRepository> _staffRefreshTokenWriteRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtTokenService> _jwtTokenService = new();
    private readonly Mock<IRefreshTokenGenerator> _refreshTokenGenerator = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly LoginStaffUserCommandHandler _handler;

    public LoginStaffUserCommandHandlerTests()
    {
        _handler = new LoginStaffUserCommandHandler(
            _staffUserWriteRepository.Object,
            _staffRefreshTokenWriteRepository.Object,
            _passwordHasher.Object,
            _jwtTokenService.Object,
            _refreshTokenGenerator.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<LoginStaffUserCommandHandler>>());
    }

    private static StaffUser CreateStaffUser() => StaffUser.Create("owner@studiorossi.it", "hashed-password");

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsAccessAndRefreshToken()
    {
        var staffUser = CreateStaffUser();
        var accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);

        _staffUserWriteRepository
            .Setup(r => r.GetByEmailAsync(staffUser.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);
        _passwordHasher.Setup(h => h.Verify("plain-password", staffUser.PasswordHash)).Returns(true);
        _jwtTokenService
            .Setup(s => s.GenerateStaffAccessToken(staffUser.Id, staffUser.Email, StaffRole.Owner))
            .Returns(new AccessToken("access-token", accessTokenExpiresAt));
        _refreshTokenGenerator.Setup(g => g.GenerateToken()).Returns("raw-refresh-token");

        var result = await _handler.Handle(
            new LoginStaffUserCommand(staffUser.Email, "plain-password"),
            CancellationToken.None);

        Assert.Equal("access-token", result.AccessToken);
        Assert.Equal(accessTokenExpiresAt, result.AccessTokenExpiresAt);
        Assert.Equal("raw-refresh-token", result.RefreshToken);
    }

    [Fact]
    public async Task Handle_ValidCredentials_PersistsHashedRefreshToken()
    {
        var staffUser = CreateStaffUser();

        _staffUserWriteRepository
            .Setup(r => r.GetByEmailAsync(staffUser.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);
        _passwordHasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);
        _jwtTokenService
            .Setup(s => s.GenerateStaffAccessToken(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<StaffRole>()))
            .Returns(new AccessToken("access-token", DateTime.UtcNow.AddMinutes(15)));
        _refreshTokenGenerator.Setup(g => g.GenerateToken()).Returns("raw-refresh-token");

        StaffRefreshToken? added = null;
        _staffRefreshTokenWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<StaffRefreshToken>(), It.IsAny<CancellationToken>()))
            .Callback<StaffRefreshToken, CancellationToken>((token, _) => added = token)
            .ReturnsAsync(Guid.NewGuid());

        await _handler.Handle(new LoginStaffUserCommand(staffUser.Email, "plain-password"), CancellationToken.None);

        Assert.NotNull(added);
        Assert.Equal(staffUser.Id, added!.StaffUserId);
        Assert.Equal(StaffRefreshToken.HashToken("raw-refresh-token"), added.TokenHash);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownEmail_ThrowsUnauthorizedException()
    {
        _staffUserWriteRepository
            .Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffUser?)null);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new LoginStaffUserCommand("unknown@studiorossi.it", "plain-password"), CancellationToken.None));

        _staffRefreshTokenWriteRepository.Verify(r => r.AddAsync(It.IsAny<StaffRefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WrongPassword_ThrowsUnauthorizedException()
    {
        var staffUser = CreateStaffUser();

        _staffUserWriteRepository
            .Setup(r => r.GetByEmailAsync(staffUser.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);
        _passwordHasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new LoginStaffUserCommand(staffUser.Email, "wrong-password"), CancellationToken.None));

        _staffRefreshTokenWriteRepository.Verify(r => r.AddAsync(It.IsAny<StaffRefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
