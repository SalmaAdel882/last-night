using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Systems;

/// <summary>Everything the player did in one frame.</summary>
public readonly record struct InputFrame(
    Vector2 Direction, Vector2 Mouse, bool MouseMoved, bool Click,
    bool Confirm, bool Back, bool Up, bool Down,
    bool Interact, bool Restart, bool Mute, bool Skip);

/// <summary>Translates keyboard and mouse into game actions.</summary>
public static class InputManager
{
    /// <summary>
    /// Direction from WASD or the arrow keys. The length is 1 (or 0),
    /// so diagonal movement is not faster than straight movement.
    /// </summary>
    public static Vector2 GetMoveDirection(KeyboardState keyboard)
    {
        Vector2 direction = Vector2.Zero;

        if (keyboard.IsKeyDown(Keys.W) || keyboard.IsKeyDown(Keys.Up)) direction.Y -= 1;
        if (keyboard.IsKeyDown(Keys.S) || keyboard.IsKeyDown(Keys.Down)) direction.Y += 1;
        if (keyboard.IsKeyDown(Keys.A) || keyboard.IsKeyDown(Keys.Left)) direction.X -= 1;
        if (keyboard.IsKeyDown(Keys.D) || keyboard.IsKeyDown(Keys.Right)) direction.X += 1;

        return direction == Vector2.Zero ? direction : direction.Normalized();
    }

    public static InputFrame Read(KeyboardState keyboard, MouseState mouse, Vector2i windowSize)
    {
        bool Pressed(Keys key) => keyboard.IsKeyPressed(key);

        bool click = mouse.IsButtonDown(MouseButton.Left) && !mouse.WasButtonDown(MouseButton.Left);
        bool moved = mouse.Position != mouse.PreviousPosition;

        return new InputFrame(
            GetMoveDirection(keyboard),
            ToGameCoordinates(mouse.Position, windowSize), moved, click,
            Confirm: Pressed(Keys.Enter) || Pressed(Keys.Space),
            Back: Pressed(Keys.Escape),
            Up: Pressed(Keys.W) || Pressed(Keys.Up),
            Down: Pressed(Keys.S) || Pressed(Keys.Down),
            Interact: Pressed(Keys.E),
            Restart: Pressed(Keys.R),
            Mute: Pressed(Keys.M),
            Skip: Pressed(Keys.N));
    }

    /// <summary>Window pixels to the 1280x720 game world (handles the black bars).</summary>
    private static Vector2 ToGameCoordinates(Vector2 mouse, Vector2i window)
    {
        float scale = MathF.Min((float)window.X / Renderer.VirtualWidth,
                                (float)window.Y / Renderer.VirtualHeight);
        if (scale <= 0f) return Vector2.Zero;

        var offset = new Vector2(window.X - Renderer.VirtualWidth * scale,
                                 window.Y - Renderer.VirtualHeight * scale) / 2f;
        return (mouse - offset) / scale;
    }
}
