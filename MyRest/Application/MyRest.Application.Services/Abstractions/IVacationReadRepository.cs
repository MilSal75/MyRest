using MyRest.Domain.Entities;

namespace MyRest.Application.Services.Abstractions;

public interface IVacationReadRepository
{
    Task<Vacation[]> GetByManagerIdAsync(Guid managerId, CancellationToken cancellationToken);
}