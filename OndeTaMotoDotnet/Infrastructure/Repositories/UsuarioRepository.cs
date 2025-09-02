using Microsoft.EntityFrameworkCore;
using OndeTaMotoDotnet.Domain.Entities;
using OndeTaMotoDotnet.Domain.Repositories;
using OndeTaMotoDotnet.Infrastructure.Persistence;

namespace OndeTaMotoDotnet.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _ctx;
    public UsuarioRepository(AppDbContext ctx) => _ctx = ctx;

    public Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _ctx.Usuarios.Include("_motos").FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<Usuario?> GetByCpfAsync(string cpfDigits, CancellationToken ct = default) =>
        _ctx.Usuarios.FirstOrDefaultAsync(x => x.Cpf.Value == cpfDigits, ct);

    public async Task AddAsync(Usuario usuario, CancellationToken ct = default) =>
        await _ctx.Usuarios.AddAsync(usuario, ct);

    public Task UpdateAsync(Usuario usuario, CancellationToken ct = default)
    {
        _ctx.Usuarios.Update(usuario);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Usuario usuario, CancellationToken ct = default)
    {
        _ctx.Usuarios.Remove(usuario);
        return Task.CompletedTask;
    }
}