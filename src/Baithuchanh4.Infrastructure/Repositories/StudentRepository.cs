using Baithuchanh4.Application.Interfaces.Repositories;
using Baithuchanh4.Domain.Entities;
using Baithuchanh4.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Baithuchanh4.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _db;
    public StudentRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Student> AddAsync(Student student, CancellationToken ct = default)
    {
        _db.Students.Add(student);
        await _db.SaveChangesAsync(ct);
        return student;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.Students.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (entity == null) return false;
        _db.Students.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public Task<List<Student>> GetAllAsync(CancellationToken ct = default)
    {
        return _db.Students.AsNoTracking().ToListAsync(ct);
    }

    public Task<Student?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return _db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public async Task<bool> UpdateAsync(Student student, CancellationToken ct = default)
    {
        var tracked = await _db.Students.FirstOrDefaultAsync(s => s.Id == student.Id, ct);
        if (tracked == null) return false;
        tracked.FullName = student.FullName;
        tracked.Email = student.Email;
        tracked.DateOfBirth = student.DateOfBirth;
        tracked.ClassId = student.ClassId;
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
