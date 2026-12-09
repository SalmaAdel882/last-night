using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

/// <summary>The hospital monster. It floats through walls.</summary>
public sealed class Ghost : Enemy
{
    public Ghost(params Vector2[] path) : base(path)
    {
        Size = new Vector2(50f, 60f);
    }

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        float floating = MathF.Sin(Time * 3f) * 8f;
        float stretch = 1f + 0.08f * MathF.Sin(Time * 5f);

        var local = new Transform
        {
            Position = new Vector2(0f, floating),
            Scale = new Vector2(1f, stretch),
            Shear = new Vector2(MathF.Sin(Time * 2f) * 0.15f, 0f)
        };
        renderer.SetModel(local.GetMatrix() * Transform.GetMatrix());

        var body = new Vector4(0.75f, 0.9f, 1f, 0.7f);
        shapes.DrawCircleGradient(Vector2.Zero, 60f,
                                  new Vector4(0.5f, 0.8f, 1f, 0.3f), new Vector4(0.5f, 0.8f, 1f, 0f));
        shapes.DrawCircle(new Vector2(0, -10), 24f, body);
        shapes.DrawRect(new Vector2(-24, -10), 48f, 32f, body);
        for (int i = -1; i <= 1; i++)
        {
            float wave = MathF.Sin(Time * 8f + i) * 4f;
            shapes.DrawTriangle(new Vector2(i * 16 - 8, 22), body,
                                new Vector2(i * 16 + 8, 22), body,
                                new Vector2(i * 16 + wave, 40), Colors.WithAlpha(body, 0f));
        }
    }

    public override void DrawFace(Renderer renderer, ShapeRenderer shapes)
    {
        float floating = MathF.Sin(Time * 3f) * 8f;
        renderer.SetModel(Matrix4.CreateTranslation(0f, floating, 0f) * Transform.GetMatrix());

        Vector4 eye = IsChasing ? Colors.Red : Colors.Cyan;
        foreach (float x in new[] { -4f, 13f })
        {
            shapes.DrawCircleGradient(new Vector2(x, -14), 11f,
                                      Colors.WithAlpha(eye, 0.8f), Colors.WithAlpha(eye, 0f));
            shapes.DrawEllipse(new Vector2(x, -14), 3f, 5f, eye);
        }
        if (IsChasing)
            shapes.DrawEllipse(new Vector2(5, 5), 6f, 10f, new Vector4(0.2f, 0f, 0f, 1f));
    }
}
