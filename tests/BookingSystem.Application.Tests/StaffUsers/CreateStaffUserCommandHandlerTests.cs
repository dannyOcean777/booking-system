using BookingSystem.Application.Common;
using BookingSystem.Application.StaffUsers.Commands.CreateStaffUser;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.StaffUsers;

public class CreateStaffUserCommandHandlerTests
{
    private readonly Mock<IStaffUserWriteRepository> _staffUserWriteRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly CreateStaffUserCommandHandler _handler;

    public CreateStaffUserCommandHandlerTests()
    {
        _handler = new CreateStaffUserCommandHandler(
            _staffUserWriteRepository.Object,
            _passwordHasher.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<CreateStaffUserCommandHandler>>());
    }

    [Fact]
    public async Task Handle_NoStaffUserExists_AddsStaffUserWithHashedPassword()
    {
        _staffUserWriteRepository
            .Setup(r => r.GetSingleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffUser?)null);
        _passwordHasher.Setup(h => h.Hash("plain-password")).Returns("hashed-password");

        StaffUser? added = null;
        _staffUserWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<StaffUser>(), It.IsAny<CancellationToken>()))
            .Callback<StaffUser, CancellationToken>((staffUser, _) => added = staffUser)
            .ReturnsAsync(Guid.NewGuid());

        var command = new CreateStaffUserCommand("owner@studiorossi.it", "plain-password");

        await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(added);
        Assert.Equal(command.Email, added!.Email);
        Assert.Equal("hashed-password", added.PasswordHash);
    }

    [Fact]
    public async Task Handle_NoStaffUserExists_ReturnsNewStaffUserId()
    {
        _staffUserWriteRepository
            .Setup(r => r.GetSingleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffUser?)null);
        _passwordHasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed-password");

        StaffUser? added = null;
        _staffUserWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<StaffUser>(), It.IsAny<CancellationToken>()))
            .Callback<StaffUser, CancellationToken>((staffUser, _) => added = staffUser)
            .ReturnsAsync(Guid.NewGuid());

        var result = await _handler.Handle(new CreateStaffUserCommand("owner@studiorossi.it", "plain-password"), CancellationToken.None);

        Assert.Equal(added!.Id, result);
    }

    [Fact]
    public async Task Handle_StaffUserAlreadyExists_ThrowsConflictException()
    {
        var existing = StaffUser.Create("owner@studiorossi.it", "some-hash");
        _staffUserWriteRepository
            .Setup(r => r.GetSingleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(new CreateStaffUserCommand("new@studiorossi.it", "plain-password"), CancellationToken.None));

        _staffUserWriteRepository.Verify(r => r.AddAsync(It.IsAny<StaffUser>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
