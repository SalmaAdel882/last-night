using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

/// <summary>A candle with a colored flame that flickers when lit.</summary>
public sealed class Candle : GameObject
{
    private float _time;

    public Vector4 Color { get; }
    public bool Lit { get; set; }

    public Candle(Vector2 position, Vector4 color)
    {
        Transform.Position = position;
        Size = new Vector2(24f, 50f);
        Color = color;
        _time = position.X * 0.03f;
    }

    public override void Update(float deltaTime) => _time += deltaTime;

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        renderer.SetModel(Transform.GetMatrix());
        shapes.DrawEllipse(new Vector2(0, 22), 18f, 6f, Colors.Orange);          // holder
        shapes.DrawRect(new Vector2(-6, -8), 12f, 30f, new Vector4(0.9f, 0.85f, 0.7f, 1f));
        shapes.DrawRect(new Vector2(-6, 4), 12f, 5f, Color);                     // color ribbon
        shapes.DrawLine(new Vector2(0, -8), new Vector2(0, -13), Colors.White);  // wick
    }

    /// <summary>The flame is drawn after the darkness.</summary>
    public void DrawFlame(Renderer renderer, ShapeRenderer shapes)
    {
        renderer.SetModel(Transform.GetMatrix());

        // The ribbon glows a little so the color can always be seen.
        shapes.DrawRect(new Vector2(-6, 4), 12f, 5f, Colors.WithAlpha(Color, 0.8f));
        if (!Lit) return;

        float flicker = 1f + 0.2f * MathF.Sin(_time * 17f) * MathF.Sin(_time * 5f);
        var flame = new Transform
        {
            Position = new Vector2(0f, -20f),
            Scale = new Vector2(1f, flicker),
            Shear = new Vector2(MathF.Sin(_time * 8f) * 0.2f, 0f)
        };
        renderer.SetModel(flame.GetMatrix() * Transform.GetMatrix());

        shapes.DrawCircleGradient(Vector2.Zero, 70f, Colors.WithAlpha(Color, 0.45f),
                                  Colors.WithAlpha(Color, 0f));
        shapes.DrawEllipseGradient(Vector2.Zero, 7f, 13f, Colors.White, Color);
    }
}
