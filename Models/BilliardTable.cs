namespace BilliardBooking.Api.Models;

public class BilliardTable
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;       
    public string Type { get; set; } = string.Empty;       
    public decimal PricePerHour { get; set; }
    public bool IsActive { get; set; } = true;           
    public List<Booking> Bookings { get; set; } = new();
}