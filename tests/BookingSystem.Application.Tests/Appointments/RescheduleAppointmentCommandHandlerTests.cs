using BookingSystem.Application.Appointments.Commands.RescheduleAppointment;
using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Appointments;

public class RescheduleAppointmentCommandHandlerTests
{
    private readonly Mock<IAppointmentWriteRepository> _appointmentWriteRepository = new();
    private readonly Mock<IAvailabilityWriteRepository> _availabilityWriteRepository = new();
    private readonly Mock<IAvailabilityExceptionWriteRepository> _availabilityExceptionWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly RescheduleAppointmentCommandHandler _handler;

    public RescheduleAppointmentCommandHandlerTests()
    {
        // Happy-path defaults: open all day, no overlap. Individual tests override these to exercise the rejection paths.
        _availabilityExceptionWriteRepository
            .Setup(r => r.ExistsAsync(It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _availabilityWriteRepository
            .Setup(r => r.GetByWeekdayAsync(It.IsAny<Weekday>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { Availability.Create(Weekday.Monday, new TimeOnly(0, 0), new TimeOnly(23, 59)) });
        _appointmentWriteRepository
            .Setup(r => r.GetByDateAsync(It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<Appointment>());

        _handler = new RescheduleAppointmentCommandHandler(
            _appointmentWriteRepository.Object,
            _availabilityWriteRepository.Object,
            _availabilityExceptionWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<RescheduleAppointmentCommandHandler>>());
    }

    private static Appointment CreateAppointment() =>
        Appointment.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 12, 20), new TimeOnly(9, 0), 30);

    [Fact]
    public async Task Handle_ExistingAppointment_ReschedulesPreservingDurationAndSavesChanges()
    {
        var appointment = CreateAppointment();
        _appointmentWriteRepository
            .Setup(r => r.GetByIdAsync(appointment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(appointment);

        var newDate = new DateOnly(2026, 12, 22);
        var newStartTime = new TimeOnly(14, 0);

        await _handler.Handle(new RescheduleAppointmentCommand(appointment.Id, newDate, newStartTime), CancellationToken.None);

        Assert.Equal(newDate, appointment.Date);
        Assert.Equal(newStartTime, appointment.StartTime);
        Assert.Equal(new TimeOnly(14, 30), appointment.EndTime);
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
            _handler.Handle(new RescheduleAppointmentCommand(Guid.NewGuid(), new DateOnly(2026, 12, 22), new TimeOnly(14, 0)), CancellationToken.None));

        _appointmentWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ClosedOnNewDate_ThrowsConflictException()
    {
        var appointment = CreateAppointment();
        _appointmentWriteRepository
            .Setup(r => r.GetByIdAsync(appointment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(appointment);

        var newDate = new DateOnly(2026, 12, 22);
        _availabilityExceptionWriteRepository
            .Setup(r => r.ExistsAsync(newDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(new RescheduleAppointmentCommand(appointment.Id, newDate, new TimeOnly(14, 0)), CancellationToken.None));

        _appointmentWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_OutsideAvailabilityWindow_ThrowsConflictException()
    {
        var appointment = CreateAppointment();
        _appointmentWriteRepository
            .Setup(r => r.GetByIdAsync(appointment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(appointment);
        _availabilityWriteRepository
            .Setup(r => r.GetByWeekdayAsync(It.IsAny<Weekday>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { Availability.Create(Weekday.Monday, new TimeOnly(9, 0), new TimeOnly(13, 0)) });

        var newDate = new DateOnly(2026, 12, 22);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(new RescheduleAppointmentCommand(appointment.Id, newDate, new TimeOnly(18, 0)), CancellationToken.None));

        _appointmentWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_OverlapsExistingConfirmedAppointment_ThrowsConflictException()
    {
        var appointment = CreateAppointment();
        _appointmentWriteRepository
            .Setup(r => r.GetByIdAsync(appointment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(appointment);

        var newDate = new DateOnly(2026, 12, 22);
        var other = Appointment.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), newDate, new TimeOnly(14, 0), 30);
        _appointmentWriteRepository
            .Setup(r => r.GetByDateAsync(newDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { other });

        await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(new RescheduleAppointmentCommand(appointment.Id, newDate, new TimeOnly(14, 15)), CancellationToken.None));

        _appointmentWriteRepository.Verify(r => r.UpdateAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RescheduledWithinSameDate_DoesNotOverlapItself()
    {
        var appointment = CreateAppointment();
        _appointmentWriteRepository
            .Setup(r => r.GetByIdAsync(appointment.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(appointment);

        // Repository would still report the appointment's own (pre-reschedule) row for its current date.
        _appointmentWriteRepository
            .Setup(r => r.GetByDateAsync(appointment.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { appointment });

        await _handler.Handle(new RescheduleAppointmentCommand(appointment.Id, appointment.Date, new TimeOnly(11, 0)), CancellationToken.None);

        Assert.Equal(new TimeOnly(11, 0), appointment.StartTime);
        _appointmentWriteRepository.Verify(r => r.UpdateAsync(appointment, It.IsAny<CancellationToken>()), Times.Once);
    }
}
