namespace RotationTracker.Domain;

public sealed record ProjectNameRequired;

public sealed record ProjectNameNotPrintableAscii;

public sealed record ProjectNameTooLong(int MaxLength);

public union ProjectCreation(Project, ProjectNameRequired, ProjectNameNotPrintableAscii, ProjectNameTooLong);

public sealed class Project
{
    public const int NameMaxLength = 100;

    public Guid Id { get; private set; }
    public string Name { get; private set; }

    private Project(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public static ProjectCreation Create(string? name)
    {
        var trimmed = name?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return new ProjectNameRequired();
        }

        if (trimmed.AsSpan().ContainsAnyExceptInRange(' ', '~'))
        {
            return new ProjectNameNotPrintableAscii();
        }

        if (trimmed.Length > NameMaxLength)
        {
            return new ProjectNameTooLong(NameMaxLength);
        }

        return new Project(Guid.CreateVersion7(), trimmed);
    }
}
