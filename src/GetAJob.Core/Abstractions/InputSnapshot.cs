namespace GetAJob.Core.Abstractions;

public readonly record struct InputSnapshot(
    bool Left,
    bool Right,
    bool Up,
    bool Down,
    bool ToggleInventory = false,
    bool ToggleContainer = false)
{
    public static InputSnapshot None => default;
}
