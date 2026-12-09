using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

/// <summary>
/// A standing mirror that shows a reflection of the player.
/// A cursed mirror "lies": its reflection moves the wrong way.
/// </summary>
public sealed class Mirror : GameObject
{
    private float _time;

    public bool Cursed { get; }
    public bool Broken { get; set; }

    /// <summary>Where the player stands to use the mirror.</summary>
    public Vector2 UsePoint => Transform.Position + new Vector2(0f, 85f);

    public Mirror(Vector2 center, bool cursed)
    {
        Transform.Position = center;
        Size = new Vector2(90f, 110f);
        Cursed = cursed;
    }

    public override void Update(float deltaTime) => _time += deltaTime;

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        renderer.SetModel(Transform.GetMatrix());
        shapes.DrawRect(new Vector2(-45, -55), 90f, 110f, Colors.Orange);
        shapes.DrawRect(new Vector2(-38, -48), 76f, 96f, new Vector4(0.25f, 0.35f, 0.45f, 1f));
    }

    /// <summary>Drawn after the darkness: glass shine, reflection and cracks.</summary>
    public void DrawReflection(Renderer renderer, ShapeRenderer shapes, Vector2 player)
    {
        renderer.SetModel(Transform.GetMatrix());
        shapes.DrawRect(new Vector2(-38, -48), 76f, 96f, new Vector4(0.5f, 0.7f, 0.9f, 0.18f));
        shapes.DrawLine(new Vector2(-30, -10), new Vector2(0, -42), new Vector4(1f, 1f, 1f, 0.35f), 3f);

        if (Broken)
        {
            for (int i = 0; i < 9; i++)
            {
                float a = i * MathF.Tau / 9 + 0.3f;
                var tip = new Vector2(MathF.Cos(a) * 36f, MathF.Sin(a) * 46f);
                shapes.DrawLine(Vector2.Zero, tip, Colors.White);
            }
            return;
        }

        float dx = player.X - Transform.Position.X;
        float dy = player.Y - UsePoint.Y;
        if (MathF.Abs(dx) > 100f || dy > 130f || dy < -40f) return;

        // A true reflection follows the player; the cursed one goes the opposite way.
        float x = Math.Clamp((Cursed ? -dx : dx) * 0.25f, -22f, 22f);
        var image = new Transform
        {
            Position = new Vector2(x, 8f),
            Scale = new Vector2(0.8f, 0.8f),
            FlipX = true
        };
        renderer.SetModel(image.GetMatrix() * Transform.GetMatrix());

        var body = new Vector4(0.35f, 0.6f, 0.9f, 0.75f);
        shapes.DrawRect(new Vector2(-11, -8), 22f, 24f, body);
        shapes.DrawRect(new Vector2(-9, 16), 7f, 15f, body);
        shapes.DrawRect(new Vector2(2, 16), 7f, 15f, body);
        shapes.DrawCircle(new Vector2(0, -18), 12f, new Vector4(0.95f, 0.8f, 0.7f, 0.75f));
        shapes.DrawCircle(new Vector2(5, -20), 2.5f, new Vector4(0f, 0f, 0f, 1f));

        // Sometimes the cursed reflection shows a red eye.
        if (Cursed && MathF.Sin(_time * 1.7f) > 0.8f)
            shapes.DrawCircle(new Vector2(5, -20), 4f, Colors.Red);
    }
}
