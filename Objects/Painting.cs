using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

/// <summary>A haunted painting with an arrow that can be turned. It sways and watches.</summary>
public sealed class Painting : GameObject
{
    private float _time;
    private float _shownAngle;
    private int _turns;

    /// <summary>0 = up, 1 = right, 2 = down, 3 = left.</summary>
    public int Direction => _turns % 4;

    public Vector2 LookTarget { get; set; }

    public Painting(Vector2 center, int startTurns)
    {
        Transform.Position = center;
        Size = new Vector2(70f, 90f);
        _turns = startTurns;
        _shownAngle = startTurns * MathF.PI / 2f;
        _time = center.X * 0.02f;
    }

    public void Turn() => _turns++;

    public override void Update(float deltaTime)
    {
        _time += deltaTime;
        // The arrow rotates smoothly toward its new direction.
        float target = _turns * MathF.PI / 2f;
        _shownAngle += (target - _shownAngle) * (1f - MathF.Exp(-10f * deltaTime));
    }

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        renderer.SetModel(Transform.GetMatrix());
        shapes.DrawRect(new Vector2(-35, -45), 70f, 90f, Colors.Orange);
        shapes.DrawRect(new Vector2(-29, -39), 58f, 78f, new Vector4(0.18f, 0.08f, 0.1f, 1f));
    }

    /// <summary>The eyes and the arrow glow in the dark.</summary>
    public void DrawDetails(Renderer renderer, ShapeRenderer shapes)
    {
        var sway = new Transform { Rotation = MathF.Sin(_time * 1.4f) * 0.06f };
        renderer.SetModel(sway.GetMatrix() * Transform.GetMatrix());

        // Eyes that follow the player
        Vector2 look = LookTarget - Transform.Position;
        if (look.Length > 1f) look = look / look.Length * 2.5f;
        foreach (float x in new[] { -11f, 11f })
        {
            shapes.DrawEllipse(new Vector2(x, -20), 7f, 5f, new Vector4(0.9f, 0.9f, 0.8f, 0.8f));
            shapes.DrawCircle(new Vector2(x, -20) + look, 2.5f, Colors.BloodRed);
        }

        var arrow = new Transform { Position = new Vector2(0f, 14f), Rotation = _shownAngle };
        renderer.SetModel(arrow.GetMatrix() * sway.GetMatrix() * Transform.GetMatrix());
        shapes.DrawTriangle(new Vector2(0, -20), Colors.Yellow,
                            new Vector2(-12, -2), Colors.Orange,
                            new Vector2(12, -2), Colors.Orange);
        shapes.DrawRect(new Vector2(-4, -2), 8f, 18f, Colors.Orange);
    }
}
