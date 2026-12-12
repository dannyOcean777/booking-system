using BookingSystem.Application.Common;
using BookingSystem.Application.StaffRefreshTokens.Repositories;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Auth.Commands.LoginStaffUser;

public class LoginStaffUserCommandHandler : IRequestHandler<LoginStaffUserCommand, AuthResult>
{
    // The access token's own lifetime lives next to where it's actually
    // minted (Infrastructure's JwtTokenService).
    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(7);

    private readonly IStaffUserWriteRepository _staffUserWriteRepository;
    private readonly IStaffRefreshTokenWriteRepository _staffRefreshTokenWriteRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenGenerator _refreshTokenGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<LoginStaffUserCommandHandler> _logger;

    public LoginStaffUserCommandHandler(
        IStaffUserWriteRepository staffUserWriteRepository,
        IStaffRefreshTokenWriteRepository staffRefreshTokenWriteRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IRefreshTokenGenerator refreshTokenGenerator,
        IUnitOfWork unitOfWork,
        ILogger<LoginStaffUserCommandHandler> logger
    )
    {
        _staffUserWriteRepository = staffUserWriteRepository ?? throw new ArgumentNullException(nameof(staffUserWriteRepository));
        _staffRefreshTokenWriteRepository = staffRefreshTokenWriteRepository ?? throw new ArgumentNullException(nameof(staffRefreshTokenWriteRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _jwtTokenService = jwtTokenService ?? throw new ArgumentNullException(nameof(jwtTokenService));
        _refreshTokenGenerator = refreshTokenGenerator ?? throw new ArgumentNullException(nameof(refreshTokenGenerator));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<AuthResult> Handle(LoginStaffUserCommand request, CancellationToken cancellationToken)
    {
        var staffUser = await _staffUserWriteRepository.GetByEmailAsync(request.Email, cancellationToken);

        // Same generic message whether the email doesn't exist or the password is
        // wrong: distinguishing the two in the response would let an attacker
        // enumerate valid emails.
        if(staffUser is null || !_passwordHasher.Verify(request.Password, staffUser.PasswordHash))
        {
            _logger.LogWarning("Failed backoffice login attempt for email {Email}.", request.Email);
            throw new UnauthorizedException("Invalid email or password.");
        }

        var accessToken = _jwtTokenService.GenerateStaffAccessToken(staffUser.Id, staffUser.Email, staffUser.Role);
        var rawRefreshToken = _refreshTokenGenerator.GenerateToken();
        var refreshTokenExpiresAt = DateTime.UtcNow.Add(RefreshTokenLifetime);

        var refreshToken = StaffRefreshToken.Create(
            staffUser.Id,
            StaffRefreshToken.HashToken(rawRefreshToken),
            refreshTokenExpiresAt);
        await _staffRefreshTokenWriteRepository.AddAsync(refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("StaffUser {StaffUserId} logged in successfully.", staffUser.Id);

        return new AuthResult(accessToken.Token, accessToken.ExpiresAt, rawRefreshToken, refreshTokenExpiresAt);
    }
}
