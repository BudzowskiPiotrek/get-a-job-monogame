using GetAJob.Core.Abstractions;
using GetAJob.Core.Domain.Common;
using GetAJob.Core.Systems;

namespace GetAJob.Core.Tests;

public class MovementTests
{
    private const float DeltaTime = 0.5f;
    private const float ExpectedStep = GameSettings.MoveSpeed * DeltaTime;

    [Fact]
    public void NoInput_ProducesNoDisplacement()
    {
        var displacement = MovementSystem.GetDisplacement(InputSnapshot.None, DeltaTime);

        Assert.Equal(Vec2.Zero, displacement);
    }

    [Theory]
    [InlineData(true, false, false, false, -1f, 0f)]
    [InlineData(false, true, false, false, 1f, 0f)]
    [InlineData(false, false, true, false, 0f, -1f)]
    [InlineData(false, false, false, true, 0f, 1f)]
    public void SingleKey_MovesAlongItsAxis(
        bool left,
        bool right,
        bool up,
        bool down,
        float expectedX,
        float expectedY)
    {
        var input = new InputSnapshot(left, right, up, down);

        var displacement = MovementSystem.GetDisplacement(input, DeltaTime);

        AssertClose(new Vec2(expectedX * ExpectedStep, expectedY * ExpectedStep), displacement);
    }

    [Theory]
    [InlineData(true, false, true, false)]
    [InlineData(false, true, true, false)]
    [InlineData(true, false, false, true)]
    [InlineData(false, true, false, true)]
    public void DiagonalInput_HasSameMagnitudeAsSingleKey(bool left, bool right, bool up, bool down)
    {
        var input = new InputSnapshot(left, right, up, down);

        var displacement = MovementSystem.GetDisplacement(input, DeltaTime);

        AssertClose(ExpectedStep, displacement.Length);
        AssertClose(ExpectedStep / MathF.Sqrt(2f), MathF.Abs(displacement.X));
        AssertClose(ExpectedStep / MathF.Sqrt(2f), MathF.Abs(displacement.Y));
    }

    [Theory]
    [InlineData(true, true, false, false)]
    [InlineData(false, false, true, true)]
    [InlineData(true, true, true, true)]
    public void OppositeKeys_CancelEachOther(bool left, bool right, bool up, bool down)
    {
        var input = new InputSnapshot(left, right, up, down);

        var displacement = MovementSystem.GetDisplacement(input, DeltaTime);

        Assert.Equal(Vec2.Zero, displacement);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-0.5f)]
    public void NonPositiveDeltaTime_ProducesNoDisplacement(float deltaTime)
    {
        var input = new InputSnapshot(Left: false, Right: true, Up: false, Down: true);

        var displacement = MovementSystem.GetDisplacement(input, deltaTime);

        Assert.Equal(Vec2.Zero, displacement);
    }

    private static void AssertClose(Vec2 expected, Vec2 actual, float tolerance = 0.0001f)
    {
        AssertClose(expected.X, actual.X, tolerance);
        AssertClose(expected.Y, actual.Y, tolerance);
    }

    private static void AssertClose(float expected, float actual, float tolerance = 0.0001f)
    {
        Assert.InRange(actual, expected - tolerance, expected + tolerance);
    }
}
