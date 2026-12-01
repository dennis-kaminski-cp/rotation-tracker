namespace RotationTracker.Domain;

public sealed record ServiceNameRequired;

public sealed record ServiceNameNotPrintableAscii;

public sealed record ServiceNameTooLong(int MaxLength);

public sealed record ServiceDescriptionHasControlCharacters;

public sealed record ServiceDescriptionTooLong(int MaxLength);

public union ServiceCreation(Service, ServiceNameRequired, ServiceNameNotPrintableAscii, ServiceNameTooLong, ServiceDescriptionHasControlCharacters, ServiceDescriptionTooLong);

public sealed class Service
{
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 500;

    public Guid Id { get; private set; }
    public Guid ProjectId { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }

    private Service(Guid id, Guid projectId, string name, string? description)
    {
        Id = id;
        ProjectId = projectId;
        Name = name;
        Description = description;
    }

    public static ServiceCreation Create(Guid projectId, string name, string? description)
    {
        var trimmedName = name.Trim();
        if (string.IsNullOrEmpty(trimmedName))
        {
            return new ServiceNameRequired();
        }

        if (trimmedName.AsSpan().ContainsAnyExceptInRange(' ', '~'))
        {
            return new ServiceNameNotPrintableAscii();
        }

        if (trimmedName.Length > NameMaxLength)
        {
            return new ServiceNameTooLong(NameMaxLength);
        }

        var trimmedDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (DescriptionError(trimmedDescription) is { } error)
        {
            return error;
        }

        return new Service(Guid.CreateVersion7(), projectId, trimmedName, trimmedDescription);
    }

    private static ServiceCreation? DescriptionError(string? description)
    {
        if (description is null)
        {
            return null;
        }

        if (description.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t')))
        {
            return new ServiceDescriptionHasControlCharacters();
        }

        if (description.Length > DescriptionMaxLength)
        {
            return new ServiceDescriptionTooLong(DescriptionMaxLength);
        }

        return null;
    }
}
