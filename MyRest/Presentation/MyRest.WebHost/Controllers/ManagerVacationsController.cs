using Microsoft.AspNetCore.Mvc;
using MyRest.Application.Services.Abstractions;
using MyRest.WebHost.Responses.Vacations;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/managers/{managerId:guid}/vacations")]
public class ManagerVacationsController(IManagerVacationsService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ManagerVacationResponse[]), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(
        Guid managerId, CancellationToken cancellationToken)
    {
        var items = await service.GetAllAsync(managerId, cancellationToken);

        if (items is null)
            return NotFound("Менеджер не найден.");

        return Ok(items.Select(item => new ManagerVacationResponse(
            item.Id, item.EmployeeId, item.FirstName, item.LastName,
            item.StartDate, item.EndDate, item.Status)).ToArray());
    }
}
