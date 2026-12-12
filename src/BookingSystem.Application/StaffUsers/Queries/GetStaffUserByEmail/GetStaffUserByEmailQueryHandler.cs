using BookingSystem.Application.StaffUsers.ReadModels;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.StaffUsers.Queries.GetStaffUserByEmail;

public class GetStaffUserByEmailQueryHandler : IRequestHandler<GetStaffUserByEmailQuery, StaffUserReadModel>
{
    private readonly IStaffUserReadRepository _staffUserReadRepository;

    public GetStaffUserByEmailQueryHandler(IStaffUserReadRepository staffUserReadRepository)
    {
        _staffUserReadRepository = staffUserReadRepository ?? throw new ArgumentNullException(nameof(staffUserReadRepository));
    }

    public async Task<StaffUserReadModel> Handle(GetStaffUserByEmailQuery request, CancellationToken cancellationToken)
    {
        var staffUser = await _staffUserReadRepository.GetByEmailAsync(request.Email, cancellationToken);
        if(staffUser is null)
        {
            throw new NotFoundException($"StaffUser with email {request.Email} not found.");
        }
        return staffUser;
    }
}
