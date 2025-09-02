using OndeTaMotoDotnet.Domain.Entities;

namespace OndeTaMotoDotnet.Domain.Repositories;

public interface IMotoRepository
{
    Task<Moto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Moto moto, CancellationToken ct = default);
    Task UpdateAsync(Moto moto, CancellationToken ct = default);
    Task DeleteAsync(Moto moto, CancellationToken ct = default);
}