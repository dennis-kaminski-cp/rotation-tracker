using Microsoft.EntityFrameworkCore;
using RotationTracker.Infrastructure;

namespace RotationTracker.Features.Projects;

public sealed record ServiceDeleted;

public sealed record ServiceAlreadyGone;

public union DeleteServiceResult(ServiceDeleted, ServiceAlreadyGone);

public sealed class DeleteServiceHandler(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<DeleteServiceResult> Handle(Guid serviceId, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        if (await db.Services.Where(s => s.Id == serviceId).ExecuteDeleteAsync(ct) == 0)
        {
            return new ServiceAlreadyGone();
        }

        return new ServiceDeleted();
    }
}
