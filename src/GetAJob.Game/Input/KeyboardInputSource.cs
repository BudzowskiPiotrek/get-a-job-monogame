using GetAJob.Core.Abstractions;
using Microsoft.Xna.Framework.Input;

namespace GetAJob.Game.Input;

public sealed class KeyboardInputSource : IInputSource
{
    public InputSnapshot Read()
    {
        var keyboard = Keyboard.GetState();

        return new InputSnapshot(
            Left: keyboard.IsKeyDown(Keys.A),
            Right: keyboard.IsKeyDown(Keys.D),
            Up: keyboard.IsKeyDown(Keys.W),
            Down: keyboard.IsKeyDown(Keys.S));
    }
}
