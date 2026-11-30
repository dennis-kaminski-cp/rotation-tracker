using RotationTracker.Domain;

namespace RotationTracker.Features.Projects;

public sealed partial class CreateProjectPage
{
    private readonly FormModel form = new();
    private string? error;
    private bool submitting;

    private void ClearError()
    {
        error = null;
    }

    private async Task Submit()
    {
        if (submitting)
        {
            return;
        }

        submitting = true;
        try
        {
            error = await Handler.Handle(form.Name) switch
            {
                ProjectCreated => null,
                ProjectNameRequired => "Project name is required.",
                ProjectNameTooLong e => $"Project name must be at most {e.MaxLength} characters.",
                DuplicateProjectName e => $"A project named '{e.Name}' already exists.",
            };
        }
        finally
        {
            submitting = false;
        }

        if (error is null)
        {
            Navigation.NavigateTo("projects");
        }
    }

    private sealed class FormModel
    {
        public string Name { get; set; } = "";
    }
}
