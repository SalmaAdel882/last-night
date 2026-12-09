using OpenTK.Mathematics;

namespace THE_LAST_NIGHT.Graphics;

/// <summary>Ready-made colors (R, G, B, A) so we don't repeat numbers everywhere.</summary>
public static class Colors
{
    public static readonly Vector4 White = new(1f, 1f, 1f, 1f);
    public static readonly Vector4 Red = new(1f, 0f, 0f, 1f);
    public static readonly Vector4 Green = new(0f, 1f, 0f, 1f);
    public static readonly Vector4 Blue = new(0f, 0f, 1f, 1f);
    public static readonly Vector4 Yellow = new(1f, 0.9f, 0.1f, 1f);
    public static readonly Vector4 Orange = new(1f, 0.5f, 0f, 1f);
    public static readonly Vector4 Cyan = new(0f, 0.9f, 1f, 1f);
    public static readonly Vector4 Purple = new(0.6f, 0.1f, 0.8f, 1f);
    public static readonly Vector4 BloodRed = new(0.6f, 0.02f, 0.04f, 1f);
    public static readonly Vector4 Transparent = new(0f, 0f, 0f, 0f);

    /// <summary>Returns the same color with a different alpha (transparency).</summary>
    public static Vector4 WithAlpha(Vector4 c, float alpha) => new(c.X, c.Y, c.Z, alpha);
}