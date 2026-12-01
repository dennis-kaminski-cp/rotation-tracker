namespace RotationTracker.Domain;

public sealed record NameRequired;

public sealed record NameNotPrintableAscii;

public sealed record NameTooLong(int MaxLength);

public union NameCreation(Name, NameRequired, NameNotPrintableAscii, NameTooLong);

public sealed record Name
{
    public const int MaxLength = 100;

    public string Value { get; }

    private Name(string value)
    {
        Value = value;
    }

    public static NameCreation Create(string name)
    {
        var trimmed = name.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return new NameRequired();
        }

        if (trimmed.AsSpan().ContainsAnyExceptInRange(' ', '~'))
        {
            return new NameNotPrintableAscii();
        }

        if (trimmed.Length > MaxLength)
        {
            return new NameTooLong(MaxLength);
        }

        return new Name(trimmed);
    }

    public override string ToString()
    {
        return Value;
    }
}
