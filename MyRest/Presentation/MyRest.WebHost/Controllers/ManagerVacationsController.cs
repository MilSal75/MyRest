using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyRest.WebHost.Responses.Vacations;
using MyRest.Infrastructure.EntityFramework;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/managers/{managerId:guid}/vacations")]
public class ManagerVacationsController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ManagerVacationResponse[]), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(
        Guid managerId, CancellationToken cancellationToken)
    {
        if (!await db.Managers.AnyAsync(manager => manager.Id == managerId, cancellationToken))
            return NotFound("Менеджер не найден.");

        var vacations = await db.Vacations.AsNoTracking()
            .Include(vacation => vacation.Employee)
            .Where(vacation => vacation.Employee.ManagerId == managerId)
            .OrderBy(vacation => vacation.StartDate)
            .ToArrayAsync(cancellationToken);

        return Ok(vacations.Select(vacation => new ManagerVacationResponse(
            vacation.Id,
            vacation.Employee.Id,
            vacation.Employee.FirstName.Value,
            vacation.Employee.LastName.Value,
            vacation.StartDate,
            vacation.EndDate,
            vacation.Status.ToString())).ToArray());
    }
}
