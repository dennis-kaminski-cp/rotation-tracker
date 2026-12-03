using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Reqnroll;
using static Microsoft.Playwright.Assertions;

namespace RotationTracker.E2E.Features.Services;

[Binding]
public sealed class ServiceSteps(IPage page)
{
    [Given("project {string} has a service named {string}")]
    public async Task ServiceExists(string project, string name)
    {
        await CreateService(name, project);
        await Expect(page).ToHaveURLAsync(ProjectListUrl());
    }

    [When("I create a service named {string} in project {string}")]
    public Task CreateService(string name, string project)
    {
        return CreateServiceWithDescription(name, "", project);
    }

    [When("I create a service named {string} with description {string} in project {string}")]
    public async Task CreateServiceWithDescription(string name, string description, string project)
    {
        await page.GotoAsync("projects");
        await ProjectSection(page, project).GetByRole(AriaRole.Link, new() { Name = "Add service" }).ClickAsync();
        await page.GetByLabel("Name").FillAsync(name);
        await page.GetByLabel("Description").FillAsync(description);
        await page.GetByRole(AriaRole.Button, new() { Name = "Create" }).ClickAsync();
    }

    [When("I create a service named {string} with a {int}-character description in project {string}")]
    public Task CreateServiceWithLongDescription(string name, int length, string project)
    {
        return CreateServiceWithDescription(name, new string('x', length), project);
    }

    [Then("project {string} lists the service {string}")]
    public Task ProjectListsService(string project, string name)
    {
        return Expect(ServiceItem(page, project, name)).ToBeVisibleAsync();
    }

    [Then("project {string} lists the service {string} with description {string}")]
    public Task ProjectListsServiceWithDescription(string project, string name, string description)
    {
        return Expect(ServiceItem(page, project, name).Filter(new() { HasText = description })).ToBeVisibleAsync();
    }

    [Then("project {string} lists the service {string} after reloading")]
    public async Task ProjectListsServiceAfterReload(string project, string name)
    {
        await page.GotoAsync("projects");
        await ProjectListsService(project, name);
    }

    [Then("project {string} does not list the service {string}")]
    public Task ProjectDoesNotListService(string project, string name)
    {
        return Expect(ServiceItem(page, project, name)).ToHaveCountAsync(0);
    }

    [Then("project {string} lists no services")]
    public async Task ProjectListsNoServices(string project)
    {
        await Expect(ProjectSection(page, project).GetByText("No services yet.")).ToBeVisibleAsync();
        await Expect(ProjectSection(page, project).GetByRole(AriaRole.Listitem)).ToHaveCountAsync(0);
    }

    [Given("I am on the projects list")]
    public Task OnProjectsList()
    {
        return OpenProjectsList(page);
    }

    [Given("I deleted the service {string} from project {string}")]
    [When("I delete the service {string} from project {string} and confirm")]
    public Task DeleteService(string name, string project)
    {
        return DeleteOn(page, project, name);
    }

    [Given("the service {string} in project {string} was deleted in another tab")]
    public async Task DeletedInAnotherTab(string name, string project)
    {
        var other = await page.Context.NewPageAsync();
        await OpenProjectsList(other);
        await DeleteOn(other, project, name);
        await other.CloseAsync();
    }

    [When("I click delete on the service {string} in project {string}")]
    public async Task ClickDelete(string name, string project)
    {
        await DeleteButton(page, project, name, "Delete").ClickAsync();
        await Expect(DeleteButton(page, project, name, "Confirm delete")).ToBeVisibleAsync();
    }

    [When("I double-click delete on the service {string} in project {string}")]
    public Task DoubleClickDelete(string name, string project)
    {
        return DeleteButton(page, project, name, "Delete").DblClickAsync();
    }

    // The armed button must still be there well before the 5 seconds run out, so an early expiry fails.
    [When("I do not confirm within 5 seconds")]
    public async Task DoNotConfirm()
    {
        await page.WaitForTimeoutAsync(3_500);
        await Expect(page.GetByRole(AriaRole.Button, new() { Name = "Confirm delete", Exact = true })).ToBeVisibleAsync(new() { Timeout = 500 });
    }

    [When("I wait {int} seconds")]
    public Task Wait(int seconds)
    {
        return page.WaitForTimeoutAsync(seconds * 1_000);
    }

    [Then("the service {string} in project {string} shows {string} again")]
    public Task ShowsAgain(string name, string project, string label)
    {
        return Expect(DeleteButton(page, project, name, label)).ToBeVisibleAsync(new() { Timeout = 10_000 });
    }

    [Then("the service {string} in project {string} shows {string}")]
    public Task Shows(string name, string project, string label)
    {
        return Expect(DeleteButton(page, project, name, label)).ToBeVisibleAsync();
    }

    [Then("I see an error that the description is too long")]
    public Task SeeDescriptionTooLong()
    {
        return Expect(page.GetByText("Description must be at most 500 characters.")).ToBeVisibleAsync();
    }

    // Blazor navigates in-page after a create, without a load event, so poll the URL instead of waiting for navigation.
    private static Regex ProjectListUrl()
    {
        return new Regex("/projects$");
    }

    // Delete buttons stay disabled until the page is interactive; waiting for one means the page is ready.
    private static async Task OpenProjectsList(IPage tab)
    {
        await tab.GotoAsync("projects");
        await Expect(tab.GetByRole(AriaRole.Button, new() { Name = "Delete", Exact = true }).First).ToBeEnabledAsync();
    }

    // Never navigates: it acts on the list already open and waits until the row is gone.
    private static async Task DeleteOn(IPage tab, string project, string name)
    {
        await DeleteButton(tab, project, name, "Delete").ClickAsync();
        await DeleteButton(tab, project, name, "Confirm delete").ClickAsync();
        await Expect(ServiceItem(tab, project, name)).ToHaveCountAsync(0);
    }

    private static ILocator DeleteButton(IPage tab, string project, string name, string label)
    {
        return ServiceItem(tab, project, name).GetByRole(AriaRole.Button, new() { Name = label, Exact = true });
    }

    private static ILocator ProjectSection(IPage tab, string project)
    {
        return tab.GetByRole(AriaRole.Region, new() { Name = project, Exact = true });
    }

    private static ILocator ServiceItem(IPage tab, string project, string name)
    {
        return ProjectSection(tab, project).GetByRole(AriaRole.Listitem).Filter(new() { Has = tab.GetByText(name, new() { Exact = true }) });
    }
}
