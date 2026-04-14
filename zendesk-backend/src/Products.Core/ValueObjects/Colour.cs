using Products.Core.Exceptions;

namespace Products.Core.ValueObjects;

public sealed class Colour : IEquatable<Colour>
{
    public string Value { get; }

    private Colour(string value) => Value = value;

    public static Colour Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Colour cannot be empty.");

        var normalised = value.Trim();
        if (normalised.Length > 50)
            throw new DomainException("Colour must not exceed 50 characters.");

        return new Colour(normalised);
    }

    public bool Equals(Colour? other) =>
        other is not null &&
        string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => Equals(obj as Colour);

    public override int GetHashCode() =>
        StringComparer.OrdinalIgnoreCase.GetHashCode(Value);

    public override string ToString() => Value;
}
