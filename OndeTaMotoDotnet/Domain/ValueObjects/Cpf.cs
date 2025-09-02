namespace OndeTaMotoDotnet.Domain.ValueObjects;

public sealed class Cpf
{
    public string Value { get; }

    // Normaliza: remove tudo que não é dígito.
    public Cpf(string value)
    {
        var onlyDigits = new string((value ?? "").Where(char.IsDigit).ToArray());
        if (onlyDigits.Length != 11)
            throw new ArgumentException("CPF inválido.");

        Value = onlyDigits;
    }

    public override string ToString() => Value;

    // Igualdade por valor
    public override bool Equals(object? obj) => obj is Cpf other && other.Value == Value;
    public override int GetHashCode() => Value.GetHashCode();
}