using BookingSystem.Application.Appointments.Commands.CancelAppointment;
using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Appointments;

public class CancelAppointmentCommandHandlerTests
{
    private readonly Mock<IAppointmentWriteRepository> _appointmentWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly CancelAppointmentCommandHandler _handler;

    public CancelAppointmentCommandHandlerTests()
    {
        _handler = new CancelAppointmentCommandHandler(
            _appointmentWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<CancelAppointmentCommandHandler>>());
    }

    private static Appointment CreateAppointment() =>
        Appointment.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 12, 20), new TimeOnly(9, 0), 30);

    [Fact]
    public async Task Handle_ExistingAppointment_CancelsAndSavesChanges()
    {
        var appointment = CreateAppointment();
        _appointmentWriteRepository
            .Setup(r => r.GetByIdAsync(appointment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(appointment);

        await _handler.Handle(new CancelAppointmentCommand(appointment.Id), CancellationToken.None);

        Assert.Equal(Domain.Enums.AppointmentStatus.Cancelled, appointment.Status);
        _appointmentWriteRepository.Verify(r => r.UpdateAsync(appointment, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AppointmentNotFound_ThrowsNotFoundException()
    {
        _appointmentWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Appointment?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new CancelAppointmentCommand(Guid.NewGuid()), CancellationToken.None));

        _appointmentWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_AlreadyCancelledAppointment_ThrowsConflictException()
    {
        var appointment = CreateAppointment();
        appointment.Cancel();
        _appointmentWriteRepository
            .Setup(r => r.GetByIdAsync(appointment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(appointment);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(new CancelAppointmentCommand(appointment.Id), CancellationToken.None));
    }
}
