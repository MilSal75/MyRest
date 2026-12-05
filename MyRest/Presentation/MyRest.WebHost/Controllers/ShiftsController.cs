using Microsoft.AspNetCore.Mvc;
using MyRest.Application.Services.Abstractions;
using MyRest.WebHost.Filters;
using MyRest.WebHost.Mapping;
using MyRest.WebHost.Requests.Shifts;
using MyRest.WebHost.Responses.Shifts;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/managers/{managerId:guid}/shifts")]
public class ShiftsController(IShiftsService service) : ControllerBase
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
        var result = await service.CreateAsync(managerId, request.ShiftDate, request.DurationHours, ct);
        return result.ToActionResult(value =>
            CreatedAtAction(nameof(GetById), new { managerId, shiftId = value.Id }, value.ToResponse()));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ShiftResponse[]), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(Guid managerId, CancellationToken ct)
    {
        var result = await service.GetAllAsync(managerId, ct);
        return result.ToActionResult(value => Ok(value.Select(item => item.ToResponse()).ToArray()));
    }

    [HttpGet("{shiftId:guid}")]
    [ProducesResponseType(typeof(ShiftResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid managerId, Guid shiftId, CancellationToken ct)
    {
        var result = await service.GetByIdAsync(managerId, shiftId, ct);
        return result.ToActionResult(value => Ok(value.ToResponse()));
    }

    [HttpDelete("{shiftId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid managerId, Guid shiftId, CancellationToken ct)
    {
        var result = await service.DeleteAsync(managerId, shiftId, ct);
        return result.ToActionResult(_ => NoContent());
    }
}