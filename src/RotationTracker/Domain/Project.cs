namespace RotationTracker.Domain;

public union ProjectCreation(Project, NameRequired, NameNotPrintableAscii, NameTooLong);

public sealed class Project
{
    public Guid Id { get; private set; }
    public Name Name { get; private set; }

    private Project(Guid id, Name name)
    {
        Id = id;
        Name = name;
    }

    public static ProjectCreation Create(string name)
    {
        return Name.Create(name) switch
        {
            Name valid => new Project(Guid.CreateVersion7(), valid),
            NameRequired error => error,
            NameNotPrintableAscii error => error,
            NameTooLong error => error,
        };
    }
}
