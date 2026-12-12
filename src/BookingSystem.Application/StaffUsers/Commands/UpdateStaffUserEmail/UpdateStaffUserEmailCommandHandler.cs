using BookingSystem.Application.Common;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.StaffUsers.Commands.UpdateStaffUserEmail;

public class UpdateStaffUserEmailCommandHandler : IRequestHandler<UpdateStaffUserEmailCommand>
{
    private readonly IStaffUserWriteRepository _staffUserWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateStaffUserEmailCommandHandler> _logger;

    public UpdateStaffUserEmailCommandHandler(
        IStaffUserWriteRepository staffUserWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateStaffUserEmailCommandHandler> logger
    )
    {
        _staffUserWriteRepository = staffUserWriteRepository ?? throw new ArgumentNullException(nameof(staffUserWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(UpdateStaffUserEmailCommand request, CancellationToken cancellationToken)
    {
        var staffUser = await _staffUserWriteRepository.GetByIdAsync(request.StaffUserId, cancellationToken);
        if(staffUser is null)
        {
            _logger.LogWarning("StaffUser with Id {StaffUserId} not found.", request.StaffUserId);
            throw new NotFoundException($"StaffUser with {request.StaffUserId} not found.");
        }

        staffUser.UpdateEmail(request.Email);
        await _staffUserWriteRepository.UpdateAsync(staffUser, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("StaffUser {StaffUserId} updated successfully.", staffUser.Id);
    }
}
