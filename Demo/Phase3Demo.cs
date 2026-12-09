using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Demo;

/// <summary>
/// Demonstrates the geometric transformations. Every shape is defined around
/// the origin (0,0) in LOCAL coordinates, then moved by a model matrix
/// that the vertex shader applies.
/// </summary>
public static class Phase3Demo
{
    public static void Draw(Renderer r, ShapeRenderer s, float t)
    {
        DrawPanels(r, s);
        DrawTranslation(r, s, t);
        DrawRotation(r, s, t);
        DrawScaling(r, s, t);
        DrawReflection(r, s, t);
        DrawShearing(r, s, t);

        // Reset, so later drawing is not transformed by mistake.
        r.SetModel(Matrix4.Identity);
    }

    /// <summary>Frames around the five demos (no transformation).</summary>
    private static void DrawPanels(Renderer r, ShapeRenderer s)
    {
        r.SetModel(Matrix4.Identity);
        Vector4 frame = Colors.WithAlpha(Colors.White, 0.25f);

        s.DrawRect(new Vector2(30, 40), 380, 300, frame, false);   // Translation
        s.DrawRect(new Vector2(450, 40), 380, 300, frame, false);  // Rotation
        s.DrawRect(new Vector2(870, 40), 380, 300, frame, false);  // Scaling
        s.DrawRect(new Vector2(240, 380), 380, 300, frame, false); // Reflection
        s.DrawRect(new Vector2(660, 380), 380, 300, frame, false); // Shearing
    }

    // ================= 1) TRANSLATION: a floating ghost =================
    private static void DrawTranslation(Renderer r, ShapeRenderer s, float t)
    {
        var ghost = new Transform
        {
            Position = new Vector2(220 + MathF.Sin(t * 1.2f) * 120f,
                                   180 + MathF.Sin(t * 3f) * 25f)
        };
        r.SetModel(ghost.GetMatrix());

        Vector4 body = Colors.WithAlpha(Colors.White, 0.85f);
        s.DrawCircle(new Vector2(0, -10), 45f, body);                 // head
        s.DrawRect(new Vector2(-45, -10), 90f, 60f, body);            // body
        for (int i = -1; i <= 1; i++)                                 // wavy bottom
            s.DrawCircle(new Vector2(i * 30f, 50f), 15f, body);

        s.DrawEllipse(new Vector2(-15, -15), 8f, 12f, Colors.BloodRed);
        s.DrawEllipse(new Vector2(15, -15), 8f, 12f, Colors.BloodRed);
    }

    // ================= 2) ROTATION: wheelchair wheels =================
    private static void DrawRotation(Renderer r, ShapeRenderer s, float t)
    {
        var bigWheel = new Transform { Position = new Vector2(590, 190), Rotation = t * 1.5f };
        r.SetModel(bigWheel.GetMatrix());
        DrawWheel(s, 90f);

        // Different speed and opposite direction.
        var smallWheel = new Transform { Position = new Vector2(750, 240), Rotation = -t * 3f };
        r.SetModel(smallWheel.GetMatrix());
        DrawWheel(s, 40f);
    }

    private static void DrawWheel(ShapeRenderer s, float radius)
    {
        s.DrawCircle(Vector2.Zero, radius, Colors.White, false, 64);
        s.DrawCircle(Vector2.Zero, radius - 8f, Colors.White, false, 64);

        for (int i = 0; i < 8; i++)
        {
            float a = i * MathF.Tau / 8;
            Vector2 tip = new Vector2(MathF.Cos(a), MathF.Sin(a)) * (radius - 8f);
            // One red spoke makes the rotation easy to see.
            s.DrawLine(Vector2.Zero, tip, i == 0 ? Colors.Red : Colors.Cyan, 3f);
        }

        s.DrawCircle(Vector2.Zero, radius * 0.12f, Colors.Orange);
    }

    // ================= 3) SCALING: a pulsing key =================
    private static void DrawScaling(Renderer r, ShapeRenderer s, float t)
    {
        float size = 1f + 0.4f * MathF.Sin(t * 3f);

        var key = new Transform
        {
            Position = new Vector2(1060, 190),
            Scale = new Vector2(size, size)
        };
        r.SetModel(key.GetMatrix());

        s.DrawCircleGradient(Vector2.Zero, 100f,
                             Colors.WithAlpha(Colors.Yellow, 0.35f),
                             Colors.WithAlpha(Colors.Yellow, 0f));

        s.DrawCircle(new Vector2(-45, 0), 28f, Colors.Yellow);        // key head
        s.DrawCircle(new Vector2(-45, 0), 12f, Colors.BloodRed);      // hole
        s.DrawRect(new Vector2(-20, -7), 90f, 14f, Colors.Yellow);    // shaft
        s.DrawRect(new Vector2(40, 7), 10f, 22f, Colors.Yellow);      // tooth 1
        s.DrawRect(new Vector2(60, 7), 10f, 30f, Colors.Yellow);      // tooth 2
    }

    // ================= 4) REFLECTION: object and its mirror image =================
    private static void DrawReflection(Renderer r, ShapeRenderer s, float t)
    {
        const float mirrorX = 430f;
        const float y = 530f;
        float distance = 90f + 40f * MathF.Sin(t * 1.5f);

        // The mirror itself.
        r.SetModel(Matrix4.Identity);
        s.DrawLine(new Vector2(mirrorX, 400), new Vector2(mirrorX, 660), Colors.Cyan, 5f);

        var original = new Transform { Position = new Vector2(mirrorX - distance, y) };
        r.SetModel(original.GetMatrix());
        DrawArrowCreature(s, Colors.Green);

        var mirrored = new Transform
        {
            Position = new Vector2(mirrorX + distance, y),
            FlipX = true
        };
        r.SetModel(mirrored.GetMatrix());
        DrawArrowCreature(s, Colors.Purple);
    }

    /// <summary>An asymmetric shape, so the reflection is clearly visible.</summary>
    private static void DrawArrowCreature(ShapeRenderer s, Vector4 color)
    {
        s.DrawTriangle(new Vector2(-40, -55), color,
                       new Vector2(45, 0), color,
                       new Vector2(-40, 55), color);
        s.DrawCircle(new Vector2(-10, -12), 9f, Colors.White);        // one eye only
        s.DrawLine(new Vector2(-40, -55), new Vector2(-10, -85), Colors.Yellow, 4f); // horn
    }

    // ================= 5) SHEARING: a slanting shadow =================
    private static void DrawShearing(Renderer r, ShapeRenderer s, float t)
    {
        var basePoint = new Vector2(850, 620);

        // Shadow: local origin is at the bottom, so the base stays fixed.
        var shadow = new Transform
        {
            Position = basePoint,
            Shear = new Vector2(MathF.Sin(t) * 0.8f, 0f)
        };
        r.SetModel(shadow.GetMatrix());
        s.DrawRect(new Vector2(-40, -170), 80f, 170f, Colors.WithAlpha(Colors.Purple, 0.55f));
        s.DrawRect(new Vector2(-40, -170), 80f, 170f, Colors.White, false);

        // The real door does not change.
        var door = new Transform { Position = basePoint };
        r.SetModel(door.GetMatrix());
        s.DrawRect(new Vector2(-30, -120), 60f, 120f, Colors.BloodRed);
        s.DrawCircle(new Vector2(15, -60), 6f, Colors.Yellow);
        s.DrawLine(new Vector2(-150, 0), new Vector2(150, 0), Colors.White, 3f);
    }
}