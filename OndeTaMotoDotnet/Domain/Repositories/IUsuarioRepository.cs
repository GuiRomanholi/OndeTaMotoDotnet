using OndeTaMotoDotnet.Domain.Entities;

namespace OndeTaMotoDotnet.Domain.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Usuario?> GetByCpfAsync(string cpfDigits, CancellationToken ct = default);
    Task AddAsync(Usuario usuario, CancellationToken ct = default);
    Task UpdateAsync(Usuario usuario, CancellationToken ct = default);
    Task DeleteAsync(Usuario usuario, CancellationToken ct = default);
}