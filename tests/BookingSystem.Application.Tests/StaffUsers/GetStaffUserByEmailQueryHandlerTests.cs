using BookingSystem.Application.StaffUsers.Queries.GetStaffUserByEmail;
using BookingSystem.Application.StaffUsers.ReadModels;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Exceptions;
using Moq;

namespace BookingSystem.Application.Tests.StaffUsers;

public class GetStaffUserByEmailQueryHandlerTests
{
    private readonly Mock<IStaffUserReadRepository> _staffUserReadRepository = new();
    private readonly GetStaffUserByEmailQueryHandler _handler;

    public GetStaffUserByEmailQueryHandlerTests()
    {
        _handler = new GetStaffUserByEmailQueryHandler(_staffUserReadRepository.Object);
    }

    [Fact]
    public async Task Handle_ExistingStaffUser_ReturnsReadModel()
    {
        var readModel = new StaffUserReadModel { Id = Guid.NewGuid(), Email = "owner@studiorossi.it" };
        _staffUserReadRepository
            .Setup(r => r.GetByEmailAsync(readModel.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModel);

        var result = await _handler.Handle(new GetStaffUserByEmailQuery(readModel.Email), CancellationToken.None);

        Assert.Same(readModel, result);
    }

    [Fact]
    public async Task Handle_StaffUserNotFound_ThrowsNotFoundException()
    {
        _staffUserReadRepository
            .Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffUserReadModel?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new GetStaffUserByEmailQuery("inesistente@studiorossi.it"), CancellationToken.None));
    }
}
