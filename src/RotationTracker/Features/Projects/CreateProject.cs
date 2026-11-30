using Microsoft.EntityFrameworkCore;
using Npgsql;
using RotationTracker.Domain;
using RotationTracker.Infrastructure;

namespace RotationTracker.Features.Projects;

public sealed record ProjectCreated(Guid ProjectId);

public sealed record DuplicateProjectName(string Name);

public union CreateProjectResult(ProjectCreated, ProjectNameRequired, ProjectNameNotPrintableAscii, ProjectNameTooLong, DuplicateProjectName);

public sealed class CreateProjectHandler(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<CreateProjectResult> Handle(string name, CancellationToken ct = default)
    {
        return Project.Create(name) switch
        {
            Project project => await Save(project, ct),
            ProjectNameRequired error => error,
            ProjectNameNotPrintableAscii error => error,
            ProjectNameTooLong error => error,
        };
    }

    private async Task<CreateProjectResult> Save(Project project, CancellationToken ct)
    {
        var duplicate = new DuplicateProjectName(project.Name);
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        if (await db.Projects.AnyAsync(p => p.Name == project.Name, ct))
        {
            return duplicate;
        }

        db.Projects.Add(project);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return duplicate;
        }

        return new ProjectCreated(project.Id);
    }

    // The check above misses a concurrent create of the same name; the unique index catches it.
    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_Projects_Name",
        };
    }
}
