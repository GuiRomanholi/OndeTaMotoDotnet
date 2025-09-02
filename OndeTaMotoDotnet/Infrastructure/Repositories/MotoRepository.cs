using Microsoft.EntityFrameworkCore;
using OndeTaMotoDotnet.Domain.Entities;
using OndeTaMotoDotnet.Domain.Repositories;
using OndeTaMotoDotnet.Infrastructure.Persistence;

namespace OndeTaMotoDotnet.Infrastructure.Repositories;

public class MotoRepository : IMotoRepository
{
    private readonly AppDbContext _ctx;
    public MotoRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<Moto?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _ctx.Motos.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Moto moto, CancellationToken ct = default) =>
        await _ctx.Motos.AddAsync(moto, ct);

    public Task UpdateAsync(Moto moto, CancellationToken ct = default)
    {
        _ctx.Motos.Update(moto);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Moto moto, CancellationToken ct = default)
    {
        _ctx.Motos.Remove(moto);
        return Task.CompletedTask;
    }
}