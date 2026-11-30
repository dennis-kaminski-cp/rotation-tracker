using RotationTracker.Domain;

namespace RotationTracker.Tests.Domain;

public sealed class ProjectTests
{
    [Fact]
    public void Create_TrimsName()
    {
        var project = Assert.IsType<Project>(Project.Create("  Payments  ").Value);

        Assert.Equal("Payments", project.Name);
        Assert.NotEqual(Guid.Empty, project.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_RejectsBlankName(string name)
    {
        Assert.IsType<ProjectNameRequired>(Project.Create(name).Value);
    }

    [Fact]
    public void Create_RejectsNameLongerThanMax()
    {
        var error = Assert.IsType<ProjectNameTooLong>(Project.Create(new string('x', Project.NameMaxLength + 1)).Value);

        Assert.Equal(Project.NameMaxLength, error.MaxLength);
    }
}
