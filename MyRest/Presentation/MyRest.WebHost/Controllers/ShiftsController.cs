using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyRest.Domain.Entities;
using MyRest.Domain.ValueObjects;
using MyRest.Infrastructure.EntityFramework;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/managers/{managerId:guid}/shifts")]
public class ShiftsController(ApplicationDbContext db) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ShiftResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        Guid managerId,
        CreateShiftRequest request,
        CancellationToken cancellationToken)
    {
        var manager = await db.Managers.SingleOrDefaultAsync(
            manager => manager.Id == managerId,
            cancellationToken);

        if (manager is null)
        {
            return NotFound("Менеджер не найден.");
        }

        var shift = new Shift(
            manager,
            request.ShiftDate.UtcDateTime,
            new ShiftDuration(request.DurationHours));

        db.Shifts.Add(shift);
        await db.SaveChangesAsync(cancellationToken);

        var response = new ShiftResponse(
            shift.Id,
            managerId,
            shift.ShiftDate,
            shift.Duration.Value);

        return CreatedAtAction(
            nameof(GetById),
            new { managerId, shiftId = shift.Id },
            response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ShiftResponse[]), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(
        Guid managerId,
        CancellationToken cancellationToken)
    {
        var managerExists = await db.Managers.AnyAsync(
            manager => manager.Id == managerId,
            cancellationToken);

        if (!managerExists)
        {
            return NotFound("Менеджер не найден.");
        }

        var shifts = await db.Shifts
            .AsNoTracking()
            .Where(shift => shift.Manager.Id == managerId)
            .OrderBy(shift => shift.ShiftDate)
            .Select(shift => new ShiftResponse(
                shift.Id,
                managerId,
                shift.ShiftDate,
                shift.Duration.Value))
            .ToArrayAsync(cancellationToken);

        return Ok(shifts);
    }

    [HttpGet("{shiftId:guid}")]
    [ProducesResponseType(typeof(ShiftResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid managerId,
        Guid shiftId,
        CancellationToken cancellationToken)
    {
        var response = await db.Shifts
            .AsNoTracking()
            .Where(shift =>
                shift.Id == shiftId &&
                shift.Manager.Id == managerId)
            .Select(shift => new ShiftResponse(
                shift.Id,
                managerId,
                shift.ShiftDate,
                shift.Duration.Value))
            .SingleOrDefaultAsync(cancellationToken);

        if (response is null)
        {
            return NotFound("Смена этого менеджера не найдена.");
        }

        return Ok(response);
    }

    [HttpDelete("{shiftId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid managerId,
        Guid shiftId,
        CancellationToken cancellationToken)
    {
        var deletedCount = await db.Shifts
            .Where(shift =>
                shift.Id == shiftId &&
                shift.Manager.Id == managerId)
            .ExecuteDeleteAsync(cancellationToken);

        if (deletedCount == 0)
        {
            return NotFound("Смена этого менеджера не найдена.");
        }

        return NoContent();
    }
}

public record CreateShiftRequest(
    [property: JsonRequired] DateTimeOffset ShiftDate,
    [property: JsonRequired]
    [Range(1d, 12d)] double DurationHours);

public record ShiftResponse(
    Guid Id,
    Guid ManagerId,
    DateTime ShiftDate,
    double DurationHours);