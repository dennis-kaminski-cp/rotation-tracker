using System.ComponentModel.DataAnnotations;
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
        [Required, StringLength(Project.NameMaxLength)]
        public string Name { get; set; } = "";
    }
}
