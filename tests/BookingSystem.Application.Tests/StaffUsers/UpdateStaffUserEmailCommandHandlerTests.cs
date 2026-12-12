using BookingSystem.Application.Common;
using BookingSystem.Application.StaffUsers.Commands.UpdateStaffUserEmail;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.StaffUsers;

public class UpdateStaffUserEmailCommandHandlerTests
{
    private readonly Mock<IStaffUserWriteRepository> _staffUserWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly UpdateStaffUserEmailCommandHandler _handler;

    public UpdateStaffUserEmailCommandHandlerTests()
    {
        _handler = new UpdateStaffUserEmailCommandHandler(
            _staffUserWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<UpdateStaffUserEmailCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ExistingStaffUser_UpdatesEmailAndSavesChanges()
    {
        var staffUser = StaffUser.Create("owner@studiorossi.it", "some-hash");
        _staffUserWriteRepository
            .Setup(r => r.GetByIdAsync(staffUser.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);

        await _handler.Handle(new UpdateStaffUserEmailCommand(staffUser.Id, "nuova@studiorossi.it"), CancellationToken.None);

        Assert.Equal("nuova@studiorossi.it", staffUser.Email);
        _staffUserWriteRepository.Verify(r => r.UpdateAsync(staffUser, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_StaffUserNotFound_ThrowsNotFoundException()
    {
        _staffUserWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffUser?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new UpdateStaffUserEmailCommand(Guid.NewGuid(), "nuova@studiorossi.it"), CancellationToken.None));

        _staffUserWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<StaffUser>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
