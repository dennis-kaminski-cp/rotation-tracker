using Microsoft.AspNetCore.Components;

namespace RotationTracker.Components.Confirmation;

// Owns one ConfirmationContext for the ConfirmButtons inside it: at most one of them is armed.
public sealed partial class ConfirmScope : IDisposable
{
    private ConfirmationContext confirmation = null!;

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    protected override void OnInitialized()
    {
        confirmation = new ConfirmationContext(Time);
    }

    public void Dispose()
    {
        confirmation.Dispose();
    }
}
