using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

/// <summary>The circus exit: iron bars that slide up (scaling).</summary>
public sealed class CircusGate : Door
{
    public CircusGate(Vector2 center) : base(center) { }

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        renderer.SetModel(Transform.GetMatrix());
        shapes.DrawRect(new Vector2(-50, -12), 100f, 24f, new Vector4(0.1f, 0.35f, 0.2f, 1f));

        var bars = new Transform
        {
            Position = Transform.Position + new Vector2(0f, 12f),
            Scale = new Vector2(1f, 1f - 0.9f * OpenAmount)
        };
        renderer.SetModel(bars.GetMatrix());
        for (int x = -45; x <= 45; x += 15)
            shapes.DrawLine(new Vector2(x, 0), new Vector2(x, -48), Colors.Orange, 4f);
        shapes.DrawLine(new Vector2(-50, -36), new Vector2(50, -36), Colors.Orange, 4f);
        shapes.DrawCircle(new Vector2(0, -22), 7f, IsOpening ? Colors.Green : Colors.Red);
    }
}
