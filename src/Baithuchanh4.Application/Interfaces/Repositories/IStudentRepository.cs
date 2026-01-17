using Baithuchanh4.Domain.Entities;

namespace Baithuchanh4.Application.Interfaces.Repositories;

public interface IStudentRepository
{
    Task<List<Student>> GetAllAsync(CancellationToken ct = default);
    Task<Student?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Student> AddAsync(Student student, CancellationToken ct = default);
    Task<bool> UpdateAsync(Student student, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
