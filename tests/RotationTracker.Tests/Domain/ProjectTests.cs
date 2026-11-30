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

    [Fact]
    public void Create_AcceptsMaxLengthNameWithSurroundingSpaces()
    {
        var name = new string('x', Project.NameMaxLength);

        var project = Assert.IsType<Project>(Project.Create($" {name} ").Value);

        Assert.Equal(name, project.Name);
    }

    [Fact]
    public void Create_CountsNameLengthInCharactersNotUtf16Units()
    {
        var name = string.Concat(Enumerable.Repeat("😀", Project.NameMaxLength));

        Assert.IsType<Project>(Project.Create(name).Value);
        Assert.IsType<ProjectNameTooLong>(Project.Create(name + "😀").Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\u200B\uFEFF")]
    [InlineData(" \u200B ")]
    [InlineData("\U000E0041\U000E0042")]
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
