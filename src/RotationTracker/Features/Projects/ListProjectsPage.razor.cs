using Microsoft.EntityFrameworkCore;
using RotationTracker.Components;

namespace RotationTracker.Features.Projects;

public sealed partial class ListProjectsPage : IDisposable
{
    private List<ProjectRow> projects = [];
    private ArmedConfirmation confirmation = null!;
    private bool deleting;

    protected override Task OnInitializedAsync()
    {
        confirmation = new ArmedConfirmation(Time);
        return Load();
    }

    public void Dispose()
    {
        confirmation.Dispose();
    }

    private async Task Load()
    {
        await using var db = await DbFactory.CreateDbContextAsync();
        var services = (await db.Services.OrderBy(s => s.Name).Select(s => new { s.Id, s.ProjectId, s.Name, s.Description }).ToListAsync())
            .ToLookup(s => s.ProjectId, s => new ServiceRow(s.Id, s.Name.Value, s.Description));
        var all = await db.Projects.OrderBy(p => p.Name).Select(p => new { p.Id, p.Name }).ToListAsync();
        projects = [.. all.Select(p => new ProjectRow(p.Id, p.Name.Value, [.. services[p.Id]]))];
    }

    private async Task Delete(Guid serviceId)
    {
        deleting = true;
        try
        {
            var result = await Handler.Handle(serviceId);
            await (result switch
            {
                ServiceDeleted => Load(),
                ServiceAlreadyGone => Load(),
            });
        }
        finally
        {
            deleting = false;
        }
    }

    private sealed record ProjectRow(Guid Id, string Name, List<ServiceRow> Services);

    private sealed record ServiceRow(Guid Id, string Name, string? Description);
}
