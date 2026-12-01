using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using RotationTracker.Domain;

namespace RotationTracker.Features.Services;

public sealed partial class CreateServicePage
{
    private readonly FormModel form = new();
    private bool loaded;
    private string? projectName;
    private string? error;
    private bool submitting;

    [Parameter]
    public Guid ProjectId { get; set; }

    // Prerendered markup can't submit; inputs unlock once the circuit is live.
    private bool Locked => !RendererInfo.IsInteractive || submitting;

    protected override async Task OnInitializedAsync()
    {
        await using var db = await DbFactory.CreateDbContextAsync();
        projectName = (await db.Projects.Where(p => p.Id == ProjectId).Select(p => p.Name).SingleOrDefaultAsync())?.Value;
        loaded = true;
    }

    private async Task Submit()
    {
        if (submitting)
        {
            return;
        }

        submitting = true;
        error = Describe(await Handler.Handle(ProjectId, form.Name, form.Description));
        submitting = error is null;

        if (error is null)
        {
            Navigation.NavigateTo("projects");
        }
    }

    private static string? Describe(CreateServiceResult result)
    {
        return result switch
        {
            ServiceCreated => null,
            ProjectNotFound => "Project not found.",
            NameRequired => "Service name is required.",
            NameNotPrintableAscii => "Service name may only contain ASCII letters, digits, spaces and punctuation.",
            ServiceDescriptionHasControlCharacters => "Description may only contain printable characters, line breaks and tabs.",
            NameTooLong e => $"Service name must be at most {e.MaxLength} characters.",
            ServiceDescriptionTooLong e => $"Description must be at most {e.MaxLength} characters.",
            DuplicateServiceName e => $"A service named '{e.Name}' already exists in project '{e.ProjectName}'.",
        };
    }

    private sealed class FormModel
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
    }
}
