using DocANAI.Persistence.Abstractions;
using DocANAI.Persistence.Attributes;
using DocANAI.Persistence.Context;
using DocANAI.Persistence.Entities.Formats;
using Microsoft.EntityFrameworkCore;

namespace DocANAI.Persistence.Repositories.Formats;

[Repository]
public class FormatsRepository(PostgreSqlDbContext dbContext) : BaseRepository<Format, string>(dbContext), IFormatsRepository
{
    public Task<List<Format>> GetAllAsync(CancellationToken ct = default)
        => DbContext.Formats.ToListAsync(ct);
    
    public Task<List<Format>> GetByRoleAsync(FileRoles role, CancellationToken ct = default)
        => DbContext.Formats
            .Where(f => (f.Roles & role) == role)
            .ToListAsync(ct);
}