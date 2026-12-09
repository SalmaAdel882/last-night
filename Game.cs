using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using THE_LAST_NIGHT.Demo;
using THE_LAST_NIGHT.Graphics;
using THE_LAST_NIGHT.Systems;
using THE_LAST_NIGHT.UI;

namespace THE_LAST_NIGHT;

/// <summary>
/// The main game window and game loop.
/// OpenTK calls OnLoad once, then OnUpdateFrame + OnRenderFrame repeatedly.
/// </summary>
public class Game : GameWindow
{
    public const int StartWidth = 1280;
    public const int StartHeight = 720;
    private const string BaseTitle = "THE LAST NIGHT - One Night. Five Nightmares. Can You Survive?";

    /// <summary>Current screen/mode of the game.</summary>
    public GameState State => _screens?.State ?? GameState.MainMenu;

    private Renderer _renderer = null!;
    private ShapeRenderer _shapes = null!;

    private AudioManager _audio = null!;
    private ScreenManager _screens = null!;

    // 5 = the game. 4, 3, 2 = old demos (TAB switches between them).
    private int _scene = 5;
    private readonly Phase4Demo _movementDemo = new();

    // Total seconds since the game started (used for animation).
    private float _totalTime;

    // Used to calculate FPS once per second.
    private double _fpsTimer;
    private int _frameCount;
    private int _fps;

    public Game()
        : base(
            new GameWindowSettings
            {
                UpdateFrequency = 60.0
            },
            new NativeWindowSettings
            {
                ClientSize = new Vector2i(StartWidth, StartHeight),
                Title = BaseTitle,
                APIVersion = new Version(3, 3),
                Profile = ContextProfile.Core,
                Flags = ContextFlags.ForwardCompatible,
                NumberOfSamples = 4
            })
    {
        VSync = VSyncMode.On;
    }

    /// <summary>Called once after the window and OpenGL context are created.</summary>
    protected override void OnLoad()
    {
        base.OnLoad();

        Console.WriteLine($"OpenGL Version : {GL.GetString(StringName.Version)}");
        Console.WriteLine($"GPU            : {GL.GetString(StringName.Renderer)}");
        Console.WriteLine($"GLSL Version   : {GL.GetString(StringName.ShadingLanguageVersion)}");

        GL.ClearColor(0.03f, 0.0f, 0.02f, 1.0f);

        // Transparency (fog, glow, UI)
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
        GL.Enable(EnableCap.Multisample);

        // Create the renderer (loads and compiles the shaders)
        _renderer = new Renderer();
        _renderer.Initialize();
        _shapes = new ShapeRenderer(_renderer);
        _renderer.ResizeViewport(FramebufferSize.X, FramebufferSize.Y);

        _audio = new AudioManager();
        _screens = new ScreenManager(_audio);
    }

    /// <summary>Called 60 times per second: game logic and input go here.</summary>
    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);

        float deltaTime = (float)args.Time;
        _totalTime += deltaTime;

        UpdateFps(args.Time);

        if (!IsFocused)
        {
            _screens.PauseIfPlaying();
            return;
        }

        // TAB switches between the scenes: 5 -> 4 -> 3 -> 2 -> 5
        if (KeyboardState.IsKeyPressed(Keys.Tab))
        {
            _screens.PauseIfPlaying();
            _scene = _scene == 2 ? 5 : _scene - 1;
        }

        // H shows or hides the collision boxes.
        if (KeyboardState.IsKeyPressed(Keys.H))
        {
            _movementDemo.ShowHitboxes = !_movementDemo.ShowHitboxes;
            _screens.Levels.ToggleHitboxes();
        }

        // Limit deltaTime so a lag spike cannot push the player through walls.
        float step = MathF.Min(deltaTime, 0.05f);
        InputFrame input = InputManager.Read(KeyboardState, MouseState, ClientSize);

        if (_scene == 5)
        {
            _screens.Update(step, input);
            if (_screens.ExitRequested) Close();
        }
        else if (_scene == 4)
        {
            _movementDemo.Update(step, input.Direction);
        }
    }

    /// <summary>Called every frame: all drawing goes here.</summary>
    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);

        GL.Clear(ClearBufferMask.ColorBufferBit);

        // ---- Drawing ----
        _renderer.Begin();

        if (_scene == 5)
            _screens.Draw(_renderer, _shapes);
        else if (_scene == 4)
            _movementDemo.Draw(_renderer, _shapes);
        else if (_scene == 3)
            Phase3Demo.Draw(_renderer, _shapes, _totalTime);
        else
            Phase2Demo.Draw(_shapes, _totalTime);

        SwapBuffers();
    }

    /// <summary>Called when the window is resized.</summary>
    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        _renderer?.ResizeViewport(FramebufferSize.X, FramebufferSize.Y);
    }

    protected override void OnUnload()
    {
        base.OnUnload();
        _audio.Dispose();
        _renderer.Dispose();
        Console.WriteLine("Game closed. Goodbye.");
    }

    private void UpdateFps(double frameTime)
    {
        _frameCount++;
        _fpsTimer += frameTime;

        if (_fpsTimer >= 1.0)
        {
            _fps = _frameCount;
            _frameCount = 0;
            _fpsTimer -= 1.0;
            Title = $"THE LAST NIGHT | FPS: {_fps} | State: {State}";
        }
    }
}