using BookingSystem.Application.Common;
using BookingSystem.Application.CustomerRefreshTokens.Repositories;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Auth.Commands.LoginCustomer;

public class LoginCustomerCommandHandler : IRequestHandler<LoginCustomerCommand, AuthResult>
{
    // The access token's own lifetime lives next to where it's actually
    // minted (Infrastructure's JwtTokenService).
    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(7);

    private readonly ICustomerWriteRepository _customerWriteRepository;
    private readonly ICustomerRefreshTokenWriteRepository _customerRefreshTokenWriteRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenGenerator _refreshTokenGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<LoginCustomerCommandHandler> _logger;

    public LoginCustomerCommandHandler(
        ICustomerWriteRepository customerWriteRepository,
        ICustomerRefreshTokenWriteRepository customerRefreshTokenWriteRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IRefreshTokenGenerator refreshTokenGenerator,
        IUnitOfWork unitOfWork,
        ILogger<LoginCustomerCommandHandler> logger
    )
    {
        _customerWriteRepository = customerWriteRepository ?? throw new ArgumentNullException(nameof(customerWriteRepository));
        _customerRefreshTokenWriteRepository = customerRefreshTokenWriteRepository ?? throw new ArgumentNullException(nameof(customerRefreshTokenWriteRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _jwtTokenService = jwtTokenService ?? throw new ArgumentNullException(nameof(jwtTokenService));
        _refreshTokenGenerator = refreshTokenGenerator ?? throw new ArgumentNullException(nameof(refreshTokenGenerator));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<AuthResult> Handle(LoginCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerWriteRepository.GetByEmailAsync(request.Email, cancellationToken);

        // Same generic message for "doesn't exist", "wrong password" and
        // "deleted account": distinguishing them would let an attacker
        // enumerate valid/active emails.
        if(customer is null || customer.DeletedAt is not null ||
           !_passwordHasher.Verify(request.Password, customer.PasswordHash))
        {
            _logger.LogWarning("Failed public login attempt for email {Email}.", request.Email);
            throw new UnauthorizedException("Invalid email or password.");
        }

        var accessToken = _jwtTokenService.GenerateCustomerAccessToken(customer.Id, customer.Email);
        var rawRefreshToken = _refreshTokenGenerator.GenerateToken();
        var refreshTokenExpiresAt = DateTime.UtcNow.Add(RefreshTokenLifetime);

        var refreshToken = CustomerRefreshToken.Create(
            customer.Id,
            CustomerRefreshToken.HashToken(rawRefreshToken),
            refreshTokenExpiresAt);
        await _customerRefreshTokenWriteRepository.AddAsync(refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Customer {CustomerId} logged in successfully.", customer.Id);

        return new AuthResult(accessToken.Token, accessToken.ExpiresAt, rawRefreshToken, refreshTokenExpiresAt);
    }
}
