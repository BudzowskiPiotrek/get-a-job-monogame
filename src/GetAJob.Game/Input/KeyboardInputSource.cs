using GetAJob.Core.Abstractions;
using Microsoft.Xna.Framework.Input;

namespace GetAJob.Game.Input;

public sealed class KeyboardInputSource : IInputSource
{
    private KeyboardState? _previousKeyboardState;

    public InputSnapshot Read()
    {
        var keyboard = Keyboard.GetState();
        var wasInventoryKeyDown = _previousKeyboardState?.IsKeyDown(Keys.M) ?? false;
        var wasContainerKeyDown = _previousKeyboardState?.IsKeyDown(Keys.B) ?? false;
        var toggleInventory = keyboard.IsKeyDown(Keys.M) && !wasInventoryKeyDown;
        var toggleContainer = keyboard.IsKeyDown(Keys.B) && !wasContainerKeyDown;
        _previousKeyboardState = keyboard;

        return new InputSnapshot(
            Left: keyboard.IsKeyDown(Keys.A) || keyboard.IsKeyDown(Keys.Left),
            Right: keyboard.IsKeyDown(Keys.D) || keyboard.IsKeyDown(Keys.Right),
            Up: keyboard.IsKeyDown(Keys.W) || keyboard.IsKeyDown(Keys.Up),
            Down: keyboard.IsKeyDown(Keys.S) || keyboard.IsKeyDown(Keys.Down),
            ToggleInventory: toggleInventory,
            ToggleContainer: toggleContainer);
    }
}
