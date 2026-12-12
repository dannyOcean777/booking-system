using BookingSystem.Application.Common;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.StaffUsers.Commands.UpdateStaffUserPassword;

public class UpdateStaffUserPasswordCommandHandler : IRequestHandler<UpdateStaffUserPasswordCommand>
{
    private readonly IStaffUserWriteRepository _staffUserWriteRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateStaffUserPasswordCommandHandler> _logger;

    public UpdateStaffUserPasswordCommandHandler(
        IStaffUserWriteRepository staffUserWriteRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork,
        ILogger<UpdateStaffUserPasswordCommandHandler> logger
    )
    {
        _staffUserWriteRepository = staffUserWriteRepository ?? throw new ArgumentNullException(nameof(staffUserWriteRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(UpdateStaffUserPasswordCommand request, CancellationToken cancellationToken)
    {
        var staffUser = await _staffUserWriteRepository.GetByIdAsync(request.StaffUserId, cancellationToken);
        if(staffUser is null)
        {
            _logger.LogWarning("StaffUser with Id {StaffUserId} not found.", request.StaffUserId);
            throw new NotFoundException($"StaffUser with {request.StaffUserId} not found.");
        }

        if(!_passwordHasher.Verify(request.CurrentPassword, staffUser.PasswordHash)){
            _logger.LogWarning("Impossible to change password.");
            throw new UnauthorizedAccessException("Impossible to change password.");
        }

        var newPasswordHashed = _passwordHasher.Hash(request.NewPassword);
        staffUser.UpdatePassword(newPasswordHashed);
        await _staffUserWriteRepository.UpdateAsync(staffUser, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Password updated for StaffUser Id {StaffUserId}.", request.StaffUserId);

    }
}
