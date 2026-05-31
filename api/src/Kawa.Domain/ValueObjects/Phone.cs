using System.Text.RegularExpressions;

namespace Kawa.Domain.ValueObjects;

public sealed class Phone : IEquatable<Phone>
{
    public string Value { get; }

    private Phone(string value) => Value = value;

    public static Phone Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Telefone não pode ser vazio.");

        var digits = Regex.Replace(value, @"\D", "");

        if (digits.Length < 10 || digits.Length > 11)
            throw new ArgumentException($"Telefone inválido: {value}");

        return new Phone(digits);
    }

    public string Formatted =>
        Value.Length == 11
            ? $"({Value[..2]}) {Value[2..7]}-{Value[7..]}"
            : $"({Value[..2]}) {Value[2..6]}-{Value[6..]}";

    public bool Equals(Phone? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => obj is Phone other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Formatted;

    public static implicit operator string(Phone phone) => phone.Value;
}
