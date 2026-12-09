using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

/// <summary>The circus monster. It runs fast but cannot pass through walls.</summary>
public sealed class Clown : Enemy
{
    public Clown(params Vector2[] path) : base(path)
    {
        Size = new Vector2(40f, 60f);
        PatrolSpeed = 100f;
        ChaseSpeed = 150f;
        SightRange = 250f;
    }

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        Matrix4 world = Transform.GetMatrix();
        float run = MathF.Sin(Time * (IsChasing ? 14f : 8f));

        renderer.SetModel(world);
        shapes.DrawEllipse(new Vector2(0, 30), 22f, 6f, new Vector4(0f, 0f, 0f, 0.6f));

        // Big shoes move up and down
        shapes.DrawEllipse(new Vector2(-10, 27 + run * 4f), 11f, 6f, Colors.Red);
        shapes.DrawEllipse(new Vector2(12, 27 - run * 4f), 11f, 6f, Colors.Red);

        // Body leans while running (shearing)
        var body = new Transform { Shear = new Vector2(run * 0.12f, 0f) };
        renderer.SetModel(body.GetMatrix() * world);
        shapes.DrawTriangle(new Vector2(0, -16), Colors.Purple,
                            new Vector2(-20, 24), Colors.Green,
                            new Vector2(20, 24), Colors.Orange);
        shapes.DrawCircle(new Vector2(0, 2), 3f, Colors.Yellow);
        shapes.DrawCircle(new Vector2(0, 13), 3f, Colors.Yellow);

        // Hair and head
        shapes.DrawCircle(new Vector2(-14, -26), 9f, Colors.Orange);
        shapes.DrawCircle(new Vector2(14, -26), 9f, Colors.Orange);
        shapes.DrawCircle(new Vector2(0, -23), 14f, Colors.White);

        // Pointed hat
        shapes.DrawTriangle(new Vector2(-9, -34), Colors.BloodRed,
                            new Vector2(9, -34), Colors.BloodRed,
                            new Vector2(4, -56), Colors.Purple);
    }

    public override void DrawFace(Renderer renderer, ShapeRenderer shapes)
    {
        renderer.SetModel(Transform.GetMatrix());

        Vector4 eye = IsChasing ? Colors.Red : Colors.Yellow;
        foreach (float x in new[] { -5f, 7f })
        {
            shapes.DrawCircleGradient(new Vector2(x, -27), 9f,
                                      Colors.WithAlpha(eye, 0.8f), Colors.WithAlpha(eye, 0f));
            shapes.DrawCircle(new Vector2(x, -27), 2.5f, eye);
        }
        shapes.DrawCircle(new Vector2(2, -22), 4f, Colors.Red);      // nose

        // Wide evil smile (GL_LINE_STRIP)
        float open = IsChasing ? 3f * MathF.Sin(Time * 18f) : 0f;
        shapes.DrawLineStrip(new[]
        {
            new Vector2(-9, -19), new Vector2(-4, -14 + open), new Vector2(2, -12 + open),
            new Vector2(8, -14 + open), new Vector2(12, -19)
        }, Colors.Red);
    }
}
