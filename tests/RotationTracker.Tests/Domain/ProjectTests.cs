using RotationTracker.Domain;

namespace RotationTracker.Tests.Domain;

public sealed class ProjectTests
{
    [Fact]
    public void Create_UsesTheTrimmedName()
    {
        var project = Assert.IsType<Project>(Project.Create(" Payments ").Value);

        Assert.Equal("Payments", project.Name.Value);
        Assert.NotEqual(Guid.Empty, project.Id);
    }

    [Fact]
    public void Create_RejectsBlankName()
    {
        Assert.IsType<NameRequired>(Project.Create("  ").Value);
    }

    [Fact]
    public void Create_RejectsNameThatIsNotPrintableAscii()
    {
        Assert.IsType<NameNotPrintableAscii>(Project.Create("Café").Value);
    }

    [Fact]
    public void Create_RejectsNameLongerThanMax()
    {
        Assert.IsType<NameTooLong>(Project.Create(new string('x', Name.MaxLength + 1)).Value);
    }
}
