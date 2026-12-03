using RotationTracker.Domain;

namespace RotationTracker.Tests.Domain;

public sealed class ServiceTests
{
    private static readonly Guid ProjectId = Guid.CreateVersion7();

    [Fact]
    public void Create_TrimsNameAndDescription()
    {
        var service = Assert.IsType<Service>(Service.Create(ProjectId, "  Checkout API ", " Handles card payments  ").Value);

        Assert.Equal("Checkout API", service.Name.Value);
        Assert.Equal("Handles card payments", service.Description);
        Assert.Equal(ProjectId, service.ProjectId);
        Assert.NotEqual(Guid.Empty, service.Id);
    }

    [Fact]
    public void Create_RejectsBlankName()
    {
        Assert.IsType<NameRequired>(Service.Create(ProjectId, "   ", null).Value);
    }

    [Fact]
    public void Create_RejectsNameThatIsNotPrintableAscii()
    {
        Assert.IsType<NameNotPrintableAscii>(Service.Create(ProjectId, "Checkout​API", null).Value);
    }

    [Fact]
    public void Create_RejectsNameLongerThanMax()
    {
        Assert.IsType<NameTooLong>(Service.Create(ProjectId, new string('x', Name.MaxLength + 1), null).Value);
    }

    [Fact]
    public void Create_ChecksNameBeforeDescription()
    {
        Assert.IsType<NameRequired>(Service.Create(ProjectId, "", new string('x', Service.DescriptionMaxLength + 1)).Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_TurnsBlankDescriptionIntoNull(string? description)
    {
        var service = Assert.IsType<Service>(Service.Create(ProjectId, "Checkout API", description).Value);

        Assert.Null(service.Description);
    }

    [Fact]
    public void Create_AcceptsMaxLengthDescription()
    {
        var description = new string('x', Service.DescriptionMaxLength);

        var service = Assert.IsType<Service>(Service.Create(ProjectId, "Checkout API", $" {description} ").Value);

        Assert.Equal(description, service.Description);
    }

    [Fact]
    public void Create_RejectsDescriptionLongerThanMax()
    {
        var error = Assert.IsType<ServiceDescriptionTooLong>(
            Service.Create(ProjectId, "Checkout API", new string('x', Service.DescriptionMaxLength + 1)).Value);

        Assert.Equal(Service.DescriptionMaxLength, error.MaxLength);
    }

    [Fact]
    public void Create_RejectsDescriptionWithNul()
    {
        Assert.IsType<ServiceDescriptionHasControlCharacters>(Service.Create(ProjectId, "Checkout API", "Card\u0000payments").Value);
    }

    [Fact]
    public void Create_AcceptsDescriptionOnSeveralLines()
    {
        var service = Assert.IsType<Service>(Service.Create(ProjectId, "Checkout API", "Handles\r\ncard\tpayments").Value);

        Assert.Equal("Handles\r\ncard\tpayments", service.Description);
    }
}
