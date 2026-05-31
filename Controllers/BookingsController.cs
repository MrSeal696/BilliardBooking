using System.Security.Claims;
using BilliardBooking.Api.Data;
using BilliardBooking.Api.Dtos;
using BilliardBooking.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BilliardBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _db;

    public BookingsController(AppDbContext db) => _db = db;

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<BookingResponseDto>>> GetMy()
    {
        var list = await _db.Bookings
            .Include(b => b.Table)
            .Where(b => b.UserId == CurrentUserId)
            .OrderByDescending(b => b.StartTime)
            .Select(b => new BookingResponseDto(
                b.Id, b.TableId, b.Table!.Name,
                b.StartTime, b.EndTime, b.TotalPrice, b.Status))
            .ToListAsync();
        return list;
    }

    [HttpPost]
    public async Task<ActionResult<BookingResponseDto>> Create(CreateBookingDto dto)
    {
        if (dto.EndTime <= dto.StartTime)
            return BadRequest(new { message = "Время окончания должно быть позже времени начала." });

        if (dto.StartTime < DateTime.UtcNow)
            return BadRequest(new { message = "Нельзя бронировать в прошлом." });

        if (dto.StartTime.Date != dto.EndTime.Date)
            return BadRequest(new { message = "Бронирование должно начинаться и заканчиваться в один день." });

        if (dto.StartTime.Hour < 12 || dto.EndTime.Hour > 23 || (dto.EndTime.Hour == 23 && dto.EndTime.Minute > 0))
            return BadRequest(new { message = "Клуб работает с 12:00 до 23:00. Выберите время в этом диапазоне." });

        if ((dto.EndTime - dto.StartTime).TotalHours < 1)
            return BadRequest(new { message = "Минимальная длительность бронирования — 1 час." });

        var table = await _db.Tables.FindAsync(dto.TableId);
        if (table is null || !table.IsActive)
            return NotFound(new { message = "Стол не найден." });

        // Проверяем пересечения с активными и ожидающими бронированиями
        var hasConflict = await _db.Bookings.AnyAsync(b =>
            b.TableId == dto.TableId &&
            (b.Status == "Active" || b.Status == "Pending") &&
            b.StartTime < dto.EndTime &&
            b.EndTime > dto.StartTime);

        if (hasConflict)
            return Conflict(new { message = "Стол уже забронирован на это время." });

        var hours = (decimal)(dto.EndTime - dto.StartTime).TotalHours;
        var booking = new Booking
        {
            UserId = CurrentUserId,
            TableId = dto.TableId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            TotalPrice = Math.Round(hours * table.PricePerHour, 2),
            Status = "Pending" // Ожидает подтверждения администратором
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return new BookingResponseDto(
            booking.Id, table.Id, table.Name,
            booking.StartTime, booking.EndTime, booking.TotalPrice, booking.Status);
    }

    [HttpPost("{id}/confirm")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Confirm(int id)
    {
        var booking = await _db.Bookings.FindAsync(id);
        if (booking is null) return NotFound();

        if (booking.Status != "Pending")
            return BadRequest(new { message = "Можно подтвердить только ожидающие бронирования." });

        booking.Status = "Active";
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var booking = await _db.Bookings.FindAsync(id);
        if (booking is null) return NotFound();

        if (booking.UserId != CurrentUserId && !User.IsInRole("Admin"))
            return Forbid();

        if (booking.Status != "Active" && booking.Status != "Pending")
            return BadRequest(new { message = "Бронирование уже не активно." });

        booking.Status = "Cancelled";
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<BookingResponseDto>>> GetAll()
    {
        var list = await _db.Bookings
            .Include(b => b.Table)
            .Include(b => b.User)
            .OrderByDescending(b => b.StartTime)
            .Select(b => new BookingResponseDto(
                b.Id, b.TableId, b.Table!.Name,
                b.StartTime, b.EndTime, b.TotalPrice, b.Status,
                b.User!.Email, b.User.Phone))
            .ToListAsync();
        return list;
    }
}