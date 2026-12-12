using BookingSystem.Application.Common;
using BookingSystem.Application.StaffRefreshTokens.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Auth.Commands.LogoutStaff;

public class LogoutStaffCommandHandler : IRequestHandler<LogoutStaffCommand>
{
    private readonly IStaffRefreshTokenWriteRepository _staffRefreshTokenWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<LogoutStaffCommandHandler> _logger;

    public LogoutStaffCommandHandler(
        IStaffRefreshTokenWriteRepository staffRefreshTokenWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<LogoutStaffCommandHandler> logger
    )
    {
        _staffRefreshTokenWriteRepository = staffRefreshTokenWriteRepository ?? throw new ArgumentNullException(nameof(staffRefreshTokenWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // Idempotent on purpose: logout only invalidates the current session, so
    // a token that's missing, already revoked or expired is not an error
    // here — the end state the caller wants (no
    // longer logged in with this token) is already true.
    public async Task Handle(LogoutStaffCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = StaffRefreshToken.HashToken(request.RefreshToken);
        var existingToken = await _staffRefreshTokenWriteRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        if(existingToken is null || !existingToken.IsActive)
            return;

        existingToken.Revoke();
        await _staffRefreshTokenWriteRepository.UpdateAsync(existingToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("StaffUser {StaffUserId} logged out.", existingToken.StaffUserId);
    }
}
