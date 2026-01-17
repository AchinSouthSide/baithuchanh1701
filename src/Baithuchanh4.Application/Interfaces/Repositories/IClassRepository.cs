using Baithuchanh4.Domain.Entities;

namespace Baithuchanh4.Application.Interfaces.Repositories;

public interface IClassRepository
{
    Task<List<Class>> GetAllAsync(CancellationToken ct = default);
    Task<Class?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Class> AddAsync(Class cls, CancellationToken ct = default);
}
