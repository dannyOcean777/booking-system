using BookingSystem.Application.Common;
using BookingSystem.Application.CustomerRefreshTokens.Repositories;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Auth.Commands.RefreshCustomerToken;

public class RefreshCustomerTokenCommandHandler : IRequestHandler<RefreshCustomerTokenCommand, AuthResult>
{
    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(7);

    private readonly ICustomerWriteRepository _customerWriteRepository;
    private readonly ICustomerRefreshTokenWriteRepository _customerRefreshTokenWriteRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenGenerator _refreshTokenGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RefreshCustomerTokenCommandHandler> _logger;

    public RefreshCustomerTokenCommandHandler(
        ICustomerWriteRepository customerWriteRepository,
        ICustomerRefreshTokenWriteRepository customerRefreshTokenWriteRepository,
        IJwtTokenService jwtTokenService,
        IRefreshTokenGenerator refreshTokenGenerator,
        IUnitOfWork unitOfWork,
        ILogger<RefreshCustomerTokenCommandHandler> logger
    )
    {
        _customerWriteRepository = customerWriteRepository ?? throw new ArgumentNullException(nameof(customerWriteRepository));
        _customerRefreshTokenWriteRepository = customerRefreshTokenWriteRepository ?? throw new ArgumentNullException(nameof(customerRefreshTokenWriteRepository));
        _jwtTokenService = jwtTokenService ?? throw new ArgumentNullException(nameof(jwtTokenService));
        _refreshTokenGenerator = refreshTokenGenerator ?? throw new ArgumentNullException(nameof(refreshTokenGenerator));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<AuthResult> Handle(RefreshCustomerTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = CustomerRefreshToken.HashToken(request.RefreshToken);
        var existingToken = await _customerRefreshTokenWriteRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        if(existingToken is null || !existingToken.IsActive)
        {
            _logger.LogWarning("Refresh attempted with an invalid, expired or revoked customer refresh token.");
            throw new UnauthorizedException("Invalid or expired refresh token.");
        }

        var customer = await _customerWriteRepository.GetByIdAsync(existingToken.CustomerId, cancellationToken);
        if(customer is null || customer.DeletedAt is not null)
        {
            _logger.LogWarning("Refresh token {RefreshTokenId} references a Customer that no longer exists or was deleted.", existingToken.Id);
            throw new UnauthorizedException("Invalid or expired refresh token.");
        }

        // Rotation: the presented token is burned, a brand new one takes its
        // place — see CustomerRefreshToken doc comment for why.
        existingToken.Revoke();
        await _customerRefreshTokenWriteRepository.UpdateAsync(existingToken, cancellationToken);

        var accessToken = _jwtTokenService.GenerateCustomerAccessToken(customer.Id, customer.Email);
        var rawRefreshToken = _refreshTokenGenerator.GenerateToken();
        var refreshTokenExpiresAt = DateTime.UtcNow.Add(RefreshTokenLifetime);

        var newRefreshToken = CustomerRefreshToken.Create(
            customer.Id,
            CustomerRefreshToken.HashToken(rawRefreshToken),
            refreshTokenExpiresAt);
        await _customerRefreshTokenWriteRepository.AddAsync(newRefreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Refresh token rotated for Customer {CustomerId}.", customer.Id);

        return new AuthResult(accessToken.Token, accessToken.ExpiresAt, rawRefreshToken, refreshTokenExpiresAt);
    }
}
