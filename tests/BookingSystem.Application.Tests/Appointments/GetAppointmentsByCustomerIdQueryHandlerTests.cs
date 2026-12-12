using BookingSystem.Application.Appointments.Queries.GetAppointmentsByCustomerId;
using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Domain.Enums;
using Moq;

namespace BookingSystem.Application.Tests.Appointments;

public class GetAppointmentsByCustomerIdQueryHandlerTests
{
    private readonly Mock<IAppointmentReadRepository> _appointmentReadRepository = new();
    private readonly GetAppointmentsByCustomerIdQueryHandler _handler;

    public GetAppointmentsByCustomerIdQueryHandlerTests()
    {
        _handler = new GetAppointmentsByCustomerIdQueryHandler(_appointmentReadRepository.Object);
    }

    [Fact]
    public async Task Handle_CustomerHasAppointments_ReturnsThem()
    {
        var customerId = Guid.NewGuid();
        var appointments = new List<AppointmentReadModel>
        {
            new() { Id = Guid.NewGuid(), CustomerId = customerId, Status = AppointmentStatus.Confirmed }
        };

        _appointmentReadRepository
            .Setup(r => r.GetByCustomerIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(appointments);

        var result = await _handler.Handle(new GetAppointmentsByCustomerIdQuery(customerId), CancellationToken.None);

        Assert.Same(appointments, result);
    }

    [Fact]
    public async Task Handle_CustomerHasNoAppointments_ReturnsEmpty()
    {
        var customerId = Guid.NewGuid();

        _appointmentReadRepository
            .Setup(r => r.GetByCustomerIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<AppointmentReadModel>());

        var result = await _handler.Handle(new GetAppointmentsByCustomerIdQuery(customerId), CancellationToken.None);

        Assert.Empty(result);
    }
}
