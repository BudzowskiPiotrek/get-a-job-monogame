using GetAJob.Core.Abstractions;
using Microsoft.Xna.Framework.Input;

namespace GetAJob.Game.Input;

public sealed class KeyboardInputSource : IInputSource
{
    public InputSnapshot Read()
    {
        var keyboard = Keyboard.GetState();

        return new InputSnapshot(
            Left: keyboard.IsKeyDown(Keys.A) || keyboard.IsKeyDown(Keys.Left),
            Right: keyboard.IsKeyDown(Keys.D) || keyboard.IsKeyDown(Keys.Right),
            Up: keyboard.IsKeyDown(Keys.W) || keyboard.IsKeyDown(Keys.Up),
            Down: keyboard.IsKeyDown(Keys.S) || keyboard.IsKeyDown(Keys.Down));
    }
}
