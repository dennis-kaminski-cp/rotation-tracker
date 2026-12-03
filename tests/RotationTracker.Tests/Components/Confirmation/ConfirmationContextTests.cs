using Microsoft.Extensions.Time.Testing;
using RotationTracker.Components.Confirmation;

namespace RotationTracker.Tests.Components.Confirmation;

public sealed class ConfirmationContextTests : IDisposable
{
    private static readonly Guid First = Guid.CreateVersion7();
    private static readonly Guid Second = Guid.CreateVersion7();

    private readonly FakeTimeProvider time = new();
    private readonly ConfirmationContext confirmation;

    public ConfirmationContextTests()
    {
        confirmation = new ConfirmationContext(time);
    }

    public void Dispose()
    {
        confirmation.Dispose();
    }

    [Fact]
    public void Arm_ArmsTheKeyButIsNotReadyYet()
    {
        confirmation.Arm(First);

        Assert.True(confirmation.IsArmed(First));
        Assert.True(confirmation.IsPending(First));
    }

    [Fact]
    public void TryConfirm_IsIgnoredBefore500Milliseconds()
    {
        confirmation.Arm(First);
        time.Advance(TimeSpan.FromMilliseconds(499));

        Assert.False(confirmation.TryConfirm(First));
        Assert.True(confirmation.IsArmed(First));
    }

    [Fact]
    public void TryConfirm_SucceedsAfter500MillisecondsAndDisarms()
    {
        confirmation.Arm(First);
        time.Advance(TimeSpan.FromMilliseconds(500));

        Assert.False(confirmation.IsPending(First));
        Assert.True(confirmation.TryConfirm(First));
        Assert.False(confirmation.IsArmed(First));
    }

    [Fact]
    public void Arm_ExpiresAfter5Seconds()
    {
        confirmation.Arm(First);
        time.Advance(TimeSpan.FromMilliseconds(4_999));
        Assert.True(confirmation.IsArmed(First));

        time.Advance(TimeSpan.FromMilliseconds(1));

        Assert.False(confirmation.IsArmed(First));
        Assert.False(confirmation.TryConfirm(First));
    }

    [Fact]
    public void TryConfirm_FailsForAKeyThatIsNotArmed()
    {
        confirmation.Arm(First);
        time.Advance(TimeSpan.FromSeconds(1));

        Assert.False(confirmation.TryConfirm(Second));
        Assert.True(confirmation.IsArmed(First));
    }

    [Fact]
    public void Arm_AnotherKeyDisarmsTheFirst()
    {
        confirmation.Arm(First);
        confirmation.Arm(Second);

        Assert.False(confirmation.IsArmed(First));
        Assert.True(confirmation.IsArmed(Second));
    }

    [Fact]
    public void Arm_AStaleTimerDoesNotDisarmANewerArm()
    {
        confirmation.Arm(First);
        time.Advance(TimeSpan.FromSeconds(3));
        confirmation.Arm(Second);
        time.Advance(TimeSpan.FromSeconds(3));

        Assert.True(confirmation.IsArmed(Second));
        Assert.True(confirmation.TryConfirm(Second));
    }

    [Fact]
    public void Changed_FiresWhenArmedReadyAndExpired()
    {
        var changes = 0;
        confirmation.Changed += () => changes++;

        confirmation.Arm(First);
        time.Advance(TimeSpan.FromSeconds(5));

        Assert.Equal(3, changes);
    }

    [Fact]
    public void Changed_FiresWhenConfirmed()
    {
        confirmation.Arm(First);
        time.Advance(TimeSpan.FromSeconds(1));
        var changes = 0;
        confirmation.Changed += () => changes++;

        confirmation.TryConfirm(First);

        Assert.Equal(1, changes);
    }

    [Fact]
    public void Dispose_StopsTheTimers()
    {
        var changes = 0;
        confirmation.Changed += () => changes++;

        confirmation.Arm(First);
        changes = 0;
        confirmation.Dispose();
        time.Advance(TimeSpan.FromSeconds(5));

        Assert.Equal(0, changes);
    }
}
