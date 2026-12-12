using BookingSystem.Application.Common;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.StaffUsers.Commands.CreateStaffUser;

public class CreateStaffUserCommandHandler : IRequestHandler<CreateStaffUserCommand, Guid>
{
    private readonly IStaffUserWriteRepository _staffUserWriteRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateStaffUserCommandHandler> _logger;

    public CreateStaffUserCommandHandler(
        IStaffUserWriteRepository staffUserWriteRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork,
        ILogger<CreateStaffUserCommandHandler> logger
    )
    {
        _staffUserWriteRepository = staffUserWriteRepository ?? throw new ArgumentNullException(nameof(staffUserWriteRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Guid> Handle(CreateStaffUserCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _staffUserWriteRepository.GetSingleAsync(cancellationToken);
        if(existingUser is not null)
        {
            _logger.LogWarning("A StaffUser already exists; only one is allowed.");
            throw new ConflictException("A StaffUser already exists.");
        }

        var hashedPassword = _passwordHasher.Hash(request.Password);
        var staffUser = StaffUser.Create(
            request.Email,
            hashedPassword
        );
        await _staffUserWriteRepository.AddAsync(staffUser, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("StaffUser with Id {StaffUserId} created successfully.", staffUser.Id);

        return staffUser.Id;
    }
}
