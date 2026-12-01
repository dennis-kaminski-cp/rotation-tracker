using RotationTracker.Domain;

namespace RotationTracker.Tests.Domain;

public sealed class ServiceTests
{
    private static readonly Guid ProjectId = Guid.CreateVersion7();

    [Fact]
    public void Create_TrimsNameAndDescription()
    {
        var service = Assert.IsType<Service>(Service.Create(ProjectId, "  Checkout API ", " Handles card payments  ").Value);

        Assert.Equal("Checkout API", service.Name);
        Assert.Equal("Handles card payments", service.Description);
        Assert.Equal(ProjectId, service.ProjectId);
        Assert.NotEqual(Guid.Empty, service.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_RejectsBlankName(string name)
    {
        Assert.IsType<ServiceNameRequired>(Service.Create(ProjectId, name, null).Value);
    }

    [Fact]
    public void Create_AcceptsMaxLengthName()
    {
        var name = new string('x', Service.NameMaxLength);

        var service = Assert.IsType<Service>(Service.Create(ProjectId, $" {name} ", null).Value);

        Assert.Equal(name, service.Name);
    }

    [Fact]
    public void Create_RejectsNameLongerThanMax()
    {
        var error = Assert.IsType<ServiceNameTooLong>(Service.Create(ProjectId, new string('x', Service.NameMaxLength + 1), null).Value);

        Assert.Equal(Service.NameMaxLength, error.MaxLength);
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

    [Theory]
    [InlineData("Checkout\u0000API")]
    [InlineData("Checkout\tAPI")]
    [InlineData("Checkout\nAPI")]
    [InlineData("Checkout\u007FAPI")]
    [InlineData("Checkout​API")]
    [InlineData("Checkout‮API")]
    [InlineData("Café")]
    public void Create_RejectsNameThatIsNotPrintableAscii(string name)
    {
        Assert.IsType<ServiceNameNotPrintableAscii>(Service.Create(ProjectId, name, null).Value);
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
