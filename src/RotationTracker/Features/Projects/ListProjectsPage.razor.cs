using Microsoft.EntityFrameworkCore;

namespace RotationTracker.Features.Projects;

public sealed partial class ListProjectsPage : IDisposable
{
    // ADR 0010: a confirm needs a second click at least ConfirmAfter and at most ArmedFor after the first.
    private static readonly TimeSpan ConfirmAfter = TimeSpan.FromMilliseconds(500);
    private static readonly TimeSpan ArmedFor = TimeSpan.FromSeconds(5);

    private List<ProjectRow> projects = [];
    private Guid? armed;
    private bool confirmReady;
    private bool deleting;
    private CancellationTokenSource? arming;

    // Prerendered markup can't delete; buttons unlock once the circuit is live.
    private bool Locked => !RendererInfo.IsInteractive || deleting;

    protected override Task OnInitializedAsync()
    {
        return Load();
    }

    public void Dispose()
    {
        Disarm();
    }

    private async Task Load()
    {
        await using var db = await DbFactory.CreateDbContextAsync(CancellationToken.None);
        var services = (await db.Services.OrderBy(s => s.Name).Select(s => new { s.Id, s.ProjectId, s.Name, s.Description }).ToListAsync(CancellationToken.None))
            .ToLookup(s => s.ProjectId, s => new ServiceRow(s.Id, s.Name.Value, s.Description));
        var all = await db.Projects.OrderBy(p => p.Name).Select(p => new { p.Id, p.Name }).ToListAsync(CancellationToken.None);
        projects = [.. all.Select(p => new ProjectRow(p.Id, p.Name.Value, [.. services[p.Id]]))];
    }

    private bool IsArmed(Guid serviceId)
    {
        return armed == serviceId;
    }

    // aria-disabled, not disabled: a disabled button loses keyboard focus, so Enter could not confirm.
    private string? ConfirmPending(Guid serviceId)
    {
        return IsArmed(serviceId) && !confirmReady ? "true" : null;
    }

    private Task ClickDelete(Guid serviceId)
    {
        if (Locked)
        {
            return Task.CompletedTask;
        }

        return IsArmed(serviceId) ? Confirm(serviceId) : Arm(serviceId);
    }

    private async Task Arm(Guid serviceId)
    {
        Disarm();
        armed = serviceId;
        arming = new CancellationTokenSource();
        var token = arming.Token;

        if (!await Wait(ConfirmAfter, token))
        {
            return;
        }

        confirmReady = true;
        StateHasChanged();

        if (await Wait(ArmedFor - ConfirmAfter, token))
        {
            Disarm();
        }
    }

    private async Task Confirm(Guid serviceId)
    {
        if (!confirmReady || deleting)
        {
            return;
        }

        deleting = true;
        Disarm();
        try
        {
            var result = await Handler.Handle(serviceId, CancellationToken.None);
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

    private void Disarm()
    {
        arming?.Cancel();
        arming?.Dispose();
        arming = null;
        armed = null;
        confirmReady = false;
    }

    // False when cancelled: a re-arm, a confirm or leaving the page ends this wait without throwing.
    private async Task<bool> Wait(TimeSpan delay, CancellationToken token)
    {
        await Task.Delay(delay, Time, token).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing | ConfigureAwaitOptions.ContinueOnCapturedContext);
        return !token.IsCancellationRequested;
    }

    private sealed record ProjectRow(Guid Id, string Name, List<ServiceRow> Services);

    private sealed record ServiceRow(Guid Id, string Name, string? Description);
}
