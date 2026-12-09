using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

/// <summary>The exit door. It slides open by scaling toward its hinge.</summary>
public class Door : GameObject
{
    /// <summary>0 = closed, 1 = fully open.</summary>
    protected float OpenAmount { get; private set; }

    public bool IsOpening { get; private set; }
    public bool IsOpen => OpenAmount >= 1f;

    public Door(Vector2 center)
    {
        Transform.Position = center;
        Size = new Vector2(100f, 24f);
    }

    public void Open() => IsOpening = true;

    public override void Update(float deltaTime)
    {
        if (IsOpening) OpenAmount = MathF.Min(1f, OpenAmount + deltaTime * 0.8f);
    }

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        // Light behind the door
        renderer.SetModel(Transform.GetMatrix());
        shapes.DrawRect(new Vector2(-50, -12), 100f, 24f, new Vector4(0.9f, 0.95f, 0.8f, 1f));

        // Door panel: scaled around its left edge (the hinge)
        var hinge = new Transform
        {
            Position = Transform.Position + new Vector2(-50f, 0f),
            Scale = new Vector2(1f - 0.9f * OpenAmount, 1f)
        };
        renderer.SetModel(hinge.GetMatrix());
        shapes.DrawRect(new Vector2(0, -12), 100f, 24f, new Vector4(0.45f, 0.22f, 0.1f, 1f));
        shapes.DrawRect(new Vector2(0, -12), 100f, 24f, Colors.Orange, false);
        shapes.DrawCircle(new Vector2(85, 0), 5f, IsOpening ? Colors.Green : Colors.Red);
    }
}
