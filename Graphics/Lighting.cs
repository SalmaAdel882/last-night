using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace THE_LAST_NIGHT.Graphics;

/// <summary>Darkness with a circle of light around a point.</summary>
public static class Lighting
{
    private const int Segments = 64;
    private static readonly Vertex[] Buffer = new Vertex[(Segments + 1) * 2];

    /// <summary>
    /// Clear inside 'inner', fades to 'darkness' at 'outer', and stays dark beyond.
    /// </summary>
    public static void DrawDarkness(Renderer renderer, Vector2 light,
                                    float inner, float outer, float darkness)
    {
        var clear = new Vector4(0f, 0f, 0.02f, 0f);
        var dark = new Vector4(0f, 0f, 0.02f, darkness);

        DrawRing(renderer, light, inner, outer, clear, dark);
        DrawRing(renderer, light, outer, 1700f, dark, dark);
    }

    private const int Cell = 20;
    private static readonly Vertex[] Row = new Vertex[(Renderer.VirtualWidth / Cell + 1) * 2];

    /// <summary>
    /// Darkness with several lights: a grid of vertices, and the GPU blends
    /// the darkness value between them (color interpolation).
    /// </summary>
    public static void DrawDarkness(Renderer renderer, Vector2[] lights,
                                    float inner, float outer, float darkness)
    {
        for (int y = 0; y < Renderer.VirtualHeight; y += Cell)
        {
            int n = 0;
            for (int x = 0; x <= Renderer.VirtualWidth; x += Cell)
            {
                for (int k = 0; k < 2; k++)
                {
                    var point = new Vector2(x, y + k * Cell);
                    float nearest = float.MaxValue;
                    foreach (Vector2 light in lights)
                        nearest = MathF.Min(nearest, (point - light).Length);

                    float amount = Math.Clamp((nearest - inner) / (outer - inner), 0f, 1f);
                    Row[n++] = new Vertex(point, new Vector4(0f, 0f, 0.02f, amount * darkness));
                }
            }
            renderer.Draw(PrimitiveType.TriangleStrip, Row, n);
        }
    }

    /// <summary>A ring made with GL_TRIANGLE_STRIP.</summary>
    private static void DrawRing(Renderer renderer, Vector2 center, float r1, float r2,
                                 Vector4 color1, Vector4 color2)
    {
        for (int i = 0; i <= Segments; i++)
        {
            float a = i * MathF.Tau / Segments;
            var direction = new Vector2(MathF.Cos(a), MathF.Sin(a));
            Buffer[i * 2] = new Vertex(center + direction * r1, color1);
            Buffer[i * 2 + 1] = new Vertex(center + direction * r2, color2);
        }
        renderer.Draw(PrimitiveType.TriangleStrip, Buffer, Buffer.Length);
    }
}
