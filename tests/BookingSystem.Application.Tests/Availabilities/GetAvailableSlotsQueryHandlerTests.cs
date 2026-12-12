using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Application.Availabilities.Queries.GetAvailableSlots;
using BookingSystem.Application.Availabilities.ReadModels;
using BookingSystem.Application.Availabilities.Repositories;
using BookingSystem.Application.AvailabilityExceptions.Repositories;
using BookingSystem.Application.Services.ReadModels;
using BookingSystem.Application.Services.Repositories;
using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Exceptions;
using Moq;

namespace BookingSystem.Application.Tests.Availabilities;

public class GetAvailableSlotsQueryHandlerTests
{
    private readonly Mock<IServiceReadRepository> _serviceReadRepository = new();
    private readonly Mock<IAvailabilityReadRepository> _availabilityReadRepository = new();
    private readonly Mock<IAvailabilityExceptionReadRepository> _availabilityExceptionReadRepository = new();
    private readonly Mock<IAppointmentReadRepository> _appointmentReadRepository = new();
    private readonly GetAvailableSlotsQueryHandler _handler;

    private static readonly Guid ServiceId = Guid.NewGuid();

    // A Saturday, chosen arbitrarily, just to pin down a known Weekday for the query's Date.
    private static readonly DateOnly Date = new(2026, 1, 17);

    public GetAvailableSlotsQueryHandlerTests()
    {
        _availabilityExceptionReadRepository
            .Setup(r => r.ExistsAsync(It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _appointmentReadRepository
            .Setup(r => r.GetByDateAsync(It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<AppointmentReadModel>());

        _handler = new GetAvailableSlotsQueryHandler(
            _serviceReadRepository.Object,
            _availabilityReadRepository.Object,
            _availabilityExceptionReadRepository.Object,
            _appointmentReadRepository.Object);
    }

    private void SetUpService(int durationInMinutes) =>
        _serviceReadRepository
            .Setup(r => r.GetByIdAsync(ServiceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ServiceReadModel { Id = ServiceId, Name = "Taglio", DurationInMinutes = durationInMinutes, Price = 20m });

    private void SetUpWindows(params AvailabilityReadModel[] windows) =>
        _availabilityReadRepository
            .Setup(r => r.GetByWeekdayAsync(Weekday.Saturday, It.IsAny<CancellationToken>()))
            .ReturnsAsync(windows);

    [Fact]
    public async Task Handle_ServiceNotFound_ThrowsNotFoundException()
    {
        _serviceReadRepository
            .Setup(r => r.GetByIdAsync(ServiceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ServiceReadModel?)null);

        var query = new GetAvailableSlotsQuery(ServiceId, Date);

        await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_DateIsAvailabilityException_ReturnsNoSlots()
    {
        SetUpService(durationInMinutes: 30);
        _availabilityExceptionReadRepository
            .Setup(r => r.ExistsAsync(Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var query = new GetAvailableSlotsQuery(ServiceId, Date);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_SingleWindowNoAppointments_SlicesIntoExpectedSlots()
    {
        SetUpService(durationInMinutes: 30);
        SetUpWindows(new AvailabilityReadModel
        {
            Weekday = Weekday.Saturday,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 0)
        });

        var query = new GetAvailableSlotsQuery(ServiceId, Date);

        var result = (await _handler.Handle(query, CancellationToken.None)).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal(new TimeOnly(9, 0), result[0].StartTime);
        Assert.Equal(new TimeOnly(9, 30), result[0].EndTime);
        Assert.Equal(new TimeOnly(9, 30), result[1].StartTime);
        Assert.Equal(new TimeOnly(10, 0), result[1].EndTime);
    }

    [Fact]
    public async Task Handle_WindowShorterThanServiceDuration_ReturnsNoSlots()
    {
        SetUpService(durationInMinutes: 60);
        SetUpWindows(new AvailabilityReadModel
        {
            Weekday = Weekday.Saturday,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(9, 30)
        });

        var query = new GetAvailableSlotsQuery(ServiceId, Date);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_SlotOverlapsExistingAppointment_ExcludesThatSlot()
    {
        SetUpService(durationInMinutes: 30);
        SetUpWindows(new AvailabilityReadModel
        {
            Weekday = Weekday.Saturday,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 0)
        });
        _appointmentReadRepository
            .Setup(r => r.GetByDateAsync(Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new AppointmentReadModel
                {
                    Date = Date,
                    StartTime = new TimeOnly(9, 0),
                    EndTime = new TimeOnly(9, 30),
                    Status = AppointmentStatus.Confirmed
                }
            });

        var query = new GetAvailableSlotsQuery(ServiceId, Date);

        var result = (await _handler.Handle(query, CancellationToken.None)).ToList();

        Assert.Single(result);
        Assert.Equal(new TimeOnly(9, 30), result[0].StartTime);
    }

    [Fact]
    public async Task Handle_SlotOverlapsCancelledAppointment_IsStillAvailable()
    {
        SetUpService(durationInMinutes: 30);
        SetUpWindows(new AvailabilityReadModel
        {
            Weekday = Weekday.Saturday,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 0)
        });
        _appointmentReadRepository
            .Setup(r => r.GetByDateAsync(Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new AppointmentReadModel
                {
                    Date = Date,
                    StartTime = new TimeOnly(9, 0),
                    EndTime = new TimeOnly(9, 30),
                    Status = AppointmentStatus.Cancelled
                }
            });

        var query = new GetAvailableSlotsQuery(ServiceId, Date);

        var result = (await _handler.Handle(query, CancellationToken.None)).ToList();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task Handle_DateIsToday_ExcludesSlotsThatAlreadyStarted()
    {
        SetUpService(durationInMinutes: 30);

        var today = DateOnly.FromDateTime(DateTime.Now);
        var todayWeekday = today.DayOfWeek.ToWeekday();
        var pastStart = TimeOnly.FromDateTime(DateTime.Now.AddHours(-1));
        var futureStart = TimeOnly.FromDateTime(DateTime.Now.AddHours(1));

        _availabilityReadRepository
            .Setup(r => r.GetByWeekdayAsync(todayWeekday, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new AvailabilityReadModel { Weekday = todayWeekday, StartTime = pastStart, EndTime = pastStart.AddMinutes(30) },
                new AvailabilityReadModel { Weekday = todayWeekday, StartTime = futureStart, EndTime = futureStart.AddMinutes(30) }
            });

        var query = new GetAvailableSlotsQuery(ServiceId, today);

        var result = (await _handler.Handle(query, CancellationToken.None)).ToList();

        Assert.Single(result);
        Assert.Equal(futureStart, result[0].StartTime);
    }
}
