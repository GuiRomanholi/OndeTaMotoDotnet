using OndeTaMotoDotnet.Domain.Common;
using OndeTaMotoDotnet.Domain.ValueObjects;

namespace OndeTaMotoDotnet.Domain.Entities;

public class Usuario : Entity
{
    public string Nome { get; private set; }
    public Cpf Cpf { get; private set; }

    private readonly List<Moto> _motos = new();
    public IReadOnlyCollection<Moto> Motos => _motos.AsReadOnly();

    private Usuario() { }
    public Usuario(string nome, Cpf cpf)
    {
        SetNome(nome);
        Cpf = cpf ?? throw new ArgumentNullException(nameof(cpf));
    }

    public void SetNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome inválido.");
        Nome = nome.Trim();
    }

    public Moto AdicionarMoto(Placa placa, string modelo, int ano)
    {
        var moto = new Moto(placa, modelo, ano, this.Id);
        _motos.Add(moto);
        return moto;
    }

    public void RemoverMoto(Guid motoId)
    {
        var m = _motos.FirstOrDefault(x => x.Id == motoId);
        if (m is null) throw new InvalidOperationException("Moto não encontrada no usuário.");
        _motos.Remove(m);
    }
}