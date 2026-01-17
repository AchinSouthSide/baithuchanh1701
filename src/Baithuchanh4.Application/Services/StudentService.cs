using Baithuchanh4.Application.DTOs;
using Baithuchanh4.Application.Interfaces.Repositories;
using Baithuchanh4.Application.Interfaces.Services;
using Baithuchanh4.Domain.Entities;

namespace Baithuchanh4.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;
    private readonly IClassRepository _classRepo;
    public StudentService(IStudentRepository repo, IClassRepository classRepo)
    {
        _repo = repo;
        _classRepo = classRepo;
    }

    public async Task<StudentDto> CreateAsync(StudentCreateDto dto, CancellationToken ct = default)
    {
        // ensure class exists
        var cls = await _classRepo.GetByIdAsync(dto.ClassId, ct);
        if (cls == null)
            throw new InvalidOperationException($"Class {dto.ClassId} does not exist");

        var entity = new Student
        {
            FullName = dto.FullName,
            Email = dto.Email,
            DateOfBirth = dto.DateOfBirth,
            ClassId = dto.ClassId
        };
        entity = await _repo.AddAsync(entity, ct);
        return new StudentDto(entity.Id, entity.FullName, entity.Email, entity.DateOfBirth, entity.ClassId);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        return await _repo.DeleteAsync(id, ct);
    }

    public async Task<List<StudentDto>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _repo.GetAllAsync(ct);
        return list.Select(s => new StudentDto(s.Id, s.FullName, s.Email, s.DateOfBirth, s.ClassId)).ToList();
    }

    public async Task<StudentDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        return entity == null ? null : new StudentDto(entity.Id, entity.FullName, entity.Email, entity.DateOfBirth, entity.ClassId);
    }

    public async Task<bool> UpdateAsync(int id, StudentUpdateDto dto, CancellationToken ct = default)
    {
        var cls = await _classRepo.GetByIdAsync(dto.ClassId, ct);
        if (cls == null)
            throw new InvalidOperationException($"Class {dto.ClassId} does not exist");

        var entity = new Student
        {
            Id = id,
            FullName = dto.FullName,
            Email = dto.Email,
            DateOfBirth = dto.DateOfBirth,
            ClassId = dto.ClassId
        };
        return await _repo.UpdateAsync(entity, ct);
    }
}
