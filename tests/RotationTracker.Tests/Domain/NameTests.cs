using RotationTracker.Domain;

namespace RotationTracker.Tests.Domain;

public sealed class NameTests
{
    [Theory]
    [InlineData("  Payments  ")]
    [InlineData(" Payments ")]
    [InlineData(" Payments ")]
    public void Create_TrimsName(string name)
    {
        var created = Assert.IsType<Name>(Name.Create(name).Value);

        Assert.Equal("Payments", created.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Create_RejectsBlankName(string name)
    {
        Assert.IsType<NameRequired>(Name.Create(name).Value);
    }

    [Fact]
    public void Create_AcceptsMaxLengthNameWithSurroundingSpaces()
    {
        var name = new string('x', Name.MaxLength);

        var created = Assert.IsType<Name>(Name.Create($" {name} ").Value);

        Assert.Equal(name, created.Value);
    }

    [Fact]
    public void Create_RejectsNameLongerThanMax()
    {
        var error = Assert.IsType<NameTooLong>(Name.Create(new string('x', Name.MaxLength + 1)).Value);

        Assert.Equal(Name.MaxLength, error.MaxLength);
    }

    [Fact]
    public void Create_AcceptsEveryPrintableAsciiCharacter()
    {
        var printable = Enumerable.Range('!', '~' - '!' + 1).Select(c => (char)c).ToArray();
        var name = new string(printable, 0, 40) + " " + new string(printable, 40, printable.Length - 40);

        var created = Assert.IsType<Name>(Name.Create(name).Value);

        Assert.Equal(name, created.Value);
    }

    [Theory]
    [InlineData("Café")]
    [InlineData("Pay🚀")]
    [InlineData("Pay​ments")]
    [InlineData("Pay‮ments")]
    [InlineData("Pay\tments")]
    [InlineData("Pay\nments")]
    [InlineData("Pay\u0000ments")]
    [InlineData("​")]
    [InlineData("Pay\u001Fments")]
    [InlineData("Pay\u007Fments")]
    public void Create_RejectsNameThatIsNotPrintableAscii(string name)
    {
        Assert.IsType<NameNotPrintableAscii>(Name.Create(name).Value);
    }

    [Fact]
    public void Create_ChecksCharactersBeforeLength()
    {
        Assert.IsType<NameNotPrintableAscii>(Name.Create(new string('é', 150)).Value);
    }

    [Fact]
    public void Names_WithTheSameValue_AreEqual()
    {
        Assert.Equal(Name.Create("Payments").Value, Name.Create(" Payments ").Value);
    }
}
