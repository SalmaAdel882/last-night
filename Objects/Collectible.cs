using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

public enum ItemKind { Key, Ticket, Seal, Shard }

/// <summary>An item that spins, pulses and glows.</summary>
public sealed class Collectible : GameObject
{
    private float _time;

    public ItemKind Kind { get; }
    public bool Collected { get; set; }

    /// <summary>A hidden item cannot be seen or collected yet (puzzle reward).</summary>
    public bool Hidden { get; set; }

    public Collectible(Vector2 position, ItemKind kind = ItemKind.Key)
    {
        Kind = kind;
        Transform.Position = position;
        Size = new Vector2(36f, 36f);
        _time = position.X * 0.01f;     // each item starts at a different moment
    }

    public override void Update(float deltaTime)
    {
        _time += deltaTime;
        Transform.Rotation = MathF.Sin(_time * 1.5f) * 0.6f;
        Transform.Scale = Vector2.One * (1f + 0.2f * MathF.Sin(_time * 4f));
    }

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        if (Collected || Hidden) return;
        renderer.SetModel(Transform.GetMatrix());
        DrawIcon(shapes, Kind);
    }

    /// <summary>Item shape around (0,0). Also used by the HUD inventory.</summary>
    public static void DrawIcon(ShapeRenderer shapes, ItemKind kind)
    {
        shapes.DrawCircleGradient(Vector2.Zero, 38f,
                                  Colors.WithAlpha(Colors.Yellow, 0.4f),
                                  Colors.WithAlpha(Colors.Yellow, 0f));

        if (kind == ItemKind.Key)
        {
            shapes.DrawCircle(new Vector2(-9, 0), 8f, Colors.Yellow);
            shapes.DrawCircle(new Vector2(-9, 0), 3f, Colors.BloodRed);
            shapes.DrawRect(new Vector2(-2, -2), 20f, 4f, Colors.Yellow);
            shapes.DrawRect(new Vector2(11, 2), 4f, 7f, Colors.Yellow);
            return;
        }

        if (kind == ItemKind.Shard)
        {
            shapes.DrawTriangle(new Vector2(-4, -18), Colors.White,
                                new Vector2(12, 4), Colors.Cyan,
                                new Vector2(-12, 14), Colors.Purple);
            shapes.DrawLine(new Vector2(-4, -18), new Vector2(0, 4), Colors.White);
            return;
        }

        if (kind == ItemKind.Seal)
        {
            shapes.DrawCircle(Vector2.Zero, 15f, Colors.Purple);
            shapes.DrawCircle(Vector2.Zero, 15f, Colors.Yellow, false);
            shapes.DrawPolygon(Vector2.Zero, 11f, 3, -MathF.PI / 2f, Colors.Yellow, false);
            shapes.DrawPolygon(Vector2.Zero, 11f, 3, MathF.PI / 2f, Colors.Yellow, false);
            return;
        }

        shapes.DrawRect(new Vector2(-17, -10), 34f, 20f, Colors.Orange);
        shapes.DrawRect(new Vector2(-13, -6), 26f, 12f, Colors.White, false);
        shapes.DrawCircle(new Vector2(-17, 0), 4f, Colors.BloodRed);
        shapes.DrawCircle(new Vector2(17, 0), 4f, Colors.BloodRed);
        shapes.DrawPolygon(Vector2.Zero, 5f, 5, -MathF.PI / 2f, Colors.Red, true);
    }
}
