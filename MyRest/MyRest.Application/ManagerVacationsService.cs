using MyRest.Domain.Entities;
using MyRest.Domain.Repositories.Abstractions;

namespace MyRest.Application;

public interface IVacationReadRepository
{
    Task<Vacation[]> GetByManagerIdAsync(
        Guid managerId, CancellationToken cancellationToken);
}

public record ManagerVacationItem(
    Guid Id, Guid EmployeeId, string FirstName, string LastName,
    DateOnly StartDate, DateOnly EndDate, string Status);

public class ManagerVacationsService(
    IManagerRepository managers, IVacationReadRepository vacations)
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