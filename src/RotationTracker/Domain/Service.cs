namespace RotationTracker.Domain;

public sealed record ServiceNameRequired;

public sealed record ServiceNameTooLong(int MaxLength);

public sealed record ServiceDescriptionTooLong(int MaxLength);

public union ServiceCreation(Service, ServiceNameRequired, ServiceNameTooLong, ServiceDescriptionTooLong);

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

        if (trimmedName.Length > NameMaxLength)
        {
            return new ServiceNameTooLong(NameMaxLength);
        }

        var trimmedDescription = description?.Trim();
        if (trimmedDescription?.Length > DescriptionMaxLength)
        {
            return new ServiceDescriptionTooLong(DescriptionMaxLength);
        }

        return new Service(Guid.CreateVersion7(), projectId, trimmedName, string.IsNullOrEmpty(trimmedDescription) ? null : trimmedDescription);
    }
}
