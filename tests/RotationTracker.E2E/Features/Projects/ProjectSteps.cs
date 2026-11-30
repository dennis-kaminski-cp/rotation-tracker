using Microsoft.Playwright;
using Reqnroll;
using static Microsoft.Playwright.Assertions;

namespace RotationTracker.E2E.Features.Projects;

[Binding]
public sealed class ProjectSteps(IPage page)
{
    private string? generatedName;

    [When("I create a project named with {int} characters and a leading and trailing space")]
    public Task CreateProjectWithPaddedName(int length)
    {
        generatedName = new string('x', length);
        return CreateProject($" {generatedName} ");
    }

    [When("I create a project named with {int} characters")]
    public Task CreateProjectWithNameOfLength(int length)
    {
        return CreateProject(new string('x', length));
    }

    [Then("the project list contains that name without the spaces")]
    public Task ProjectListContainsGeneratedName()
    {
        return ProjectListContains(generatedName ?? throw new InvalidOperationException("No generated name in this scenario."));
    }

    [When("I change the name to {string}")]
    public async Task ChangeName(string name)
    {
        await page.GetByLabel("Name").FillAsync(name);
        await page.GetByLabel("Name").BlurAsync();
    }

    [Then("I see no error")]
    public Task SeeNoError()
    {
        return Expect(page.GetByRole(AriaRole.Alert)).ToHaveCountAsync(0);
    }

    [Given("a project named {string} exists")]
    public async Task ProjectExists(string name)
    {
        await CreateProject(name);
        await page.WaitForURLAsync("**/projects");
    }

    [When("I create a project named {string}")]
    public async Task CreateProject(string name)
    {
        await page.GotoAsync("projects/new");
        await page.GetByLabel("Name").FillAsync(name);
        await page.GetByRole(AriaRole.Button, new() { Name = "Create" }).ClickAsync();
    }

    [Then("the project list contains {string}")]
    public Task ProjectListContains(string name)
    {
        return Expect(page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = name })).ToBeVisibleAsync();
    }

    [Then("I see the error {string}")]
    public Task SeeError(string message)
    {
        return Expect(page.GetByText(message)).ToBeVisibleAsync();
    }
}
