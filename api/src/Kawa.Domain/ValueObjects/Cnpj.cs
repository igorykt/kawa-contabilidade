using System.Text.RegularExpressions;

namespace Kawa.Domain.ValueObjects;

public sealed class Cnpj : IEquatable<Cnpj>
{
    public string Value { get; }

    private Cnpj(string value) => Value = value;

    public static Cnpj Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("CNPJ não pode ser vazio.");

        var digits = Regex.Replace(value, @"\D", "");

        if (digits.Length != 14 || !IsValid(digits))
            throw new ArgumentException($"CNPJ inválido: {value}");

        return new Cnpj(digits);
    }

    private static bool IsValid(string digits)
    {
        if (digits.All(c => c == digits[0])) return false;

        int[] weights1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] weights2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        var sum = digits.Take(12).Select((c, i) => (c - '0') * weights1[i]).Sum();
        var r1 = sum % 11 < 2 ? 0 : 11 - (sum % 11);
        if (r1 != digits[12] - '0') return false;

        sum = digits.Take(13).Select((c, i) => (c - '0') * weights2[i]).Sum();
        var r2 = sum % 11 < 2 ? 0 : 11 - (sum % 11);
        return r2 == digits[13] - '0';
    }

    public string Formatted =>
        $"{Value[..2]}.{Value[2..5]}.{Value[5..8]}/{Value[8..12]}-{Value[12..]}";

    public bool Equals(Cnpj? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => obj is Cnpj other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Formatted;

    public static implicit operator string(Cnpj cnpj) => cnpj.Value;
}
