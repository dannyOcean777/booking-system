using BookingSystem.Application.StaffUsers.ReadModels;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.StaffUsers.Queries.GetStaffUserById;

public class GetStaffUserByIdQueryHandler : IRequestHandler<GetStaffUserByIdQuery, StaffUserReadModel>
{
    private readonly IStaffUserReadRepository _staffUserReadRepository;

    public GetStaffUserByIdQueryHandler(IStaffUserReadRepository staffUserReadRepository)
    {
        _staffUserReadRepository = staffUserReadRepository ?? throw new ArgumentNullException(nameof(staffUserReadRepository));
    }

    public async Task<StaffUserReadModel> Handle(GetStaffUserByIdQuery request, CancellationToken cancellationToken)
    {
        var staffUser = await _staffUserReadRepository.GetByIdAsync(request.StaffUserId, cancellationToken);
        if(staffUser is null)
        {
            throw new NotFoundException($"StaffUser with Id {request.StaffUserId} not found.");
        }
        return staffUser;
    }
}
