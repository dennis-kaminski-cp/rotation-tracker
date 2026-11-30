using System.Globalization;
using System.Text;

namespace RotationTracker.Domain;

public sealed record ProjectNameRequired;

public sealed record ProjectNameTooLong(int MaxLength);

public union ProjectCreation(Project, ProjectNameRequired, ProjectNameTooLong);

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

    public static ProjectCreation Create(string name)
    {
        var trimmed = name?.Trim();
        if (trimmed is null || trimmed.EnumerateRunes().All(IsInvisible))
        {
            return new ProjectNameRequired();
        }

        // Counts code points, like the Postgres varchar column.
        if (trimmed.EnumerateRunes().Count() > NameMaxLength)
        {
            return new ProjectNameTooLong(NameMaxLength);
        }

        return new Project(Guid.CreateVersion7(), trimmed);
    }

    private static bool IsInvisible(Rune r)
    {
        return Rune.IsWhiteSpace(r) || Rune.GetUnicodeCategory(r) == UnicodeCategory.Format;
    }
}
