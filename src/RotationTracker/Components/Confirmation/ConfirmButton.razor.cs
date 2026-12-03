using Microsoft.AspNetCore.Components;

namespace RotationTracker.Components.Confirmation;

// ADR 0010: a destructive button. It must sit inside a ConfirmScope, which has at most one armed button.
public sealed partial class ConfirmButton : IDisposable
{
    [CascadingParameter]
    public ConfirmationContext? Scope { get; set; }

    private ConfirmationContext Confirmation => Scope ?? throw new InvalidOperationException("A ConfirmButton must sit inside a ConfirmScope.");

    [Parameter, EditorRequired]
    public Guid Key { get; set; }

    [Parameter, EditorRequired]
    public string Label { get; set; } = "";

    [Parameter, EditorRequired]
    public string ConfirmLabel { get; set; } = "";

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public EventCallback OnConfirm { get; set; }

    private bool Armed => Confirmation.IsArmed(Key);

    // Prerendered markup can't act; the button unlocks once the circuit is live.
    private bool Locked => !RendererInfo.IsInteractive || Disabled;

    // aria-disabled, not disabled: a disabled button loses keyboard focus, so Enter could not confirm.
    private string? Pending => Confirmation.IsPending(Key) ? "true" : null;

    protected override void OnInitialized()
    {
        Confirmation.Changed += OnChanged;
    }

    public void Dispose()
    {
        Confirmation.Changed -= OnChanged;
    }

    // Arming one button must re-render the others, and timers fire off the renderer's thread.
    private void OnChanged()
    {
        _ = InvokeAsync(StateHasChanged);
    }

    private async Task Click()
    {
        if (Locked)
        {
            return;
        }

        if (!Confirmation.IsArmed(Key))
        {
            Confirmation.Arm(Key);
            return;
        }

        if (Confirmation.TryConfirm(Key))
        {
            await OnConfirm.InvokeAsync();
        }
    }
}
