namespace BilliardBooking.Api.Models;

public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }

    public int TableId { get; set; }
    public BilliardTable? Table { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Active";        
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}