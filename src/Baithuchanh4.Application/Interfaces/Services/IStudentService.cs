using Baithuchanh4.Application.DTOs;

namespace Baithuchanh4.Application.Interfaces.Services;

public interface IStudentService
{
    Task<List<StudentDto>> GetAllAsync(CancellationToken ct = default);
    Task<StudentDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<StudentDto> CreateAsync(StudentCreateDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, StudentUpdateDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
