using OndeTaMotoDotnet.Domain.Common;
using OndeTaMotoDotnet.Domain.ValueObjects;

namespace OndeTaMotoDotnet.Domain.Entities;

public class Moto : Entity
{
    public Placa Placa { get; private set; }
    public string Modelo { get; private set; }
    public int Ano { get; private set; }

    public Guid UsuarioId { get; private set; }

    private Moto() { }
    public Moto(Placa placa, string modelo, int ano, Guid usuarioId)
    {
        Placa = placa ?? throw new ArgumentNullException(nameof(placa));
        SetModelo(modelo);
        SetAno(ano);
        UsuarioId = usuarioId;
    }

    public void SetModelo(string modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo)) throw new ArgumentException("Modelo inválido.");
        Modelo = modelo.Trim();
    }

    public void SetAno(int ano)
    {
        if (ano < 1950 || ano > DateTime.UtcNow.Year + 1)
            throw new ArgumentException("Ano inválido.");
        Ano = ano;
    }
}