using OndeTaMotoDotnet.Application.Users.Dtos;
using OndeTaMotoDotnet.Domain.Entities;
using OndeTaMotoDotnet.Domain.Repositories;
using OndeTaMotoDotnet.Domain.ValueObjects;

namespace OndeTaMotoDotnet.Application.Users;

public class UsuarioService
{
    private readonly IUsuarioRepository _repo;
    private readonly IUnitOfWork _uow;

    public UsuarioService(IUsuarioRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<UsuarioResponse> CreateAsync(UsuarioCreateRequest req, CancellationToken ct = default)
    {
        var cpf = new Cpf(req.Cpf);
        var exists = await _repo.GetByCpfAsync(cpf.Value, ct);
        if (exists is not null) throw new InvalidOperationException("CPF já cadastrado.");

        var usuario = new Usuario(req.Nome, cpf);
        await _repo.AddAsync(usuario, ct);
        await _uow.SaveChangesAsync(ct);

        return new UsuarioResponse(usuario.Id, usuario.Nome, usuario.Cpf.Value, usuario.Motos.Count);
    }

    public async Task<UsuarioResponse?> GetAsync(Guid id, CancellationToken ct = default)
    {
        var u = await _repo.GetByIdAsync(id, ct);
        return u is null ? null : new UsuarioResponse(u.Id, u.Nome, u.Cpf.Value, u.Motos.Count);
    }

    public async Task<UsuarioResponse> UpdateNomeAsync(Guid id, string novoNome, CancellationToken ct = default)
    {
        var u = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("Usuário não encontrado.");
        u.SetNome(novoNome);
        await _repo.UpdateAsync(u, ct);
        await _uow.SaveChangesAsync(ct);
        return new UsuarioResponse(u.Id, u.Nome, u.Cpf.Value, u.Motos.Count);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var u = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("Usuário não encontrado.");
        await _repo.DeleteAsync(u, ct);
        await _uow.SaveChangesAsync(ct);
    }
}