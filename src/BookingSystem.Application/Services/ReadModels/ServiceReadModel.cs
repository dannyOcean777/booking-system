namespace BookingSystem.Application.Services.ReadModels;

public class ServiceReadModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DurationInMinutes { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
}
