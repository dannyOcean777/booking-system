using BookingSystem.Application.Appointments.Commands.BookAppointment;
using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Common;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Application.StaffUsers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingSystem.Application.Tests.Appointments;

public class BookAppointmentCommandHandlerTests
{
    private readonly Mock<IAppointmentWriteRepository> _appointmentWriteRepository = new();
    private readonly Mock<IServiceWriteRepository> _serviceWriteRepository = new();
    private readonly Mock<IStaffUserWriteRepository> _staffUserWriteRepository = new();
    private readonly Mock<IAvailabilityWriteRepository> _availabilityWriteRepository = new();
    private readonly Mock<IAvailabilityExceptionWriteRepository> _availabilityExceptionWriteRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly BookAppointmentCommandHandler _handler;

    public BookAppointmentCommandHandlerTests()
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

        _handler = new BookAppointmentCommandHandler(
            _appointmentWriteRepository.Object,
            _serviceWriteRepository.Object,
            _staffUserWriteRepository.Object,
            _availabilityWriteRepository.Object,
            _availabilityExceptionWriteRepository.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<BookAppointmentCommandHandler>>());
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesAppointmentWithResolvedStaffAndDuration()
    {
        var service = Service.Create("Taglio", 30, 25.00m, null);
        var staffUser = StaffUser.Create("owner@studiorossi.it", "some-hash");

        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);
        _staffUserWriteRepository
            .Setup(r => r.GetSingleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);

        Appointment? added = null;
        _appointmentWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()))
            .Callback<Appointment, CancellationToken>((appointment, _) => added = appointment)
            .ReturnsAsync(Guid.NewGuid());

        var command = new BookAppointmentCommand(Guid.NewGuid(), service.Id, new DateOnly(2026, 12, 20), new TimeOnly(9, 0));

        await _handler.Handle(command, CancellationToken.None);

        Assert.NotNull(added);
        Assert.Equal(staffUser.Id, added!.StaffUserId);
        Assert.Equal(command.CustomerId, added.CustomerId);
        Assert.Equal(service.Id, added.ServiceId);
        Assert.Equal(command.Date, added.Date);
        Assert.Equal(command.StartTime, added.StartTime);
        Assert.Equal(new TimeOnly(9, 30), added.EndTime);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsNewAppointmentId()
    {
        var service = Service.Create("Taglio", 30, 25.00m, null);
        var staffUser = StaffUser.Create("owner@studiorossi.it", "some-hash");

        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);
        _staffUserWriteRepository
            .Setup(r => r.GetSingleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);

        Appointment? added = null;
        _appointmentWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()))
            .Callback<Appointment, CancellationToken>((appointment, _) => added = appointment)
            .ReturnsAsync(Guid.NewGuid());

        var command = new BookAppointmentCommand(Guid.NewGuid(), service.Id, new DateOnly(2026, 12, 20), new TimeOnly(9, 0));

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(added!.Id, result);
    }

    [Fact]
    public async Task Handle_ValidCommand_SavesChanges()
    {
        var service = Service.Create("Taglio", 30, 25.00m, null);
        var staffUser = StaffUser.Create("owner@studiorossi.it", "some-hash");

        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);
        _staffUserWriteRepository
            .Setup(r => r.GetSingleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);
        _appointmentWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Guid.NewGuid());

        var command = new BookAppointmentCommand(Guid.NewGuid(), service.Id, new DateOnly(2026, 12, 20), new TimeOnly(9, 0));

        await _handler.Handle(command, CancellationToken.None);

        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ServiceNotFound_ThrowsNotFoundException()
    {
        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Service?)null);
        _staffUserWriteRepository
            .Setup(r => r.GetSingleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(StaffUser.Create("owner@studiorossi.it", "some-hash"));

        var command = new BookAppointmentCommand(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 12, 20), new TimeOnly(9, 0));

        await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));

        _appointmentWriteRepository.Verify(r => r.AddAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_StaffUserNotFound_ThrowsNotFoundException()
    {
        var service = Service.Create("Taglio", 30, 25.00m, null);

        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);
        _staffUserWriteRepository
            .Setup(r => r.GetSingleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaffUser?)null);

        var command = new BookAppointmentCommand(Guid.NewGuid(), service.Id, new DateOnly(2026, 12, 20), new TimeOnly(9, 0));

        await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));

        _appointmentWriteRepository.Verify(r => r.AddAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ClosedOnDate_ThrowsConflictException()
    {
        var service = Service.Create("Taglio", 30, 25.00m, null);
        var staffUser = StaffUser.Create("owner@studiorossi.it", "some-hash");

        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);
        _staffUserWriteRepository
            .Setup(r => r.GetSingleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);
        var date = new DateOnly(2026, 12, 20);
        _availabilityExceptionWriteRepository
            .Setup(r => r.ExistsAsync(date, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var command = new BookAppointmentCommand(Guid.NewGuid(), service.Id, date, new TimeOnly(9, 0));

        await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(command, CancellationToken.None));

        _appointmentWriteRepository.Verify(r => r.AddAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_OutsideAvailabilityWindow_ThrowsConflictException()
    {
        var service = Service.Create("Taglio", 30, 25.00m, null);
        var staffUser = StaffUser.Create("owner@studiorossi.it", "some-hash");

        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);
        _staffUserWriteRepository
            .Setup(r => r.GetSingleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);
        _availabilityWriteRepository
            .Setup(r => r.GetByWeekdayAsync(It.IsAny<Weekday>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { Availability.Create(Weekday.Monday, new TimeOnly(9, 0), new TimeOnly(13, 0)) });

        var command = new BookAppointmentCommand(Guid.NewGuid(), service.Id, new DateOnly(2026, 12, 20), new TimeOnly(18, 0));

        await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(command, CancellationToken.None));

        _appointmentWriteRepository.Verify(r => r.AddAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_OverlapsExistingConfirmedAppointment_ThrowsConflictException()
    {
        var service = Service.Create("Taglio", 30, 25.00m, null);
        var staffUser = StaffUser.Create("owner@studiorossi.it", "some-hash");

        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);
        _staffUserWriteRepository
            .Setup(r => r.GetSingleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);
        var date = new DateOnly(2026, 12, 20);
        var existing = Appointment.Create(staffUser.Id, Guid.NewGuid(), service.Id, date, new TimeOnly(9, 0), 30);
        _appointmentWriteRepository
            .Setup(r => r.GetByDateAsync(date, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { existing });

        var command = new BookAppointmentCommand(Guid.NewGuid(), service.Id, date, new TimeOnly(9, 15));

        await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(command, CancellationToken.None));

        _appointmentWriteRepository.Verify(r => r.AddAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DoesNotOverlapCancelledAppointment_CreatesAppointment()
    {
        var service = Service.Create("Taglio", 30, 25.00m, null);
        var staffUser = StaffUser.Create("owner@studiorossi.it", "some-hash");

        _serviceWriteRepository
            .Setup(r => r.GetByIdAsync(service.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(service);
        _staffUserWriteRepository
            .Setup(r => r.GetSingleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(staffUser);
        var date = new DateOnly(2026, 12, 20);
        var cancelled = Appointment.Create(staffUser.Id, Guid.NewGuid(), service.Id, date, new TimeOnly(9, 0), 30);
        cancelled.Cancel();
        _appointmentWriteRepository
            .Setup(r => r.GetByDateAsync(date, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { cancelled });
        _appointmentWriteRepository
            .Setup(r => r.AddAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Guid.NewGuid());

        var command = new BookAppointmentCommand(Guid.NewGuid(), service.Id, date, new TimeOnly(9, 0));

        await _handler.Handle(command, CancellationToken.None);

        _appointmentWriteRepository.Verify(r => r.AddAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
