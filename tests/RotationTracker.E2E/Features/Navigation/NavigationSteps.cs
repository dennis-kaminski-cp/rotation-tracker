using Microsoft.Playwright;
using Reqnroll;
using static Microsoft.Playwright.Assertions;

namespace RotationTracker.E2E.Features.Navigation;

[Binding]
public sealed class NavigationSteps(IPage page)
{
    [Given("I am on the new project page")]
    public Task OnNewProjectPage()
    {
        return page.GotoAsync("projects/new");
    }

    [When("I open a page that doesn't exist")]
    public Task OpenUnknownPage()
    {
        return page.GotoAsync("does-not-exist");
    }

    [When("I follow {string} in the navigation")]
    public Task FollowNavLink(string name)
    {
        return NavLink(name).ClickAsync();
    }

    [Then("I see {string} in the app bar")]
    public Task SeeInAppBar(string text)
    {
        return Expect(page.GetByRole(AriaRole.Banner).GetByText(text)).ToBeVisibleAsync();
    }

    [Then("I see {string} in the navigation")]
    public Task SeeInNavigation(string name)
    {
        return Expect(NavLink(name)).ToBeVisibleAsync();
    }

    [Then("the browser tab shows {string}")]
    public Task BrowserTabShows(string title)
    {
        return Expect(page).ToHaveTitleAsync(title);
    }

    [Then("I see the project list")]
    public Task SeeProjectList()
    {
        return Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Projects", Level = 1 })).ToBeVisibleAsync();
    }

    private ILocator NavLink(string name)
    {
        return page.GetByRole(AriaRole.Navigation, new() { Name = "Main" }).GetByRole(AriaRole.Link, new() { Name = name });
    }
}
