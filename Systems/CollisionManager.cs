using OpenTK.Mathematics;

namespace THE_LAST_NIGHT.Systems;

/// <summary>Axis-aligned bounding box (a rectangle that never rotates).</summary>
public readonly record struct Box(float X, float Y, float Width, float Height)
{
    public float Left => X;
    public float Right => X + Width;
    public float Top => Y;
    public float Bottom => Y + Height;

    public static Box FromCenter(Vector2 center, Vector2 size)
        => new(center.X - size.X / 2f, center.Y - size.Y / 2f, size.X, size.Y);

    /// <summary>True if the two rectangles overlap.</summary>
    public bool Intersects(Box other)
        => Left < other.Right && Right > other.Left &&
           Top < other.Bottom && Bottom > other.Top;
}

/// <summary>Collision detection and response.</summary>
public static class CollisionManager
{
    /// <summary>
    /// Moves a box and stops it at walls. X and Y are solved separately,
    /// so the player can slide along a wall.
    /// </summary>
    public static Vector2 MoveAndCollide(Vector2 position, Vector2 movement,
                                         Vector2 size, IReadOnlyList<Box> walls)
    {
        // ---- X axis ----
        position.X += movement.X;
        foreach (Box wall in walls)
        {
            if (!Box.FromCenter(position, size).Intersects(wall)) continue;

            if (movement.X > 0) position.X = wall.Left - size.X / 2f;
            else if (movement.X < 0) position.X = wall.Right + size.X / 2f;
        }

        // ---- Y axis ----
        position.Y += movement.Y;
        foreach (Box wall in walls)
        {
            if (!Box.FromCenter(position, size).Intersects(wall)) continue;

            if (movement.Y > 0) position.Y = wall.Top - size.Y / 2f;
            else if (movement.Y < 0) position.Y = wall.Bottom + size.Y / 2f;
        }

        return position;
    }
}