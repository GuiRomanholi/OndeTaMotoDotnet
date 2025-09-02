using OndeTaMotoDotnet.Application.Users.Dtos;
using OndeTaMotoDotnet.Domain.Repositories;
using OndeTaMotoDotnet.Domain.ValueObjects;

namespace OndeTaMotoDotnet.Application.Motos;

public class MotoService
{
    private readonly IUsuarioRepository _usuarioRepo;
    private readonly IMotoRepository _motoRepo;
    private readonly IUnitOfWork _uow;

    public MotoService(IUsuarioRepository usuarioRepo, IMotoRepository motoRepo, IUnitOfWork uow)
    {
        _usuarioRepo = usuarioRepo;
        _motoRepo = motoRepo;
        _uow = uow;
    }

    public async Task<MotoResponse> CreateAsync(MotoCreateRequest req, CancellationToken ct = default)
    {
        var usuario = await _usuarioRepo.GetByIdAsync(req.UsuarioId, ct) 
                      ?? throw new KeyNotFoundException("Usuário não encontrado.");

        var moto = usuario.AdicionarMoto(new Placa(req.Placa), req.Modelo, req.Ano);
        await _motoRepo.AddAsync(moto, ct);
        await _usuarioRepo.UpdateAsync(usuario, ct); // para refletir agregação
        await _uow.SaveChangesAsync(ct);

        return new MotoResponse(moto.Id, moto.Placa.Value, moto.Modelo, moto.Ano, moto.UsuarioId);
    }

    public async Task DeleteAsync(Guid motoId, CancellationToken ct = default)
    {
        var m = await _motoRepo.GetByIdAsync(motoId, ct) ?? throw new KeyNotFoundException("Moto não encontrada.");
        await _motoRepo.DeleteAsync(m, ct);
        await _uow.SaveChangesAsync(ct);
    }
}