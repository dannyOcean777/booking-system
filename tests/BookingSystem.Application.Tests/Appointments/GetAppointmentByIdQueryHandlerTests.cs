using BookingSystem.Application.Appointments.Queries.GetAppointmentById;
using BookingSystem.Application.Appointments.ReadModels;
using BookingSystem.Application.Appointments.Repositories;
using BookingSystem.Domain.Exceptions;
using Moq;

namespace BookingSystem.Application.Tests.Appointments;

public class GetAppointmentByIdQueryHandlerTests
{
    private readonly Mock<IAppointmentReadRepository> _appointmentReadRepository = new();
    private readonly GetAppointmentByIdQueryHandler _handler;

    public GetAppointmentByIdQueryHandlerTests()
    {
        _handler = new GetAppointmentByIdQueryHandler(_appointmentReadRepository.Object);
    }

    [Fact]
    public async Task Handle_ExistingAppointment_ReturnsReadModel()
    {
        var readModel = new AppointmentReadModel { Id = Guid.NewGuid() };
        _appointmentReadRepository
            .Setup(r => r.GetByIdAsync(readModel.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(readModel);

        var result = await _handler.Handle(new GetAppointmentByIdQuery(readModel.Id), CancellationToken.None);

        Assert.Same(readModel, result);
    }

    [Fact]
    public async Task Handle_AppointmentNotFound_ThrowsNotFoundException()
    {
        _appointmentReadRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AppointmentReadModel?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new GetAppointmentByIdQuery(Guid.NewGuid()), CancellationToken.None));
    }
}
