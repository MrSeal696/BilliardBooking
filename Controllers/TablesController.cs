using BilliardBooking.Api.Data;
using BilliardBooking.Api.Dtos;
using BilliardBooking.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BilliardBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TablesController : ControllerBase
{
    private readonly AppDbContext _db;

    public TablesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TableDto>>> GetAll()
    {
        var tables = await _db.Tables
            .Where(t => t.IsActive)
            .Select(t => new TableDto(t.Id, t.Name, t.Type, t.PricePerHour, t.IsActive))
            .ToListAsync();
        return tables;
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<TableDto>>> GetAllAdmin()
    {
        var tables = await _db.Tables
            .Select(t => new TableDto(t.Id, t.Name, t.Type, t.PricePerHour, t.IsActive))
            .ToListAsync();
        return tables;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TableDto>> GetById(int id)
    {
        var t = await _db.Tables.FindAsync(id);
        if (t is null) return NotFound();
        return new TableDto(t.Id, t.Name, t.Type, t.PricePerHour, t.IsActive);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<TableDto>> Create(CreateTableDto dto)
    {
        var table = new BilliardTable
        {
            Name = dto.Name,
            Type = dto.Type,
            PricePerHour = dto.PricePerHour
        };
        _db.Tables.Add(table);
        await _db.SaveChangesAsync();
        return new TableDto(table.Id, table.Name, table.Type, table.PricePerHour, table.IsActive);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<TableDto>> Update(int id, CreateTableDto dto)
    {
        var table = await _db.Tables.FindAsync(id);
        if (table is null) return NotFound();

        table.Name = dto.Name;
        table.Type = dto.Type;
        table.PricePerHour = dto.PricePerHour;

        await _db.SaveChangesAsync();
        return new TableDto(table.Id, table.Name, table.Type, table.PricePerHour, table.IsActive);
    }

    [HttpPost("{id}/toggle")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<TableDto>> Toggle(int id)
    {
        var table = await _db.Tables.FindAsync(id);
        if (table is null) return NotFound();

        table.IsActive = !table.IsActive;
        await _db.SaveChangesAsync();

        return new TableDto(table.Id, table.Name, table.Type, table.PricePerHour, table.IsActive);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await _db.Tables.FindAsync(id);
        if (t is null) return NotFound();

        // Проверяем, есть ли активные или ожидающие бронирования
        var hasBookings = await _db.Bookings.AnyAsync(b =>
            b.TableId == id && (b.Status == "Active" || b.Status == "Pending"));

        if (hasBookings)
            return BadRequest(new { message = "Нельзя удалить стол с активными бронированиями. Сначала отмените их." });

        _db.Tables.Remove(t);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("{id}/availability")]
    public async Task<ActionResult<bool>> CheckAvailability(
        int id, [FromQuery] DateTime start, [FromQuery] DateTime end)
    {
        var hasConflict = await _db.Bookings.AnyAsync(b =>
            b.TableId == id &&
            (b.Status == "Active" || b.Status == "Pending") &&
            b.StartTime < end &&
            b.EndTime > start);
        return !hasConflict;
    }
}