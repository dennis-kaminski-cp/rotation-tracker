using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Reqnroll;
using static Microsoft.Playwright.Assertions;

namespace RotationTracker.E2E.Features.Projects;

[Binding]
public sealed class ProjectSteps(IPage page)
{
    [Given("a project named {string} exists")]
    public async Task ProjectExists(string name)
    {
        await CreateProject(name);
        await Expect(page).ToHaveURLAsync(ProjectListUrl());
    }

    [When("I create a project named {string}")]
    public async Task CreateProject(string name)
    {
        await FillNewProjectForm(name);
        await CreateButton().ClickAsync();
    }

    [When("I double-click Create on a project named {string}")]
    public async Task DoubleClickCreate(string name)
    {
        await FillNewProjectForm(name);
        await CreateButton().DblClickAsync();
    }

    [When("I create a project whose name is {int} {string} characters")]
    public Task CreateProjectOfLength(int length, string character)
    {
        return CreateProject(Repeat(character, length));
    }

    [When("I create a project whose name is {int} {string} characters surrounded by spaces")]
    public Task CreateProjectOfLengthWithSpaces(int length, string character)
    {
        return CreateProject($" {Repeat(character, length)} ");
    }

    [Then("the project list contains a project whose name is {int} {string} characters")]
    public Task ProjectListContainsNameOfLength(int length, string character)
    {
        var name = Repeat(character, length);
        return Expect(ProjectItemNamed(name)).ToBeVisibleAsync();
    }

    [Then("the project list contains {string}")]
    public Task ProjectListContains(string name)
    {
        return Expect(ProjectItemNamed(name)).ToBeVisibleAsync();
    }

    [Then("the project list contains {string} exactly once")]
    public Task ProjectListContainsOnce(string name)
    {
        return Expect(ProjectItemNamed(name)).ToHaveCountAsync(1);
    }

    [Then("Create and the name field are enabled")]
    public async Task CreateAndNameAreEnabled()
    {
        await Expect(CreateButton()).ToBeEnabledAsync();
        await Expect(NameField()).ToBeEnabledAsync();
    }

    [Then("I see the error {string}")]
    public Task SeeError(string message)
    {
        return Expect(page.GetByText(message)).ToBeVisibleAsync();
    }

    private async Task FillNewProjectForm(string name)
    {
        await page.GotoAsync("projects/new");
        await NameField().FillAsync(name);
    }

    // Blazor navigates in-page after a create, without a load event, so poll the URL instead of waiting for navigation.
    private static Regex ProjectListUrl()
    {
        return new Regex("/projects$");
    }

    private ILocator NameField()
    {
        return page.GetByLabel("Name");
    }

    private ILocator ProjectItemNamed(string name)
    {
        return page.GetByRole(AriaRole.Region, new() { Name = name, Exact = true });
    }

    private ILocator CreateButton()
    {
        return page.GetByRole(AriaRole.Button, new() { Name = "Create" });
    }

    private static string Repeat(string character, int length)
    {
        return string.Concat(Enumerable.Repeat(character, length));
    }
}
