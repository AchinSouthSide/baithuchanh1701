using Baithuchanh4.Application.Interfaces.Repositories;
using Baithuchanh4.Domain.Entities;
using Baithuchanh4.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Baithuchanh4.Infrastructure.Repositories;

public class ClassRepository : IClassRepository
{
    private readonly AppDbContext _db;
    public ClassRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Class> AddAsync(Class cls, CancellationToken ct = default)
    {
        _db.Classes.Add(cls);
        await _db.SaveChangesAsync(ct);
        return cls;
    }

    public Task<List<Class>> GetAllAsync(CancellationToken ct = default)
    {
        return _db.Classes.AsNoTracking().ToListAsync(ct);
    }

    public Task<Class?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return _db.Classes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
    }
}
