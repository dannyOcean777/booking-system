using BookingSystem.Application.Appointments.Queries.GetAllAppointments;
using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Application.Appointments.Repositories;
using Moq;

namespace BookingSystem.Application.Tests.Appointments;

public class GetAllAppointmentsQueryHandlerTests
{
    private readonly Mock<IAppointmentReadRepository> _appointmentReadRepository = new();
    private readonly GetAllAppointmentsQueryHandler _handler;

    public GetAllAppointmentsQueryHandlerTests()
    {
        _handler = new GetAllAppointmentsQueryHandler(_appointmentReadRepository.Object);
    }

    [Fact]
    public async Task Handle_RepositoryHasAppointments_ReturnsThem()
    {
        var readModels = new List<AppointmentReadModel>
        {
            new() { Id = Guid.NewGuid() },
            new() { Id = Guid.NewGuid() }
        };
        _appointmentReadRepository
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModels);

        var result = await _handler.Handle(new GetAllAppointmentsQuery(), CancellationToken.None);

        Assert.Equal(readModels, result);
    }

    [Fact]
    public async Task Handle_RepositoryHasNoAppointments_ReturnsEmpty()
    {
        _appointmentReadRepository
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<AppointmentReadModel>());

        var result = await _handler.Handle(new GetAllAppointmentsQuery(), CancellationToken.None);

        Assert.Empty(result);
    }
}
