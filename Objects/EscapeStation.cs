using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

/// <summary>The exit of the city: a shelter with a metal door that rolls up.</summary>
public sealed class EscapeStation : Door
{
    public EscapeStation(Vector2 center) : base(center) { }

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        renderer.SetModel(Transform.GetMatrix());
        shapes.DrawRect(new Vector2(-70, -34), 140f, 80f, new Vector4(0.15f, 0.3f, 0.35f, 1f));
        shapes.DrawRect(new Vector2(-70, -34), 140f, 80f, Colors.Cyan, false);
        shapes.DrawTriangle(new Vector2(-82, -34), Colors.Cyan, new Vector2(82, -34), Colors.Cyan,
                            new Vector2(0, -52), Colors.White);
        shapes.DrawRect(new Vector2(-30, -16), 60f, 62f, new Vector4(0.9f, 0.95f, 0.8f, 1f));

        var shutter = new Transform
        {
            Position = Transform.Position + new Vector2(0f, -16f),
            Scale = new Vector2(1f, 1f - 0.9f * OpenAmount)
        };
        renderer.SetModel(shutter.GetMatrix());
        shapes.DrawRect(new Vector2(-30, 0), 60f, 62f, new Vector4(0.4f, 0.42f, 0.45f, 1f));
        for (int y = 8; y < 62; y += 10)
            shapes.DrawLine(new Vector2(-30, y), new Vector2(30, y), Colors.White);
    }
}
