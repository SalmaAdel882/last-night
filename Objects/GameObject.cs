
using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;
using THE_LAST_NIGHT.Systems;

namespace THE_LAST_NIGHT.Objects;

/// <summary>Base class for everything that lives in a level.</summary>
public abstract class GameObject
{
    /// <summary>Position, rotation, scale... of the object.</summary>
    public Transform Transform { get; } = new();

    /// <summary>Width and height of the collision box.</summary>
    public Vector2 Size { get; protected set; }

    /// <summary>Collision box centered on the object's position.</summary>
    public Box Bounds => Box.FromCenter(Transform.Position, Size);

    public virtual void Update(float deltaTime) { }

    public abstract void Draw(Renderer renderer, ShapeRenderer shapes);
}