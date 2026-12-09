using OpenTK.Mathematics;

namespace THE_LAST_NIGHT.Graphics;

/// <summary>
/// Holds the geometric transformations of one object and combines them
/// into a single model matrix that the vertex shader applies (uModel).
/// </summary>
public sealed class Transform
{
    /// <summary>Translation: where the object is in the world.</summary>
    public Vector2 Position { get; set; } = Vector2.Zero;

    /// <summary>Rotation in radians around the object's local origin.</summary>
    public float Rotation { get; set; }

    /// <summary>Scaling: (1,1) is the original size.</summary>
    public Vector2 Scale { get; set; } = Vector2.One;

    /// <summary>Shearing: X slants horizontally, Y slants vertically.</summary>
    public Vector2 Shear { get; set; } = Vector2.Zero;

    /// <summary>Reflection: mirrors left/right.</summary>
    public bool FlipX { get; set; }

    /// <summary>Reflection: mirrors up/down.</summary>
    public bool FlipY { get; set; }

    /// <summary>
    /// Builds the model matrix. OpenTK uses row vectors, so the order of
    /// multiplication (left to right) is the order of application:
    /// Scale, Reflection, Shear, Rotation, then Translation.
    /// </summary>
    public Matrix4 GetMatrix()
    {
        Matrix4 scale = Matrix4.CreateScale(Scale.X, Scale.Y, 1f);
        Matrix4 reflection = CreateReflection(FlipX, FlipY);
        Matrix4 shear = CreateShear(Shear.X, Shear.Y);
        Matrix4 rotation = Matrix4.CreateRotationZ(Rotation);
        Matrix4 translation = Matrix4.CreateTranslation(Position.X, Position.Y, 0f);

        return scale * reflection * shear * rotation * translation;
    }

    /// <summary>Reflection is a scale by -1 on the mirrored axis.</summary>
    public static Matrix4 CreateReflection(bool flipX, bool flipY)
        => Matrix4.CreateScale(flipX ? -1f : 1f, flipY ? -1f : 1f, 1f);

    /// <summary>
    /// Shear matrix (row-vector form):
    /// newX = x + shearX * y
    /// newY = y + shearY * x
    /// </summary>
    public static Matrix4 CreateShear(float shearX, float shearY)
    {
        Matrix4 m = Matrix4.Identity;
        m.M21 = shearX;
        m.M12 = shearY;
        return m;
    }
}