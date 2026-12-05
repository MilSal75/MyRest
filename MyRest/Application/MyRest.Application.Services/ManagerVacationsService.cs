using MyRest.Application.Models.Vacations;
using MyRest.Application.Services.Abstractions;
using MyRest.Domain.Repositories.Abstractions;

namespace MyRest.Application.Services;

public class ManagerVacationsService(
    IManagerRepository managers, IVacationReadRepository vacations) : IManagerVacationsService
{
    public async Task<ManagerVacationItem[]?> GetAllAsync(
        Guid managerId, CancellationToken cancellationToken)
    {
        var manager = await managers.GetByIdAsync(managerId, cancellationToken);

        if (manager is null)
            return null;

        var items = await vacations.GetByManagerIdAsync(managerId, cancellationToken);

        return items.Select(vacation => new ManagerVacationItem(
            vacation.Id,
            vacation.Employee.Id,
            vacation.Employee.FirstName.Value,
            vacation.Employee.LastName.Value,
            vacation.StartDate,
            vacation.EndDate,
            vacation.Status.ToString())).ToArray();
    }
}