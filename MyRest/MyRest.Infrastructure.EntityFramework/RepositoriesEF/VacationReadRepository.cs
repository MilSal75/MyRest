using Microsoft.EntityFrameworkCore;
using MyRest.Application.Services.Abstractions;
using MyRest.Domain.Entities;

namespace MyRest.Infrastructure.EntityFramework.RepositoriesEF;

public class VacationReadRepository(ApplicationDbContext db) : IVacationReadRepository
{
    public Task<Vacation[]> GetByManagerIdAsync(
        Guid managerId, CancellationToken cancellationToken)
    {
        return db.Vacations.AsNoTracking()
            .Include(vacation => vacation.Employee)
            .Where(vacation => vacation.Employee.ManagerId == managerId)
            .OrderBy(vacation => vacation.StartDate)
            .ToArrayAsync(cancellationToken);
    }
}