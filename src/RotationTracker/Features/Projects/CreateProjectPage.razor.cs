using RotationTracker.Domain;

namespace RotationTracker.Features.Projects;

public sealed partial class CreateProjectPage
{
    private readonly FormModel form = new();
    private string? error;

    private async Task Submit()
    {
        error = await Handler.Handle(form.Name) switch
        {
            ProjectCreated => null,
            ProjectNameRequired => "Project name is required.",
            ProjectNameNotPrintableAscii => "Project name may only contain ASCII letters, digits, spaces and punctuation.",
            ProjectNameTooLong e => $"Project name must be at most {e.MaxLength} characters.",
            DuplicateProjectName e => $"A project named '{e.Name}' already exists.",
        };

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
