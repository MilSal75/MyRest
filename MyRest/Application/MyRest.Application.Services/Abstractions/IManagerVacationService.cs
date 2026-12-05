using MyRest.Application.Models.Vacations;

namespace MyRest.Application.Services.Abstractions;

public interface IManagerVacationsService
{
    Task<ManagerVacationItem[]?> GetAllAsync(Guid managerId, CancellationToken cancellationToken);
}