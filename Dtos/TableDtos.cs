namespace BilliardBooking.Api.Dtos;

public record CreateTableDto(string Name, string Type, decimal PricePerHour);
public record TableDto(int Id, string Name, string Type, decimal PricePerHour, bool IsActive);