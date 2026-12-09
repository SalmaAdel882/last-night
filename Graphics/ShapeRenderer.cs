
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace THE_LAST_NIGHT.Graphics;

/// <summary>
/// Reusable drawing functions: DrawLine, DrawCircle, DrawEllipse and more.
/// Each function builds a list of vertices and sends it with the right OpenGL primitive.
/// </summary>
public sealed class ShapeRenderer
{
    private readonly Renderer _renderer;
    private Vertex[] _buffer = new Vertex[1024];   // reused every call (no garbage)
    private int _count;

    public ShapeRenderer(Renderer renderer) => _renderer = renderer;

    // ---------- internal helpers ----------
    private void Reset() => _count = 0;

    private void Add(Vector2 position, Vector4 color)
    {
        if (_count == _buffer.Length) Array.Resize(ref _buffer, _buffer.Length * 2);
        _buffer[_count++] = new Vertex(position, color);
    }

    private void Flush(PrimitiveType type) => _renderer.Draw(type, _buffer, _count);

    // ---------- GL_POINTS ----------
    public void DrawPoint(Vector2 position, float size, Vector4 color)
    {
        Reset();
        Add(position, color);
        _renderer.SetPointSize(size);
        Flush(PrimitiveType.Points);
    }

    public void DrawPoints(IReadOnlyList<Vector2> positions, float size, Vector4 color)
    {
        Reset();
        for (int i = 0; i < positions.Count; i++) Add(positions[i], color);
        _renderer.SetPointSize(size);
        Flush(PrimitiveType.Points);
    }

    // ---------- GL_LINES / GL_TRIANGLE_STRIP ----------
    public void DrawLine(Vector2 a, Vector2 b, Vector4 color, float thickness = 1f)
        => DrawLine(a, color, b, color, thickness);

    /// <summary>
    /// Draws a line with a different color at each end (the GPU blends between them).
    /// Thin lines use GL_LINES. Thick lines are drawn as a quad (GL_TRIANGLE_STRIP)
    /// because wide GL_LINES are not supported in the modern Core profile.
    /// </summary>
    public void DrawLine(Vector2 a, Vector4 colorA, Vector2 b, Vector4 colorB, float thickness = 1f)
    {
        Reset();

        if (thickness <= 1.5f)
        {
            Add(a, colorA);
            Add(b, colorB);
            Flush(PrimitiveType.Lines);
            return;
        }

        Vector2 dir = b - a;
        float length = dir.Length;
        if (length < 0.0001f) return;

        // Normal = direction rotated by 90 degrees, scaled to half the thickness.
        Vector2 n = new Vector2(-dir.Y, dir.X) / length * (thickness * 0.5f);

        Add(a + n, colorA);
        Add(a - n, colorA);
        Add(b + n, colorB);
        Add(b - n, colorB);
        Flush(PrimitiveType.TriangleStrip);
    }

    // ---------- GL_LINE_STRIP ----------
    public void DrawLineStrip(IReadOnlyList<Vector2> points, Vector4 color)
    {
        Reset();
        for (int i = 0; i < points.Count; i++) Add(points[i], color);
        Flush(PrimitiveType.LineStrip);
    }

    // ---------- GL_TRIANGLES ----------
    public void DrawTriangle(Vector2 a, Vector4 ca, Vector2 b, Vector4 cb, Vector2 c, Vector4 cc)
    {
        Reset();
        Add(a, ca);
        Add(b, cb);
        Add(c, cc);
        Flush(PrimitiveType.Triangles);
    }

    // ---------- GL_TRIANGLE_STRIP / GL_LINE_LOOP ----------
    public void DrawRect(Vector2 topLeft, float width, float height, Vector4 color, bool filled = true)
    {
        Vector2 tl = topLeft;
        Vector2 tr = topLeft + new Vector2(width, 0);
        Vector2 bl = topLeft + new Vector2(0, height);
        Vector2 br = topLeft + new Vector2(width, height);

        Reset();
        if (filled)
        {
            Add(tl, color); Add(bl, color); Add(tr, color); Add(br, color);
            Flush(PrimitiveType.TriangleStrip);
        }
        else
        {
            Add(tl, color); Add(tr, color); Add(br, color); Add(bl, color);
            Flush(PrimitiveType.LineLoop);
        }
    }

    // ---------- Ellipse (GL_TRIANGLE_FAN / GL_LINE_LOOP) ----------
    public void DrawEllipse(Vector2 center, float radiusX, float radiusY, Vector4 color,
                            bool filled = true, int segments = 48, float startAngle = 0f)
    {
        if (filled)
        {
            DrawEllipseGradient(center, radiusX, radiusY, color, color, segments, startAngle);
            return;
        }

        segments = Math.Max(3, segments);
        Reset();
        for (int i = 0; i < segments; i++)
        {
            float angle = startAngle + i * MathF.Tau / segments;
            Add(center + new Vector2(MathF.Cos(angle) * radiusX, MathF.Sin(angle) * radiusY), color);
        }
        Flush(PrimitiveType.LineLoop);
    }

    /// <summary>
    /// Filled ellipse with one color at the center and another at the edge.
    /// Using an edge color with alpha = 0 gives a soft glow.
    /// </summary>
    public void DrawEllipseGradient(Vector2 center, float radiusX, float radiusY,
                                    Vector4 centerColor, Vector4 edgeColor,
                                    int segments = 48, float startAngle = 0f)
    {
        segments = Math.Max(3, segments);
        Reset();
        Add(center, centerColor);                       // fan center
        for (int i = 0; i <= segments; i++)             // <= to close the shape
        {
            float angle = startAngle + i * MathF.Tau / segments;
            Add(center + new Vector2(MathF.Cos(angle) * radiusX, MathF.Sin(angle) * radiusY), edgeColor);
        }
        Flush(PrimitiveType.TriangleFan);
    }

    // ---------- Circle (a circle is an ellipse with equal radii) ----------
    public void DrawCircle(Vector2 center, float radius, Vector4 color,
                           bool filled = true, int segments = 48)
        => DrawEllipse(center, radius, radius, color, filled, segments);

    public void DrawCircleGradient(Vector2 center, float radius, Vector4 centerColor,
                                   Vector4 edgeColor, int segments = 48)
        => DrawEllipseGradient(center, radius, radius, centerColor, edgeColor, segments);

    // ---------- Regular polygon (a circle with few segments) ----------
    public void DrawPolygon(Vector2 center, float radius, int sides, float rotation,
                            Vector4 color, bool filled = false)
        => DrawEllipse(center, radius, radius, color, filled, sides, rotation);
}