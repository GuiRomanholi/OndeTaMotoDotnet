namespace OndeTaMotoDotnet.Domain.ValueObjects;

public sealed class Placa
{
    public string Value { get; }

    public Placa(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Placa não pode ser vazia.");

        var normalized = value.Trim().ToUpperInvariant();
        if (normalized.Length < 7 || normalized.Length > 8)
            throw new ArgumentException("Placa inválida.");

        Value = normalized;
    }

    public override string ToString() => Value;
    public override bool Equals(object? obj) => obj is Placa other && other.Value == Value;
    public override int GetHashCode() => Value.GetHashCode();
}