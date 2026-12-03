using Microsoft.EntityFrameworkCore;
using RotationTracker.Domain;
using RotationTracker.Infrastructure;

namespace RotationTracker.Features.Projects;

public sealed record ProjectCreated(Guid ProjectId);

public sealed record DuplicateProjectName(string Name);

public union CreateProjectResult(ProjectCreated, NameRequired, NameNotPrintableAscii, NameTooLong, DuplicateProjectName);

public sealed class CreateProjectHandler(IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task<CreateProjectResult> Handle(string name, CancellationToken ct = default)
    {
        return Project.Create(name) switch
        {
            Project project => await Save(project, ct),
            NameRequired error => error,
            NameNotPrintableAscii error => error,
            NameTooLong error => error,
        };
    }

    private async Task<CreateProjectResult> Save(Project project, CancellationToken ct)
    {
        var duplicate = new DuplicateProjectName(project.Name.Value);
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
        catch (DbUpdateException ex) when (ex.IsUniqueViolation("IX_Projects_Name"))
        {
            return duplicate;
        }

        return new ProjectCreated(project.Id);
    }
}
