namespace BilliardBooking.Api.Dtos;

public record CreateBookingDto(int TableId, DateTime StartTime, DateTime EndTime);

public record BookingResponseDto(
    int Id,
    int TableId,
    string TableName,
    DateTime StartTime,
    DateTime EndTime,
    decimal TotalPrice,
    string Status,
    string? UserEmail = null,
    string? UserPhone = null);