using BookingSystem.Application.Common;
using BookingSystem.Application.CustomerRefreshTokens.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Auth.Commands.LogoutCustomer;

public class LogoutCustomerCommandHandler : IRequestHandler<LogoutCustomerCommand>
{
    private readonly ICustomerRefreshTokenWriteRepository _customerRefreshTokenWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<LogoutCustomerCommandHandler> _logger;

    public LogoutCustomerCommandHandler(
        ICustomerRefreshTokenWriteRepository customerRefreshTokenWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<LogoutCustomerCommandHandler> logger
    )
    {
        _customerRefreshTokenWriteRepository = customerRefreshTokenWriteRepository ?? throw new ArgumentNullException(nameof(customerRefreshTokenWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // Idempotent on purpose: logout only invalidates the current session, so
    // a token that's missing, already revoked or expired is not an error
    // here — the end state the caller wants (no
    // longer logged in with this token) is already true.
    public async Task Handle(LogoutCustomerCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = CustomerRefreshToken.HashToken(request.RefreshToken);
        var existingToken = await _customerRefreshTokenWriteRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        if(existingToken is null || !existingToken.IsActive)
            return;

        existingToken.Revoke();
        await _customerRefreshTokenWriteRepository.UpdateAsync(existingToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Customer {CustomerId} logged out.", existingToken.CustomerId);
    }
}
