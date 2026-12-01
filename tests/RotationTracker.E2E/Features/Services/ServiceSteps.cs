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
        await ProjectSection(project).GetByRole(AriaRole.Link, new() { Name = "Add service" }).ClickAsync();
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
        return Expect(ServiceItem(project, name)).ToBeVisibleAsync();
    }

    [Then("project {string} lists the service {string} with description {string}")]
    public Task ProjectListsServiceWithDescription(string project, string name, string description)
    {
        return Expect(ServiceItem(project, name).Filter(new() { HasText = description })).ToBeVisibleAsync();
    }

    [Then("project {string} lists no services")]
    public async Task ProjectListsNoServices(string project)
    {
        await page.GotoAsync("projects");
        await Expect(ProjectSection(project).GetByText("No services yet.")).ToBeVisibleAsync();
        await Expect(ProjectSection(project).GetByRole(AriaRole.Listitem)).ToHaveCountAsync(0);
    }

    [Then("I see an error that the description is too long")]
    public Task SeeDescriptionTooLong()
    {
        return Expect(page.GetByText("The field Description must be a string with a maximum length of 500.")).ToBeVisibleAsync();
    }

    // Blazor navigates in-page after a create, without a load event, so poll the URL instead of waiting for navigation.
    private static Regex ProjectListUrl()
    {
        return new Regex("/projects$");
    }

    private ILocator ProjectSection(string project)
    {
        return page.GetByRole(AriaRole.Region, new() { Name = project, Exact = true });
    }

    private ILocator ServiceItem(string project, string name)
    {
        return ProjectSection(project).GetByRole(AriaRole.Listitem).Filter(new() { Has = page.GetByText(name, new() { Exact = true }) });
    }
}
