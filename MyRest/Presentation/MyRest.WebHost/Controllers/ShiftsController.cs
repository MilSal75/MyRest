using MyRest.WebHost.Filters;
using MyRest.WebHost.Requests.Shifts;
using Microsoft.AspNetCore.Mvc;
using MyRest.Application;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/managers/{managerId:guid}/shifts")]
public class ShiftsController(ShiftsService service) : ControllerBase
{
    [HttpPost]
    [TypeFilter(typeof(RequestValidationFilter<CreateShiftRequest>))]
    [ProducesResponseType(typeof(ShiftResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        Guid managerId, CreateShiftRequest request, CancellationToken ct)
    {
        var response = await service.CreateAsync(managerId, request.ShiftDate, request.DurationHours, ct);
        return CreatedAtAction(nameof(GetById), new { managerId, shiftId = response.Id }, response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ShiftResponse[]), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(Guid managerId, CancellationToken ct)
    {
        return Ok(await service.GetAllAsync(managerId, ct));
    }

    [HttpGet("{shiftId:guid}")]
    [ProducesResponseType(typeof(ShiftResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid managerId, Guid shiftId, CancellationToken ct)
    {
        return Ok(await service.GetByIdAsync(managerId, shiftId, ct));
    }

    [HttpDelete("{shiftId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid managerId, Guid shiftId, CancellationToken ct)
    {
        await service.DeleteAsync(managerId, shiftId, ct);
        return NoContent();
    }
}
