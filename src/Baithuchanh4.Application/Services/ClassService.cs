using Baithuchanh4.Application.DTOs;
using Baithuchanh4.Application.Interfaces.Repositories;
using Baithuchanh4.Application.Interfaces.Services;
using Baithuchanh4.Domain.Entities;

namespace Baithuchanh4.Application.Services;

public class ClassService : IClassService
{
    private readonly IClassRepository _repo;
    public ClassService(IClassRepository repo)
    {
        _repo = repo;
    }

    public async Task<ClassDto> CreateAsync(ClassCreateDto dto, CancellationToken ct = default)
    {
        var entity = new Class { Name = dto.Name, Description = dto.Description };
        entity = await _repo.AddAsync(entity, ct);
        return new ClassDto(entity.Id, entity.Name, entity.Description);
    }

    public async Task<List<ClassDto>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _repo.GetAllAsync(ct);
        return list.Select(c => new ClassDto(c.Id, c.Name, c.Description)).ToList();
    }

    public async Task<ClassDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        return entity == null ? null : new ClassDto(entity.Id, entity.Name, entity.Description);
    }
}
