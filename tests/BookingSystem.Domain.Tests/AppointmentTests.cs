using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;

namespace BookingSystem.Domain.Tests;

public class AppointmentTests
{
    private static readonly Guid StaffUserId = Guid.NewGuid();
    private static readonly Guid CustomerId = Guid.NewGuid();
    private static readonly Guid ServiceId = Guid.NewGuid();
    private static readonly TimeOnly NineAm = new(9, 0);
    private static readonly DateOnly Today = new(2026, 1, 15);

    private static Appointment CreateAppointment() =>
        Appointment.Create(StaffUserId, CustomerId, ServiceId, Today, NineAm, 30);

    [Fact]
    public void Create_ValidInput_SetsProperties()
    {
        var appointment = CreateAppointment();

        Assert.Equal(StaffUserId, appointment.StaffUserId);
        Assert.Equal(CustomerId, appointment.CustomerId);
        Assert.Equal(ServiceId, appointment.ServiceId);
        Assert.Equal(Today, appointment.Date);
        Assert.Equal(NineAm, appointment.StartTime);
    }

    [Fact]
    public void Create_ValidInput_ComputesEndTimeFromDuration()
    {
        var appointment = CreateAppointment();

        Assert.Equal(new TimeOnly(9, 30), appointment.EndTime);
    }

    [Fact]
    public void Create_ValidInput_StatusIsConfirmed()
    {
        var appointment = CreateAppointment();

        Assert.Equal(AppointmentStatus.Confirmed, appointment.Status);
    }

    [Fact]
    public void Create_EmptyStaffUserId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            Appointment.Create(Guid.Empty, CustomerId, ServiceId, Today, NineAm, 30));
    }

    [Fact]
    public void Create_EmptyCustomerId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            Appointment.Create(StaffUserId, Guid.Empty, ServiceId, Today, NineAm, 30));
    }

    [Fact]
    public void Create_EmptyServiceId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            Appointment.Create(StaffUserId, CustomerId, Guid.Empty, Today, NineAm, 30));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_DurationInMinutesZeroOrNegative_ThrowsArgumentException(int durationInMinutes)
    {
        Assert.Throws<ArgumentException>(() =>
            Appointment.Create(StaffUserId, CustomerId, ServiceId, Today, NineAm, durationInMinutes));
    }

    [Fact]
    public void Cancel_ConfirmedAppointment_SetsStatusToCancelled()
    {
        var appointment = CreateAppointment();

        appointment.Cancel();

        Assert.Equal(AppointmentStatus.Cancelled, appointment.Status);
    }

    [Fact]
    public void Cancel_AlreadyCancelledAppointment_ThrowsConflictException()
    {
        var appointment = CreateAppointment();
        appointment.Cancel();

        Assert.Throws<ConflictException>(() => appointment.Cancel());
    }

    [Fact]
    public void Reschedule_ConfirmedAppointment_UpdatesDateStartAndEndTimePreservingDuration()
    {
        var appointment = CreateAppointment();
        var newDate = Today.AddDays(1);
        var newStartTime = new TimeOnly(14, 0);

        appointment.Reschedule(newDate, newStartTime);

        Assert.Equal(newDate, appointment.Date);
        Assert.Equal(newStartTime, appointment.StartTime);
        Assert.Equal(new TimeOnly(14, 30), appointment.EndTime);
    }

    [Fact]
    public void Reschedule_CancelledAppointment_ThrowsConflictException()
    {
        var appointment = CreateAppointment();
        appointment.Cancel();

        Assert.Throws<ConflictException>(() => appointment.Reschedule(Today, new TimeOnly(14, 0)));
    }
}
