using BookingSystem.Application.StaffUsers.ReadModels;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.StaffUsers.Queries.GetStaffUserByEmail;

public record GetStaffUserByEmailQuery(string Email) : IRequest<StaffUserReadModel>;
