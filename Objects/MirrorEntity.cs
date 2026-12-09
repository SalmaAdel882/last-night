using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

public enum EntityForm { Ghost, Clown, Zombie }

/// <summary>
/// The final secret: one entity that wears the shape of every monster.
/// It hunts like an enemy and changes its look every few seconds.
/// </summary>
public sealed class MirrorEntity : Enemy
{
    private const float FormTime = 4f;
    private readonly Enemy[] _forms;

    public EntityForm Form => (EntityForm)((int)(Time / FormTime) % 3);

    private Enemy Disguise => _forms[(int)Form];

    public MirrorEntity(params Vector2[] path) : base(path)
    {
        Size = new Vector2(46f, 60f);
        PatrolSpeed = 80f;
        ChaseSpeed = 115f;
        SightRange = 240f;
        _forms = new Enemy[]
        {
            new Ghost(path[0]), new Clown(path[0]), new Zombie(100f, path[0]),
        };
    }

    /// <summary>Keeps the disguises animated and on top of the entity.</summary>
    public override void Update(float deltaTime)
    {
        foreach (Enemy form in _forms)
        {
            form.Think(deltaTime, new Vector2(-5000f, -5000f));
            form.Transform.Position = Transform.Position;
            form.Transform.FlipX = Transform.FlipX;
        }
    }

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        // A dark purple aura shows that it is the same being.
        renderer.SetModel(Transform.GetMatrix());
        shapes.DrawCircleGradient(Vector2.Zero, 70f, new Vector4(0.5f, 0f, 0.7f, 0.5f),
                                  new Vector4(0.5f, 0f, 0.7f, 0f));
        Disguise.Draw(renderer, shapes);
    }

    public override void DrawFace(Renderer renderer, ShapeRenderer shapes)
    {
        Disguise.DrawFace(renderer, shapes);

        // Glitch lines just before it changes shape.
        if (Time % FormTime < FormTime - 0.5f) return;
        renderer.SetModel(Transform.GetMatrix());
        for (int i = -3; i <= 3; i++)
        {
            float shift = MathF.Sin(Time * 60f + i * 2f) * 25f;
            shapes.DrawLine(new Vector2(-30 + shift, i * 11), new Vector2(30 + shift, i * 11),
                            Colors.Purple, 3f);
        }
    }
}
