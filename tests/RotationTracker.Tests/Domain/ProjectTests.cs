using RotationTracker.Domain;

namespace RotationTracker.Tests.Domain;

public sealed class ProjectTests
{
    [Theory]
    [InlineData("  Payments  ")]
    [InlineData(" Payments ")]
    [InlineData("\u00A0Payments\u00A0")]
    public void Create_TrimsName(string name)
    {
        var project = Assert.IsType<Project>(Project.Create(name).Value);

        Assert.Equal("Payments", project.Name);
        Assert.NotEqual(Guid.Empty, project.Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Create_RejectsBlankName(string? name)
    {
        Assert.IsType<ProjectNameRequired>(Project.Create(name).Value);
    }

    [Fact]
    public void Create_AcceptsMaxLengthNameWithSurroundingSpaces()
    {
        var name = new string('x', Project.NameMaxLength);

        var project = Assert.IsType<Project>(Project.Create($" {name} ").Value);

        Assert.Equal(name, project.Name);
    }

    [Fact]
    public void Create_RejectsNameLongerThanMax()
    {
        var error = Assert.IsType<ProjectNameTooLong>(Project.Create(new string('x', Project.NameMaxLength + 1)).Value);

        Assert.Equal(Project.NameMaxLength, error.MaxLength);
    }

    [Fact]
    public void Create_AcceptsEveryPrintableAsciiCharacter()
    {
        var printable = Enumerable.Range('!', '~' - '!' + 1).Select(c => (char)c).ToArray();
        var name = new string(printable, 0, 40) + " " + new string(printable, 40, printable.Length - 40);

        var project = Assert.IsType<Project>(Project.Create(name).Value);

        Assert.Equal(name, project.Name);
    }

    [Theory]
    [InlineData("Café")]
    [InlineData("Pay🚀")]
    [InlineData("Pay\u200Bments")]
    [InlineData("Pay\tments")]
    [InlineData("\u200B")]
    [InlineData("Pay\u001Fments")]
    [InlineData("Pay\u007Fments")]
    public void Create_RejectsNameThatIsNotPrintableAscii(string name)
    {
        Assert.IsType<ProjectNameNotPrintableAscii>(Project.Create(name).Value);
    }

    [Fact]
    public void Create_ChecksCharactersBeforeLength()
    {
        Assert.IsType<ProjectNameNotPrintableAscii>(Project.Create(new string('é', 150)).Value);
    }
}
