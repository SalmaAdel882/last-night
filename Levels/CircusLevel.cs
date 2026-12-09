using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;
using THE_LAST_NIGHT.Objects;
using THE_LAST_NIGHT.Systems;

namespace THE_LAST_NIGHT.Levels;

/// <summary>Level 2: The Abandoned Circus.</summary>
public sealed class CircusLevel : Level
{
    private static readonly Box[] Borders =
    {
        new(0, 0, 1280, 20), new(0, 700, 1280, 20),
        new(0, 0, 20, 720),  new(1260, 0, 20, 720),
    };

    private static readonly Box[] Booths =
    {
        new(200, 140, 140, 80), new(200, 500, 140, 80),
        new(940, 140, 140, 80), new(940, 500, 140, 80),
    };

    private static readonly Box[] Crates = { new(420, 325, 70, 70), new(800, 325, 70, 70) };

    private static readonly Box WheelBase = new(585, 420, 110, 55);
    private static readonly Vector2 WheelCenter = new(640, 300);

    private RollingBall[] _balls = Array.Empty<RollingBall>();

    public CircusLevel(AudioManager audio) : base(audio) { }

    protected override string Title => "LEVEL 2: THE ABANDONED CIRCUS";
    protected override string Goal => "COLLECT 4 TICKETS BEFORE THE CLOWN CATCHES YOU";
    protected override string ItemName => "TICKET";
    protected override Vector2 Start => new(80, 360);
    protected override float Darkness => 0.8f;
    protected override float TimeLimit => 170f;
    protected override Music Track => Music.Circus;
    protected override Sound EnemyCry => Sound.Laugh;
    protected override Vector4 FogColor => new(0.6f, 0.3f, 0.7f, 0.08f);

    protected override void Build()
    {
        Solids = Borders.Concat(Booths).Concat(Crates).Append(WheelBase).ToArray();
        Enemy = new Clown(new Vector2(900, 80), new Vector2(900, 620),
                          new Vector2(400, 620), new Vector2(400, 80))
        {
            Walls = Solids
        };
        Exit = new CircusGate(new Vector2(640, 698));
        Items = new[]
        {
            new Collectible(new Vector2(110, 90), ItemKind.Ticket),
            new Collectible(new Vector2(1180, 90), ItemKind.Ticket),
            new Collectible(new Vector2(640, 230), ItemKind.Ticket),
            new Collectible(new Vector2(1180, 640), ItemKind.Ticket),
        };
        _balls = new[]
        {
            new RollingBall(new Vector2(640, 555), new Vector2(190, 0), 1.4f),
            new RollingBall(new Vector2(1170, 360), new Vector2(0, 190), 2.1f),
        };
    }

    protected override void UpdateWorld(float deltaTime)
    {
        foreach (RollingBall ball in _balls) ball.Update(deltaTime);
    }

    protected override bool HazardHit(Box player) => _balls.Any(b => b.Bounds.Intersects(player));

    protected override void DrawWorld(Renderer renderer, ShapeRenderer shapes)
    {
        DrawTentFloor(shapes);

        foreach (Box wall in Borders)
            DrawBox(shapes, wall, new Vector4(0.35f, 0.1f, 0.15f, 1f), Colors.Orange);

        DrawFerrisWheel(shapes);
        DrawBox(shapes, WheelBase, new Vector4(0.3f, 0.3f, 0.35f, 1f), Colors.White);
        DrawBooths(shapes);

        foreach (Box crate in Crates)
        {
            DrawBox(shapes, crate, new Vector4(0.45f, 0.3f, 0.15f, 1f), Colors.Orange);
            shapes.DrawLine(new Vector2(crate.Left, crate.Top), new Vector2(crate.Right, crate.Bottom), Colors.Orange);
            shapes.DrawLine(new Vector2(crate.Right, crate.Top), new Vector2(crate.Left, crate.Bottom), Colors.Orange);
        }

        DrawToys(renderer, shapes);
        DrawBrokenSign(renderer, shapes);

        renderer.SetModel(Matrix4.Identity);
        foreach (RollingBall ball in _balls) ball.Draw(renderer, shapes);
    }

    /// <summary>Striped tent floor with a round arena.</summary>
    private static void DrawTentFloor(ShapeRenderer shapes)
    {
        var center = new Vector2(640, 360);
        for (int i = 0; i < 24; i++)
        {
            float a = i * MathF.Tau / 24;
            float b = (i + 1) * MathF.Tau / 24;
            Vector4 color = i % 2 == 0 ? new Vector4(0.3f, 0.05f, 0.08f, 1f)
                                       : new Vector4(0.45f, 0.4f, 0.35f, 1f);
            shapes.DrawTriangle(center, color,
                                center + new Vector2(MathF.Cos(a), MathF.Sin(a)) * 900f, color,
                                center + new Vector2(MathF.Cos(b), MathF.Sin(b)) * 900f, color);
        }
        shapes.DrawEllipse(center, 400f, 280f, new Vector4(0.25f, 0.18f, 0.12f, 0.9f));
        shapes.DrawEllipse(center, 400f, 280f, Colors.Yellow, false, 80);
    }

    private Vector2 CabinPosition(int index)
    {
        float angle = Time * 0.35f + index * MathF.Tau / 8;
        return WheelCenter + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 140f;
    }

    /// <summary>The wheel turns slowly; the cabins stay upright and swing.</summary>
    private void DrawFerrisWheel(ShapeRenderer shapes)
    {
        shapes.DrawLine(WheelCenter, new Vector2(595, 440), Colors.White, 6f);
        shapes.DrawLine(WheelCenter, new Vector2(685, 440), Colors.White, 6f);
        shapes.DrawCircle(WheelCenter, 140f, Colors.White, false, 64);
        shapes.DrawCircle(WheelCenter, 128f, Colors.Orange, false, 64);

        for (int i = 0; i < 8; i++)
        {
            Vector2 p = CabinPosition(i);
            shapes.DrawLine(WheelCenter, p, Colors.Orange, 2f);
            shapes.DrawRect(p + new Vector2(-14, 0), 28f, 20f,
                            i % 2 == 0 ? Colors.BloodRed : Colors.Purple);
        }
        shapes.DrawCircle(WheelCenter, 14f, Colors.Yellow);
    }

    private static void DrawBooths(ShapeRenderer shapes)
    {
        foreach (Box booth in Booths)
        {
            DrawBox(shapes, booth, new Vector4(0.25f, 0.15f, 0.3f, 1f), Colors.White);
            // Striped roof
            for (int i = 0; i < 7; i++)
            {
                float x = booth.X + i * 20f;
                Vector4 color = i % 2 == 0 ? Colors.BloodRed : Colors.White;
                shapes.DrawTriangle(new Vector2(x, booth.Top), color,
                                    new Vector2(x + 20, booth.Top), color,
                                    new Vector2(x + 10, booth.Top + 26), color);
            }
        }
    }

    /// <summary>Scattered toys: a bouncing ball, a spinning top and a jack-in-the-box.</summary>
    private void DrawToys(Renderer renderer, ShapeRenderer shapes)
    {
        float bounce = MathF.Abs(MathF.Sin(Time * 3f));
        var ball = new Transform
        {
            Position = new Vector2(150, 640 - bounce * 40f),
            Scale = new Vector2(1.3f - 0.3f * bounce, 0.7f + 0.3f * bounce)   // squash
        };
        renderer.SetModel(ball.GetMatrix());
        shapes.DrawCircle(Vector2.Zero, 14f, Colors.Cyan);

        var top = new Transform { Position = new Vector2(380, 270), Rotation = Time * 6f };
        renderer.SetModel(top.GetMatrix());
        shapes.DrawPolygon(Vector2.Zero, 18f, 3, 0f, Colors.Green, true);
        shapes.DrawPolygon(Vector2.Zero, 18f, 3, MathF.PI, Colors.Yellow, false);

        float spring = 1f + 0.5f * MathF.Max(0f, MathF.Sin(Time * 2f));
        var jack = new Transform { Position = new Vector2(880, 450), Scale = new Vector2(1f, spring) };
        renderer.SetModel(jack.GetMatrix());
        shapes.DrawLineStrip(new[]
        {
            new Vector2(0, 0), new Vector2(9, -7), new Vector2(-9, -14),
            new Vector2(9, -21), new Vector2(0, -28)
        }, Colors.White);
        shapes.DrawCircle(new Vector2(0, -36), 9f, Colors.Orange);
        renderer.SetModel(Matrix4.Identity);
        shapes.DrawRect(new Vector2(864, 450), 32f, 26f, Colors.Purple);
    }

    /// <summary>A broken sign that hangs from one rope and leans (shearing).</summary>
    private void DrawBrokenSign(Renderer renderer, ShapeRenderer shapes)
    {
        var sign = new Transform
        {
            Position = new Vector2(500, 90),
            Rotation = 0.25f + MathF.Sin(Time * 1.3f) * 0.2f,
            Shear = new Vector2(0.35f, 0f)
        };
        renderer.SetModel(sign.GetMatrix());
        shapes.DrawLine(Vector2.Zero, new Vector2(0, 30), Colors.White);
        shapes.DrawRect(new Vector2(-10, 30), 90f, 40f, Colors.BloodRed);
        shapes.DrawRect(new Vector2(-10, 30), 90f, 40f, Colors.Yellow, false);
        shapes.DrawLine(new Vector2(30, 30), new Vector2(45, 70), Colors.Yellow);
        renderer.SetModel(Matrix4.Identity);
    }

    /// <summary>Blinking colored bulbs (GL_POINTS) and a soft light on the wheel.</summary>
    protected override void DrawGlow(Renderer renderer, ShapeRenderer shapes)
    {
        Vector4[] colors = { Colors.Red, Colors.Yellow, Colors.Cyan, Colors.Green };

        shapes.DrawCircleGradient(WheelCenter, 170f, new Vector4(0.8f, 0.2f, 0.6f, 0.14f),
                                  new Vector4(0.8f, 0.2f, 0.6f, 0f));

        for (int i = 0; i < 8; i++)
            shapes.DrawPoint(CabinPosition(i), 7f, colors[i % 4]);

        // Two hanging strings of bulbs
        foreach (float y in new[] { 120f, 600f })
            for (int i = 0; i < 25; i++)
            {
                bool on = ((int)(Time * 3f) + i) % 3 != 0;
                var p = new Vector2(40 + i * 50, y + MathF.Sin(i * 0.8f) * 12f);
                shapes.DrawPoint(p, on ? 6f : 3f, Colors.WithAlpha(colors[i % 4], on ? 0.8f : 0.25f));
            }
    }
}
