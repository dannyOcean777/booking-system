using BookingSystem.Application.Common;
using BookingSystem.Application.StaffRefreshTokens.Repositories;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Auth.Commands.RefreshStaffToken;

public class RefreshStaffTokenCommandHandler : IRequestHandler<RefreshStaffTokenCommand, AuthResult>
{
    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(7);

    private readonly IStaffUserWriteRepository _staffUserWriteRepository;
    private readonly IStaffRefreshTokenWriteRepository _staffRefreshTokenWriteRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenGenerator _refreshTokenGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RefreshStaffTokenCommandHandler> _logger;

    public RefreshStaffTokenCommandHandler(
        IStaffUserWriteRepository staffUserWriteRepository,
        IStaffRefreshTokenWriteRepository staffRefreshTokenWriteRepository,
        IJwtTokenService jwtTokenService,
        IRefreshTokenGenerator refreshTokenGenerator,
        IUnitOfWork unitOfWork,
        ILogger<RefreshStaffTokenCommandHandler> logger
    )
    {
        _staffUserWriteRepository = staffUserWriteRepository ?? throw new ArgumentNullException(nameof(staffUserWriteRepository));
        _staffRefreshTokenWriteRepository = staffRefreshTokenWriteRepository ?? throw new ArgumentNullException(nameof(staffRefreshTokenWriteRepository));
        _jwtTokenService = jwtTokenService ?? throw new ArgumentNullException(nameof(jwtTokenService));
        _refreshTokenGenerator = refreshTokenGenerator ?? throw new ArgumentNullException(nameof(refreshTokenGenerator));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<AuthResult> Handle(RefreshStaffTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = StaffRefreshToken.HashToken(request.RefreshToken);
        var existingToken = await _staffRefreshTokenWriteRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        if(existingToken is null || !existingToken.IsActive)
        {
            _logger.LogWarning("Refresh attempted with an invalid, expired or revoked staff refresh token.");
            throw new UnauthorizedException("Invalid or expired refresh token.");
        }

        var staffUser = await _staffUserWriteRepository.GetByIdAsync(existingToken.StaffUserId, cancellationToken);
        if(staffUser is null)
        {
            _logger.LogWarning("Refresh token {RefreshTokenId} references a StaffUser that no longer exists.", existingToken.Id);
            throw new UnauthorizedException("Invalid or expired refresh token.");
        }

        // Rotation: the presented token is burned, a brand new one takes its
        // place — see StaffRefreshToken doc comment for why.
        existingToken.Revoke();
        await _staffRefreshTokenWriteRepository.UpdateAsync(existingToken, cancellationToken);

        var accessToken = _jwtTokenService.GenerateStaffAccessToken(staffUser.Id, staffUser.Email, staffUser.Role);
        var rawRefreshToken = _refreshTokenGenerator.GenerateToken();
        var refreshTokenExpiresAt = DateTime.UtcNow.Add(RefreshTokenLifetime);

        var newRefreshToken = StaffRefreshToken.Create(
            staffUser.Id,
            StaffRefreshToken.HashToken(rawRefreshToken),
            refreshTokenExpiresAt);
        await _staffRefreshTokenWriteRepository.AddAsync(newRefreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Refresh token rotated for StaffUser {StaffUserId}.", staffUser.Id);

        return new AuthResult(accessToken.Token, accessToken.ExpiresAt, rawRefreshToken, refreshTokenExpiresAt);
    }
}
