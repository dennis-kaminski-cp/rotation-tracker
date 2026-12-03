namespace RotationTracker.Components.Confirmation;

// ADR 0010: a destructive button arms on the first click and acts on a second click
// at least ConfirmAfter and at most ArmedFor later. One armed key per instance; ConfirmScope owns one.
public sealed class ConfirmationContext(TimeProvider time) : IDisposable
{
    public static readonly TimeSpan ConfirmAfter = TimeSpan.FromMilliseconds(500);
    public static readonly TimeSpan ArmedFor = TimeSpan.FromSeconds(5);

    private readonly Lock gate = new();
    private Guid? armed;
    private bool ready;
    private int generation;
    private ITimer? readyTimer;
    private ITimer? expiryTimer;

    // Raised on every change of state, from a timer thread too: a component re-renders through InvokeAsync.
    public event Action? Changed;

    public bool IsArmed(Guid key)
    {
        lock (gate)
        {
            return armed == key;
        }
    }

    // Armed but too early to confirm: the button shows "Confirm" yet ignores clicks.
    public bool IsPending(Guid key)
    {
        lock (gate)
        {
            return armed == key && !ready;
        }
    }

    public void Arm(Guid key)
    {
        lock (gate)
        {
            StopTimers();
            armed = key;
            ready = false;
            var current = ++generation;
            readyTimer = time.CreateTimer(_ => OnTimer(current, expire: false), null, ConfirmAfter, Timeout.InfiniteTimeSpan);
            expiryTimer = time.CreateTimer(_ => OnTimer(current, expire: true), null, ArmedFor, Timeout.InfiniteTimeSpan);
        }

        Changed?.Invoke();
    }

    // True when the key is armed and ready: the caller acts, and the confirmation disarms.
    public bool TryConfirm(Guid key)
    {
        lock (gate)
        {
            if (armed != key || !ready)
            {
                return false;
            }

            Reset();
        }

        Changed?.Invoke();
        return true;
    }

    public void Dispose()
    {
        lock (gate)
        {
            Reset();
        }
    }

    private void OnTimer(int timerGeneration, bool expire)
    {
        lock (gate)
        {
            if (timerGeneration != generation)
            {
                return;
            }

            if (expire)
            {
                Reset();
            }
            else
            {
                ready = true;
            }
        }

        Changed?.Invoke();
    }

    private void Reset()
    {
        StopTimers();
        generation++;
        armed = null;
        ready = false;
    }

    private void StopTimers()
    {
        readyTimer?.Dispose();
        expiryTimer?.Dispose();
        readyTimer = null;
        expiryTimer = null;
    }
}
