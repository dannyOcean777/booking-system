using BookingSystem.Application.Common;
using BookingSystem.Application.StaffUsers.Commands.UpdateStaffUserPassword;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.StaffUsers;

public class UpdateStaffUserPasswordCommandHandlerTests
{
    private readonly Mock<IStaffUserWriteRepository> _staffUserWriteRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly UpdateStaffUserPasswordCommandHandler _handler;

    public UpdateStaffUserPasswordCommandHandlerTests()
    {
        _handler = new UpdateStaffUserPasswordCommandHandler(
            _staffUserWriteRepository.Object,
            _passwordHasher.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<UpdateStaffUserPasswordCommandHandler>>());
    }

    [Fact]
    public async Task Handle_CorrectCurrentPassword_UpdatesPasswordAndSavesChanges()
    {
        var staffUser = StaffUser.Create("owner@studiorossi.it", "old-hash");
        _staffUserWriteRepository
            .Setup(r => r.GetByIdAsync(staffUser.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);
        _passwordHasher.Setup(h => h.Verify("current-password", "old-hash")).Returns(true);
        _passwordHasher.Setup(h => h.Hash("new-password")).Returns("new-hash");

        await _handler.Handle(new UpdateStaffUserPasswordCommand(staffUser.Id, "current-password", "new-password"), CancellationToken.None);

        Assert.Equal("new-hash", staffUser.PasswordHash);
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
            _handler.Handle(new UpdateStaffUserPasswordCommand(Guid.NewGuid(), "current-password", "new-password"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_IncorrectCurrentPassword_ThrowsUnauthorizedAccessException()
    {
        var staffUser = StaffUser.Create("owner@studiorossi.it", "old-hash");
        _staffUserWriteRepository
            .Setup(r => r.GetByIdAsync(staffUser.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);
        _passwordHasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _handler.Handle(new UpdateStaffUserPasswordCommand(staffUser.Id, "wrong-password", "new-password"), CancellationToken.None));

        _staffUserWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<StaffUser>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
