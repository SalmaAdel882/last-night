using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

/// <summary>A moving hazard that goes up and down with spinning wheels.</summary>
public sealed class PatrolCart : GameObject
{
    private readonly Vector2 _center;
    private float _time;

    public PatrolCart(Vector2 center)
    {
        _center = center;
        Transform.Position = center;
        Size = new Vector2(60f, 50f);
    }

    public override void Update(float deltaTime)
    {
        _time += deltaTime;
        Transform.Position = _center + new Vector2(0f, MathF.Sin(_time * 1.3f) * 150f);
    }

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        Matrix4 world = Transform.GetMatrix();

        renderer.SetModel(world);
        shapes.DrawRect(new Vector2(-30, -25), 60f, 35f, Colors.BloodRed);
        shapes.DrawRect(new Vector2(-30, -25), 60f, 35f, Colors.White, false);

        foreach (float x in new[] { -18f, 18f })
        {
            var wheel = new Transform { Position = new Vector2(x, 15f), Rotation = _time * 5f };
            renderer.SetModel(wheel.GetMatrix() * world);
            shapes.DrawCircle(Vector2.Zero, 10f, Colors.White, false);
            shapes.DrawLine(new Vector2(-10, 0), new Vector2(10, 0), Colors.Cyan);
            shapes.DrawLine(new Vector2(0, -10), new Vector2(0, 10), Colors.Cyan);
        }
    }
}