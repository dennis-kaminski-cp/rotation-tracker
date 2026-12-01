namespace RotationTracker.Domain;

public sealed record ServiceDescriptionHasControlCharacters;

public sealed record ServiceDescriptionTooLong(int MaxLength);

public union ServiceCreation(Service, NameRequired, NameNotPrintableAscii, NameTooLong, ServiceDescriptionHasControlCharacters, ServiceDescriptionTooLong);

public sealed class Service
{
    public const int DescriptionMaxLength = 500;

    public Guid Id { get; private set; }
    public Guid ProjectId { get; private set; }
    public Name Name { get; private set; }
    public string? Description { get; private set; }

    private Service(Guid id, Guid projectId, Name name, string? description)
    {
        Id = id;
        ProjectId = projectId;
        Name = name;
        Description = description;
    }

    public static ServiceCreation Create(Guid projectId, string name, string? description)
    {
        return Name.Create(name) switch
        {
            Name valid => WithDescription(projectId, valid, description),
            NameRequired error => error,
            NameNotPrintableAscii error => error,
            NameTooLong error => error,
        };
    }

    private static ServiceCreation WithDescription(Guid projectId, Name name, string? description)
    {
        var trimmed = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (trimmed?.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t')) == true)
        {
            return new ServiceDescriptionHasControlCharacters();
        }

        if (trimmed?.Length > DescriptionMaxLength)
        {
            return new ServiceDescriptionTooLong(DescriptionMaxLength);
        }

        return new Service(Guid.CreateVersion7(), projectId, name, trimmed);
    }
}
