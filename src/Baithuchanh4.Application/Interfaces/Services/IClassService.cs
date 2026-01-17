using Baithuchanh4.Application.DTOs;

namespace Baithuchanh4.Application.Interfaces.Services;

public interface IClassService
{
    Task<List<ClassDto>> GetAllAsync(CancellationToken ct = default);
    Task<ClassDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ClassDto> CreateAsync(ClassCreateDto dto, CancellationToken ct = default);
}
