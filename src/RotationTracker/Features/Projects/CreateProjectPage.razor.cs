using RotationTracker.Domain;

namespace RotationTracker.Features.Projects;

public sealed partial class CreateProjectPage
{
    private readonly FormModel form = new();
    private string? error;
    private bool submitting;

    // Prerendered markup can't submit; inputs unlock once the circuit is live.
    private bool Locked => !RendererInfo.IsInteractive || submitting;

    private async Task Submit()
    {
        if (submitting)
        {
            return;
        }

        submitting = true;
        error = Describe(await Handler.Handle(form.Name));
        submitting = error is null;

        if (error is null)
        {
            Navigation.NavigateTo("projects");
        }
    }

    private static string? Describe(CreateProjectResult result)
    {
        return result switch
        {
            ProjectCreated => null,
            ProjectNameRequired => "Project name is required.",
            ProjectNameNotPrintableAscii => "Project name may only contain ASCII letters, digits, spaces and punctuation.",
            ProjectNameTooLong e => $"Project name must be at most {e.MaxLength} characters.",
            DuplicateProjectName e => $"A project named '{e.Name}' already exists.",
        };
    }

    private sealed class FormModel
    {
        public string Name { get; set; } = "";
    }
}
