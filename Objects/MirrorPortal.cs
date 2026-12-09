using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

/// <summary>The last exit: a mirror portal with spinning rings.</summary>
public sealed class MirrorPortal : Door
{
    private float _time;

    public MirrorPortal(Vector2 center) : base(center) { }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        _time += deltaTime;
    }

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        float size = 1f + OpenAmount;       // grows while opening
        for (int i = 0; i < 3; i++)
        {
            var ring = new Transform
            {
                Position = Transform.Position,
                Rotation = _time * (1f + i) * (i % 2 == 0 ? 1f : -1f),
                Scale = new Vector2(size, size * 0.45f)
            };
            renderer.SetModel(ring.GetMatrix());
            shapes.DrawPolygon(Vector2.Zero, 52f - i * 13f, 6, 0f,
                               IsOpening ? Colors.White : Colors.Cyan);
        }
    }
}
