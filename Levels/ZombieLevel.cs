using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;
using THE_LAST_NIGHT.Objects;
using THE_LAST_NIGHT.Systems;
using THE_LAST_NIGHT.UI;

namespace THE_LAST_NIGHT.Levels;

/// <summary>Level 4: Zombie Apocalypse. Cross the burning city to the escape station.</summary>
public sealed class ZombieLevel : Level
{
    private const float WarningTime = 1.6f;
    private const float BlastTime = 0.35f;
    private const float BlastPeriod = 4f;
    private const float BlastRadius = 85f;

    private static readonly Box[] Borders =
    {
        new(0, 0, 1280, 20), new(0, 700, 1280, 20),
        new(0, 0, 20, 720),  new(1260, 0, 20, 720),
    };

    // Destroyed cars (wide ones are horizontal, tall ones are turned).
    private static readonly Box[] Cars =
    {
        new(180, 120, 130, 60), new(180, 450, 60, 130), new(400, 260, 130, 60),
        new(430, 570, 130, 60), new(620, 90, 60, 130),  new(640, 410, 130, 60),
        new(860, 230, 60, 130), new(880, 540, 130, 60), new(1060, 150, 130, 60),
    };

    private static readonly Box[] Rubble =
    {
        new(330, 20, 60, 110), new(780, 20, 50, 130), new(760, 590, 50, 110),
    };

    private static readonly Vector2[] Fires =
    {
        new(250, 300), new(520, 150), new(720, 330), new(980, 660), new(1200, 300),
    };

    private static readonly Vector2[] BlastSpots =
    {
        new(480, 440), new(780, 250), new(210, 250), new(1020, 450),
    };

    private readonly List<Vector2> _medkits = new();
    private float _clock;
    private float _alarmTimer;
    private int _lastBlast;

    public ZombieLevel(AudioManager audio) : base(audio) { }

    protected override string Title => "LEVEL 4: ZOMBIE APOCALYPSE";
    protected override string Goal => "REACH THE ESCAPE STATION. PROTECT YOUR HEALTH!";
    protected override string ItemName => "ITEM";
    protected override Vector2 Start => new(80, 360);
    protected override float TimeLimit => 150f;
    protected override Music Track => Music.City;
    protected override Sound EnemyCry => Sound.Growl;
    protected override Vector4 FogColor => new(0.5f, 0.45f, 0.4f, 0.1f);
    protected override float Darkness => 0.75f;
    protected override int MaxHealth => 5;
    protected override float StepInterval => 0.22f;     // running footsteps

    protected override void Build()
    {
        Solids = Borders.Concat(Cars).Concat(Rubble).ToArray();
        Enemies = new Enemy[]
        {
            Walker(95f,  new(340, 200),  new(340, 520)),
            Walker(115f, new(590, 520),  new(590, 190)),
            Walker(90f,  new(820, 310),  new(820, 540)),
            Walker(125f, new(1000, 90),  new(1000, 450)),
            Walker(105f, new(1140, 520), new(1140, 290)),
        };
        Items = Array.Empty<Collectible>();
        Exit = new EscapeStation(new Vector2(1180, 640));

        _medkits.Clear();
        _medkits.Add(new Vector2(730, 230));
        _medkits.Add(new Vector2(330, 650));

        _clock = 0f;
        _alarmTimer = 2f;
        _lastBlast = -1;
    }

    private Zombie Walker(float speed, Vector2 from, Vector2 to)
        => new(speed, from, to) { Walls = Solids };

    // Explosions happen one after another at fixed spots, always with a warning.
    private int BlastNumber => (int)(_clock / BlastPeriod);
    private float BlastPhase => _clock % BlastPeriod;
    private Vector2 BlastSpot => BlastSpots[BlastNumber % BlastSpots.Length];
    private bool Exploding => BlastPhase >= WarningTime && BlastPhase < WarningTime + BlastTime;

    protected override void UpdateWorld(float deltaTime)
    {
        _clock += deltaTime;

        if (Exploding && _lastBlast != BlastNumber)
        {
            _lastBlast = BlastNumber;
            Audio.Play(Sound.Explosion);
            Burst(BlastSpot, Colors.Orange);
            Burst(BlastSpot, Colors.Yellow);
            Shake(0.3f);
        }

        _alarmTimer -= deltaTime;
        if (_alarmTimer <= 0f)
        {
            Audio.Play(Sound.Alarm, 0.7f);
            _alarmTimer = 11f;
        }

        for (int i = _medkits.Count - 1; i >= 0; i--)
        {
            Box box = Box.FromCenter(_medkits[i], new Vector2(30f, 30f));
            if (!Player.Bounds.Intersects(box) || !Heal()) continue;

            Burst(_medkits[i], Colors.Green);
            Audio.Play(Sound.Collect);
            ShowMessage("HEALTH RESTORED");
            _medkits.RemoveAt(i);
        }
    }

    protected override bool HazardHit(Box player)
    {
        foreach (Vector2 fire in Fires)
            if (player.Intersects(Box.FromCenter(fire, new Vector2(40f, 26f)))) return true;

        return Exploding && (Player.Transform.Position - BlastSpot).Length < BlastRadius;
    }

    // ---------------------------- drawing ----------------------------
    protected override void DrawWorld(Renderer renderer, ShapeRenderer shapes)
    {
        DrawStreet(shapes);

        foreach (Box wall in Borders)
            DrawBox(shapes, wall, new Vector4(0.2f, 0.18f, 0.18f, 1f), Colors.Orange);

        foreach (Box block in Rubble)
        {
            DrawBox(shapes, block, new Vector4(0.35f, 0.3f, 0.28f, 1f), Colors.White);
            shapes.DrawLineStrip(new[]
            {
                new Vector2(block.Left, block.Top + 20), new Vector2(block.Left + 30, block.Top + 45),
                new Vector2(block.Left + 15, block.Top + 70), new Vector2(block.Right, block.Bottom - 10)
            }, Colors.Orange);
        }

        for (int i = 0; i < Cars.Length; i++) DrawCar(renderer, shapes, Cars[i], i);
        renderer.SetModel(Matrix4.Identity);
    }

    private static void DrawStreet(ShapeRenderer shapes)
    {
        shapes.DrawRect(Vector2.Zero, 1280f, 720f, new Vector4(0.18f, 0.18f, 0.2f, 1f));

        for (int x = 40; x < 1280; x += 110)
            shapes.DrawRect(new Vector2(x, 356), 60f, 8f, new Vector4(0.9f, 0.75f, 0.1f, 0.7f));

        // Cracks in the road
        var crack = new Vector4(0f, 0f, 0f, 0.6f);
        for (int i = 0; i < 9; i++)
        {
            var p = new Vector2(60 + i * 140, 90 + (i * 223) % 540);
            shapes.DrawLineStrip(new[]
            {
                p, p + new Vector2(25, 14), p + new Vector2(38, 4), p + new Vector2(70, 30)
            }, crack);
        }
    }

    /// <summary>A wrecked car; one shape is rotated and reused for all cars.</summary>
    private static void DrawCar(Renderer renderer, ShapeRenderer shapes, Box box, int index)
    {
        Vector4[] paints =
        {
            new(0.5f, 0.12f, 0.1f, 1f), new(0.15f, 0.25f, 0.45f, 1f), new(0.45f, 0.4f, 0.15f, 1f),
        };

        bool tall = box.Height > box.Width;
        var car = new Transform
        {
            Position = new Vector2(box.X + box.Width / 2f, box.Y + box.Height / 2f),
            Rotation = tall ? MathF.PI / 2f : 0f,
            FlipX = index % 2 == 1
        };
        renderer.SetModel(car.GetMatrix());

        foreach (float x in new[] { -42f, 42f })
        {
            shapes.DrawCircle(new Vector2(x, -26), 12f, new Vector4(0.05f, 0.05f, 0.05f, 1f));
            shapes.DrawCircle(new Vector2(x, 26), 12f, new Vector4(0.05f, 0.05f, 0.05f, 1f));
        }
        shapes.DrawRect(new Vector2(-65, -28), 130f, 56f, paints[index % 3]);
        shapes.DrawRect(new Vector2(-30, -22), 55f, 44f, new Vector4(0.1f, 0.12f, 0.15f, 1f));
        shapes.DrawRect(new Vector2(-65, -28), 130f, 56f, Colors.White, false);
        shapes.DrawLine(new Vector2(-25, -20), new Vector2(0, 5), Colors.White);   // broken glass
        shapes.DrawLine(new Vector2(0, 5), new Vector2(18, -14), Colors.White);
    }

    protected override void DrawGlow(Renderer renderer, ShapeRenderer shapes)
    {
        renderer.SetModel(Matrix4.Identity);

        for (int i = 0; i < Fires.Length; i++) DrawFire(renderer, shapes, Fires[i], i);

        renderer.SetModel(Matrix4.Identity);
        DrawExplosion(shapes);

        foreach (Vector2 kit in _medkits)
        {
            float size = 1f + 0.15f * MathF.Sin(Time * 5f);
            var pulse = new Transform { Position = kit, Scale = new Vector2(size, size) };
            renderer.SetModel(pulse.GetMatrix());
            shapes.DrawCircleGradient(Vector2.Zero, 36f, Colors.WithAlpha(Colors.Green, 0.4f),
                                      Colors.WithAlpha(Colors.Green, 0f));
            shapes.DrawRect(new Vector2(-15, -12), 30f, 24f, Colors.White);
            shapes.DrawRect(new Vector2(-3, -9), 6f, 18f, Colors.Red);
            shapes.DrawRect(new Vector2(-9, -3), 18f, 6f, Colors.Red);
        }

        // Warning light above the station
        renderer.SetModel(Matrix4.Identity);
        bool blink = (int)(Time * 3f) % 2 == 0;
        shapes.DrawPoint(new Vector2(1180, 590), blink ? 10f : 5f, Colors.Green);
    }

    /// <summary>Flames (scaled triangles), embers (GL_POINTS) and rising smoke.</summary>
    private void DrawFire(Renderer renderer, ShapeRenderer shapes, Vector2 position, int seed)
    {
        renderer.SetModel(Matrix4.Identity);
        shapes.DrawEllipseGradient(position, 90f, 60f, new Vector4(1f, 0.45f, 0f, 0.35f),
                                   new Vector4(1f, 0.2f, 0f, 0f));

        for (int i = -1; i <= 1; i++)
        {
            float flicker = 1f + 0.35f * MathF.Sin(Time * (11f + i * 3f) + seed + i);
            var flame = new Transform
            {
                Position = position + new Vector2(i * 13f, 10f),
                Scale = new Vector2(1f, flicker),
                Shear = new Vector2(MathF.Sin(Time * 6f + i + seed) * 0.3f, 0f)
            };
            renderer.SetModel(flame.GetMatrix());
            shapes.DrawTriangle(new Vector2(-12, 0), Colors.Red, new Vector2(12, 0), Colors.Red,
                                new Vector2(0, -38), Colors.WithAlpha(Colors.Yellow, 0.7f));
            shapes.DrawTriangle(new Vector2(-6, 0), Colors.Orange, new Vector2(6, 0), Colors.Orange,
                                new Vector2(0, -20), Colors.Yellow);
        }

        renderer.SetModel(Matrix4.Identity);
        for (int i = 0; i < 6; i++)
        {
            // phase goes from 0 (born) to 1 (gone), then starts again
            float phase = (Time * 0.35f + i / 6f + seed * 0.13f) % 1f;
            float drift = MathF.Sin(phase * 5f + i + seed) * 18f;

            shapes.DrawCircle(position + new Vector2(drift + phase * 25f, -30f - phase * 90f),
                              8f + phase * 20f,
                              new Vector4(0.35f, 0.33f, 0.32f, 0.35f * (1f - phase)), true, 20);

            float spark = (phase * 2f) % 1f;
            shapes.DrawPoint(position + new Vector2(-drift, -spark * 70f), 3f,
                             Colors.WithAlpha(Colors.Yellow, 1f - spark));
        }
    }

    private void DrawExplosion(ShapeRenderer shapes)
    {
        if (Phase != LevelPhase.Playing) return;

        if (BlastPhase < WarningTime)
        {
            // Blinking target that shows where the next explosion will be.
            if ((int)(Time * 8f) % 2 == 0)
                shapes.DrawCircle(BlastSpot, BlastRadius, Colors.Red, false, 64);
            shapes.DrawCircle(BlastSpot, BlastRadius * BlastPhase / WarningTime,
                              Colors.WithAlpha(Colors.Red, 0.2f));
            TextRenderer.Draw(shapes, "!", BlastSpot + new Vector2(-10, -14), 4f, Colors.Red);
        }
        else if (Exploding)
        {
            float progress = (BlastPhase - WarningTime) / BlastTime;
            shapes.DrawCircleGradient(BlastSpot, BlastRadius * (0.5f + progress),
                                      new Vector4(1f, 1f, 0.8f, 1f - progress),
                                      new Vector4(1f, 0.3f, 0f, 0.3f * (1f - progress)));
        }
    }
}
