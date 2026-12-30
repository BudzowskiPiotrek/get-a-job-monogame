using GetAJob.Core.Abstractions;
using GetAJob.Core.Domain.World;
using GetAJob.Game.Input;
using GetAJob.Game.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using XnaGame = Microsoft.Xna.Framework.Game;

namespace GetAJob.Game;

public sealed class GameHost : XnaGame
{
    private const int WindowSize = 768;
    private const float MaxDeltaTime = 0.1f;

    private readonly GraphicsDeviceManager _graphics;
    private readonly World _world = new();
    private readonly IInputSource _input = new KeyboardInputSource();

    private SpriteBatch? _spriteBatch;
    private WorldRenderer? _renderer;

    public GameHost()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = WindowSize,
            PreferredBackBufferHeight = WindowSize,
        };

        Window.Title = "Get a Job";
        Window.AllowUserResizing = false;
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _renderer = new WorldRenderer(GraphicsDevice, _spriteBatch);
    }

    protected override void Update(GameTime gameTime)
    {
        var deltaTime = MathF.Min((float)gameTime.ElapsedGameTime.TotalSeconds, MaxDeltaTime);
        _world.Update(_input.Read(), deltaTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(WorldRenderer.Background);

        _renderer?.Draw(_world);

        base.Draw(gameTime);
    }

    protected override void UnloadContent()
    {
        _renderer?.Dispose();
        _spriteBatch?.Dispose();
        base.UnloadContent();
    }
}
