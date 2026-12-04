using DocANAI.Persistence.Entities.Formats;

namespace DocANAI.Persistence.Repositories.Formats;

public interface IFormatsRepository
{
    Task<List<Format>> GetAllAsync(CancellationToken ct = default);
    Task<List<Format>> GetByRoleAsync(FileRoles role, CancellationToken ct = default);
}