using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;
using THE_LAST_NIGHT.Objects;
using THE_LAST_NIGHT.Systems;

namespace THE_LAST_NIGHT.Demo;

/// <summary>A test room for movement, collision and animation.</summary>
public sealed class Phase4Demo
{
    private readonly Player _player = new(new Vector2(120, 360));
    private readonly PatrolCart _cart = new(new Vector2(750, 360));
    private bool _inDanger;
    private float _time;

    /// <summary>Press H to see the collision boxes.</summary>
    public bool ShowHitboxes { get; set; }

    private readonly Box[] _walls =
    {
        // Room borders
        new(0, 0, 1280, 20), new(0, 700, 1280, 20),
        new(0, 0, 20, 720),  new(1260, 0, 20, 720),
        // Furniture
        new(260, 120, 180, 80), new(260, 520, 180, 80),
        new(600, 250, 60, 220), new(850, 80, 80, 200),
        new(900, 500, 200, 60),
    };

    public void Update(float deltaTime, Vector2 moveDirection)
    {
        _time += deltaTime;
        _player.Update(deltaTime);
        _player.Move(deltaTime, moveDirection, _walls);
        _cart.Update(deltaTime);
        _inDanger = _player.Bounds.Intersects(_cart.Bounds);
    }

    public void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        renderer.SetModel(Matrix4.Identity);

        // Floor tiles (GL_LINES)
        var grid = new Vector4(1f, 1f, 1f, 0.07f);
        for (int x = 80; x < 1280; x += 80)
            shapes.DrawLine(new Vector2(x, 0), new Vector2(x, 720), grid);
        for (int y = 80; y < 720; y += 80)
            shapes.DrawLine(new Vector2(0, y), new Vector2(1280, y), grid);

        foreach (Box wall in _walls)
        {
            var corner = new Vector2(wall.X, wall.Y);
            shapes.DrawRect(corner, wall.Width, wall.Height, new Vector4(0.22f, 0.18f, 0.25f, 1f));
            shapes.DrawRect(corner, wall.Width, wall.Height, new Vector4(0.6f, 0.5f, 0.7f, 1f), false);
        }

        _cart.Draw(renderer, shapes);
        _player.Draw(renderer, shapes);

        renderer.SetModel(Matrix4.Identity);

        if (ShowHitboxes)
        {
            DrawBox(shapes, _player.Bounds);
            DrawBox(shapes, _cart.Bounds);
        }

        // Red warning when the player touches the hazard
        if (_inDanger)
        {
            float alpha = 0.25f + 0.15f * MathF.Sin(_time * 15f);
            shapes.DrawRect(Vector2.Zero, 1280f, 720f, new Vector4(1f, 0f, 0f, alpha));
        }
    }

    private static void DrawBox(ShapeRenderer shapes, Box box)
        => shapes.DrawRect(new Vector2(box.X, box.Y), box.Width, box.Height, Colors.Green, false);
}