using Microsoft.EntityFrameworkCore;
using Npgsql;
using RotationTracker.Domain;
using RotationTracker.Infrastructure;

namespace RotationTracker.Features.Services;

public sealed record ServiceCreated(Guid ServiceId);

public sealed record ProjectNotFound;

public sealed record DuplicateServiceName(string Name, string ProjectName);

public union CreateServiceResult(ServiceCreated, ProjectNotFound, ServiceNameRequired, ServiceNameHasControlCharacters, ServiceNameTooLong, ServiceDescriptionHasControlCharacters, ServiceDescriptionTooLong, DuplicateServiceName);

public sealed class CreateServiceHandler(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<CreateServiceResult> Handle(Guid projectId, string name, string? description, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var projectName = await db.Projects.Where(p => p.Id == projectId).Select(p => p.Name).SingleOrDefaultAsync(ct);
        if (projectName is null)
        {
            return new ProjectNotFound();
        }

        return Service.Create(projectId, name, description) switch
        {
            Service service => await Save(db, service, projectName, ct),
            ServiceNameRequired error => error,
            ServiceNameHasControlCharacters error => error,
            ServiceNameTooLong error => error,
            ServiceDescriptionHasControlCharacters error => error,
            ServiceDescriptionTooLong error => error,
        };
    }

    private static async Task<CreateServiceResult> Save(AppDbContext db, Service service, string projectName, CancellationToken ct)
    {
        var duplicate = new DuplicateServiceName(service.Name, projectName);
        if (await db.Services.AnyAsync(s => s.ProjectId == service.ProjectId && s.Name == service.Name, ct))
        {
            return duplicate;
        }

        db.Services.Add(service);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return duplicate;
        }

        return new ServiceCreated(service.Id);
    }

    // The check above misses a concurrent create of the same name; the unique index catches it.
    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_Services_ProjectId_Name",
        };
    }
}
