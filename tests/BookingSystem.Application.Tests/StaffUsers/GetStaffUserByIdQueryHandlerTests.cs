using BookingSystem.Application.StaffUsers.Queries.GetStaffUserById;
using BookingSystem.Application.StaffUsers.ReadModels;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Exceptions;
using Moq;

namespace BookingSystem.Application.Tests.StaffUsers;

public class GetStaffUserByIdQueryHandlerTests
{
    private readonly Mock<IStaffUserReadRepository> _staffUserReadRepository = new();
    private readonly GetStaffUserByIdQueryHandler _handler;

    public GetStaffUserByIdQueryHandlerTests()
    {
        _handler = new GetStaffUserByIdQueryHandler(_staffUserReadRepository.Object);
    }

    [Fact]
    public async Task Handle_ExistingStaffUser_ReturnsReadModel()
    {
        var readModel = new StaffUserReadModel { Id = Guid.NewGuid() };
        _staffUserReadRepository
            .Setup(r => r.GetByIdAsync(readModel.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModel);

        var result = await _handler.Handle(new GetStaffUserByIdQuery(readModel.Id), CancellationToken.None);

        Assert.Same(readModel, result);
    }

    [Fact]
    public async Task Handle_StaffUserNotFound_ThrowsNotFoundException()
    {
        _staffUserReadRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffUserReadModel?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new GetStaffUserByIdQuery(Guid.NewGuid()), CancellationToken.None));
    }
}
