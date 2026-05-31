namespace BilliardBooking.Api.Dtos;

public record RegisterDto(string Email, string Password, string FullName, string Phone);
public record LoginDto(string Email, string Password);
public record AuthResponseDto(string Token, string Email, string FullName, string Role);