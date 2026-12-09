
using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Demo;

/// <summary>Temporary scene that demonstrates every primitive and drawing function.</summary>
public static class Phase2Demo
{
    private static readonly Vector2[] Ring = new Vector2[16];
    private static readonly Vector2[] Wave = new Vector2[40];

    public static void Draw(ShapeRenderer s, float t)
    {
        float pulse = 0.5f + 0.5f * MathF.Sin(t * 2f);

        // ===================== ROW 1 =====================

        // 1) GL_POINTS: ring of orange points that rotates and changes size
        var c1 = new Vector2(160, 180);
        for (int i = 0; i < Ring.Length; i++)
        {
            float a = t + i * MathF.Tau / Ring.Length;
            Ring[i] = c1 + new Vector2(MathF.Cos(a), MathF.Sin(a)) * 70f;
        }
        s.DrawPoints(Ring, 6f + 6f * pulse, Colors.Orange);

        // 2) GL_LINES: rotating star-burst with color gradient + one thick gradient line
        var c2 = new Vector2(420, 180);
        for (int i = 0; i < 12; i++)
        {
            float a = -t * 0.5f + i * MathF.Tau / 12;
            Vector2 tip = c2 + new Vector2(MathF.Cos(a), MathF.Sin(a)) * 70f;
            s.DrawLine(c2, Colors.White, tip, Colors.Red);
        }
        s.DrawLine(new Vector2(350, 275), Colors.Yellow, new Vector2(490, 275), Colors.Red, 8f);

        // 3) GL_LINE_STRIP: moving sine wave
        for (int i = 0; i < Wave.Length; i++)
        {
            float x = 590 + i * (180f / (Wave.Length - 1));
            Wave[i] = new Vector2(x, 180 + 35f * MathF.Sin(i * 0.4f + t * 4f));
        }
        s.DrawLineStrip(Wave, Colors.Cyan);

        // 4) GL_LINE_LOOP: two rotating polygons (outline only)
        var c4 = new Vector2(940, 180);
        s.DrawPolygon(c4, 70f, 6, t * 0.8f, Colors.Green, false);
        s.DrawPolygon(c4, 40f, 3, -t * 1.5f, Colors.Yellow, false);

        // 5) GL_TRIANGLES: red / green / blue corners, colors blend inside (interpolation)
        s.DrawTriangle(new Vector2(1160, 105), Colors.Red,
                       new Vector2(1095, 250), Colors.Green,
                       new Vector2(1225, 250), Colors.Blue);

        // ===================== ROW 2 =====================

        // 6) GL_TRIANGLE_STRIP: filled rectangle + GL_LINE_LOOP outline
        s.DrawRect(new Vector2(100, 440), 120f, 120f, Colors.BloodRed);
        s.DrawRect(new Vector2(100, 440), 120f, 120f, Colors.White, false);

        // 7) GL_TRIANGLE_FAN: glowing circle (center bright, edge transparent)
        s.DrawCircleGradient(new Vector2(420, 500), 55f + 20f * pulse,
                             new Vector4(1f, 0.9f, 0.5f, 1f),
                             new Vector4(0.9f, 0.1f, 0f, 0f));

        // 8) DrawEllipse: breathing filled ellipse + fixed outline
        float rx = 80f + 20f * MathF.Sin(t * 1.5f);
        float ry = 40f + 15f * MathF.Cos(t * 1.5f);
        s.DrawEllipse(new Vector2(680, 500), rx, ry, Colors.Purple);
        s.DrawEllipse(new Vector2(680, 500), 100f, 60f, Colors.White, false, 64);

        // 9) DrawCircle: outline circles + two orbiting circles at different speeds
        var c9 = new Vector2(940, 500);
        s.DrawCircle(c9, 70f, Colors.White, false, 64);
        s.DrawCircle(c9, 45f, Colors.WithAlpha(Colors.White, 0.4f), false, 64);
        s.DrawCircle(c9 + new Vector2(MathF.Cos(t * 1.2f), MathF.Sin(t * 1.2f)) * 70f, 10f, Colors.Green);
        s.DrawCircle(c9 + new Vector2(MathF.Cos(-t * 2.5f), MathF.Sin(-t * 2.5f)) * 45f, 7f, Colors.Yellow);
        s.DrawCircle(c9, 14f, Colors.Red);

        // 10) Transparency: two overlapping semi-transparent circles
        s.DrawCircle(new Vector2(1130, 500), 55f, new Vector4(1f, 0f, 0f, 0.55f));
        s.DrawCircle(new Vector2(1190, 500), 55f, new Vector4(0f, 0.4f, 1f, 0.55f));
    }
}