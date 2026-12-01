using Microsoft.EntityFrameworkCore;

namespace RotationTracker.Features.Projects;

public sealed partial class ListProjectsPage
{
    private List<ProjectRow> projects = [];

    protected override async Task OnInitializedAsync()
    {
        await using var db = await DbFactory.CreateDbContextAsync();
        var services = (await db.Services.OrderBy(s => s.Name).Select(s => new { s.ProjectId, s.Name, s.Description }).ToListAsync())
            .ToLookup(s => s.ProjectId, s => new ServiceRow(s.Name.Value, s.Description));
        var all = await db.Projects.OrderBy(p => p.Name).Select(p => new { p.Id, p.Name }).ToListAsync();
        projects = [.. all.Select(p => new ProjectRow(p.Id, p.Name.Value, [.. services[p.Id]]))];
    }

    private sealed record ProjectRow(Guid Id, string Name, List<ServiceRow> Services);

    private sealed record ServiceRow(string Name, string? Description);
}
