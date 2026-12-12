using BookingSystem.Application.StaffUsers.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.StaffUsers.Queries.GetStaffUserById;

public record GetStaffUserByIdQuery(Guid StaffUserId) : IRequest<StaffUserReadModel>;
