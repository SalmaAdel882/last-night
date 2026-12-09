using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;
using THE_LAST_NIGHT.Objects;
using THE_LAST_NIGHT.Systems;
using THE_LAST_NIGHT.UI;

namespace THE_LAST_NIGHT.Levels;

/// <summary>
/// Level 3: The Cursed Mansion. Three puzzles, each one reveals a seal:
/// candles (right order), mirrors (find the liar), paintings (turn the arrows down).
/// </summary>
public sealed class MansionLevel : Level
{
    private const float UseDistance = 85f;
    private const int Down = 2;

    // Candle indexes in the correct order: blue, red, green.
    private static readonly int[] CandleOrder = { 2, 0, 1 };

    private static readonly Box[] Walls =
    {
        new(0, 0, 1280, 20), new(0, 700, 1280, 20),
        new(0, 0, 20, 720),  new(1260, 0, 20, 720),
        new(20, 330, 200, 16), new(1060, 300, 200, 16),
        new(690, 390, 16, 310),
    };

    // Which paintings turn when painting 0, 1 or 2 is used.
    private static readonly int[][] PaintingLinks =
    {
        new[] { 0, 1 }, new[] { 1 }, new[] { 2, 1 },
    };

    private Candle[] _candles = Array.Empty<Candle>();
    private Mirror[] _mirrors = Array.Empty<Mirror>();
    private Painting[] _paintings = Array.Empty<Painting>();
    private Ghost _wanderer = null!;
    private int _candleStep;
    private float _whisperTimer;

    public MansionLevel(AudioManager audio) : base(audio) { }

    protected override string Title => "LEVEL 3: THE CURSED MANSION";
    protected override string Goal => "SOLVE 3 PUZZLES AND COLLECT THEIR SEALS";
    protected override string ItemName => "SEAL";
    protected override Vector2 Start => new(90, 230);
    protected override float TimeLimit => 240f;
    protected override Music Track => Music.Mansion;
    protected override Sound EnemyCry => Sound.Scream;
    protected override Vector4 FogColor => new(0.5f, 0.4f, 0.6f, 0.07f);
    protected override float Darkness => 0.85f;

    private bool CandlesSolved => !Items[0].Hidden;
    private bool MirrorSolved => !Items[1].Hidden;
    private bool PaintingsSolved => !Items[2].Hidden;

    protected override void Build()
    {
        _candles = new[]
        {
            new Candle(new Vector2(190, 570), Colors.Red),
            new Candle(new Vector2(360, 630), Colors.Green),
            new Candle(new Vector2(530, 570), Colors.Cyan),
        };
        _mirrors = new[]
        {
            new Mirror(new Vector2(380, 125), false),
            new Mirror(new Vector2(600, 125), false),
            new Mirror(new Vector2(820, 125), true),
        };
        // Solvable: use painting 1 once, painting 2 twice and painting 3 three times.
        _paintings = new[]
        {
            new Painting(new Vector2(820, 495), 1),
            new Painting(new Vector2(970, 495), 0),
            new Painting(new Vector2(1120, 495), 3),
        };
        _candleStep = 0;
        _whisperTimer = 4f;

        Items = new[]
        {
            new Collectible(new Vector2(360, 480), ItemKind.Seal) { Hidden = true },
            new Collectible(new Vector2(600, 285), ItemKind.Seal) { Hidden = true },
            new Collectible(new Vector2(970, 620), ItemKind.Seal) { Hidden = true },
        };

        Solids = Walls.Concat(_mirrors.Select(m => m.Bounds))
                      .Concat(_paintings.Select(p => p.Bounds)).ToArray();
        Enemy = new Ghost(new Vector2(1150, 200), new Vector2(640, 330),
                          new Vector2(280, 450), new Vector2(950, 620));
        _wanderer = new Ghost(new Vector2(1000, 260), new Vector2(300, 260));
        Exit = new Door(new Vector2(1150, 22));
    }

    protected override void UpdateWorld(float deltaTime)
    {
        foreach (Candle candle in _candles) candle.Update(deltaTime);
        foreach (Mirror mirror in _mirrors) mirror.Update(deltaTime);
        foreach (Painting painting in _paintings)
        {
            painting.LookTarget = Player.Transform.Position;
            painting.Update(deltaTime);
        }

        // The second ghost ignores the player and only patrols.
        _wanderer.Think(deltaTime, new Vector2(-5000f, -5000f));

        _whisperTimer -= deltaTime;
        if (_whisperTimer <= 0f)
        {
            Audio.Play(Sound.Whisper, 0.8f);
            _whisperTimer = 7f;
        }
    }

    protected override bool HazardHit(Box player)
        => (_wanderer.Transform.Position - Player.Transform.Position).Length < 40f;

    // ---------------------------- puzzles ----------------------------
    private int Nearest(IEnumerable<Vector2> points)
    {
        int i = 0;
        foreach (Vector2 point in points)
        {
            if ((Player.Transform.Position - point).Length < UseDistance) return i;
            i++;
        }
        return -1;
    }

    private int NearCandle => Nearest(_candles.Select(c => c.Transform.Position));
    private int NearMirror => Nearest(_mirrors.Select(m => m.UsePoint));
    private int NearPainting => Nearest(_paintings.Select(p => p.Transform.Position));

    protected override string? Hint
    {
        get
        {
            if (!CandlesSolved && NearCandle >= 0) return "E: LIGHT THE CANDLE. READ THE COLORS";
            if (!MirrorSolved && NearMirror >= 0) return "ONE MIRROR LIES. E: BREAK IT";
            if (!PaintingsSolved && NearPainting >= 0) return "E: TURN. ALL ARROWS MUST POINT DOWN";
            return null;
        }
    }

    protected override void OnInteract()
    {
        if (!CandlesSolved && NearCandle >= 0) LightCandle(NearCandle);
        else if (!MirrorSolved && NearMirror >= 0) BreakMirror(_mirrors[NearMirror]);
        else if (!PaintingsSolved && NearPainting >= 0) TurnPainting(NearPainting);
    }

    private void LightCandle(int index)
    {
        Candle candle = _candles[index];
        if (candle.Lit) return;

        if (index != CandleOrder[_candleStep])
        {
            foreach (Candle c in _candles) c.Lit = false;
            _candleStep = 0;
            Audio.Play(Sound.Whisper);
            ShowMessage("WRONG ORDER! THE FLAMES DIE");
            return;
        }

        candle.Lit = true;
        _candleStep++;
        Audio.Play(Sound.Collect, 0.5f);
        if (_candleStep == CandleOrder.Length) Reveal(0);
    }

    private void BreakMirror(Mirror mirror)
    {
        if (!mirror.Cursed)
        {
            Audio.Play(Sound.Locked);
            ShowMessage("THIS MIRROR TELLS THE TRUTH");
            return;
        }

        mirror.Broken = true;
        Audio.Play(Sound.Glass);
        Burst(mirror.Transform.Position, Colors.Cyan);
        Reveal(1);
    }

    private void TurnPainting(int index)
    {
        foreach (int linked in PaintingLinks[index]) _paintings[linked].Turn();
        Audio.Play(Sound.Door, 0.35f);
        if (_paintings.All(p => p.Direction == Down)) Reveal(2);
    }

    private void Reveal(int item)
    {
        Items[item].Hidden = false;
        Audio.Play(Sound.Puzzle);
        Burst(Items[item].Transform.Position, Colors.Purple);
        ShowMessage("PUZZLE SOLVED! TAKE THE SEAL");
    }

    // ---------------------------- drawing ----------------------------
    protected override void DrawWorld(Renderer renderer, ShapeRenderer shapes)
    {
        DrawFloor(shapes);

        foreach (Box wall in Walls)
            DrawBox(shapes, wall, new Vector4(0.25f, 0.12f, 0.18f, 1f),
                                  new Vector4(0.55f, 0.35f, 0.25f, 1f));

        DrawMysteriousDoors(renderer, shapes);

        foreach (Mirror mirror in _mirrors) mirror.Draw(renderer, shapes);
        foreach (Painting painting in _paintings) painting.Draw(renderer, shapes);
        foreach (Candle candle in _candles) candle.Draw(renderer, shapes);

        _wanderer.Draw(renderer, shapes);
        renderer.SetModel(Matrix4.Identity);
    }

    /// <summary>Wooden floor with a red carpet.</summary>
    private static void DrawFloor(ShapeRenderer shapes)
    {
        shapes.DrawRect(Vector2.Zero, 1280f, 720f, new Vector4(0.2f, 0.12f, 0.08f, 1f));

        var plank = new Vector4(0f, 0f, 0f, 0.4f);
        for (int y = 20; y < 720; y += 36)
        {
            shapes.DrawLine(new Vector2(0, y), new Vector2(1280, y), plank);
            for (int x = (y * 3) % 160; x < 1280; x += 160)
                shapes.DrawLine(new Vector2(x, y), new Vector2(x, y + 36), plank);
        }

        shapes.DrawRect(new Vector2(40, 235), 1200f, 75f, new Vector4(0.4f, 0.03f, 0.08f, 0.85f));
        shapes.DrawRect(new Vector2(50, 242), 1180f, 61f, new Vector4(0.8f, 0.6f, 0.2f, 0.8f), false);
    }

    /// <summary>Doors on the side walls that open and close by themselves.</summary>
    private void DrawMysteriousDoors(Renderer renderer, ShapeRenderer shapes)
    {
        (Vector2 position, float speed)[] doors =
        {
            (new Vector2(20, 420), 0.8f), (new Vector2(1236, 120), 1.3f),
        };

        foreach (var (position, speed) in doors)
        {
            renderer.SetModel(Matrix4.Identity);
            shapes.DrawRect(position, 24f, 90f, new Vector4(0f, 0f, 0f, 1f));

            var door = new Transform
            {
                Position = position,
                Scale = new Vector2(1f, 0.55f + 0.45f * MathF.Cos(Time * speed))
            };
            renderer.SetModel(door.GetMatrix());
            shapes.DrawRect(Vector2.Zero, 24f, 90f, new Vector4(0.35f, 0.18f, 0.08f, 1f));
            shapes.DrawRect(Vector2.Zero, 24f, 90f, Colors.Orange, false);
        }
        renderer.SetModel(Matrix4.Identity);
    }

    protected override void DrawGlow(Renderer renderer, ShapeRenderer shapes)
    {
        foreach (Candle candle in _candles) candle.DrawFlame(renderer, shapes);
        foreach (Mirror mirror in _mirrors)
            mirror.DrawReflection(renderer, shapes, Player.Transform.Position);
        foreach (Painting painting in _paintings) painting.DrawDetails(renderer, shapes);

        // Clue for the candle puzzle: the colors in the correct order.
        renderer.SetModel(Matrix4.Identity);
        shapes.DrawRect(new Vector2(285, 395), 150f, 40f, new Vector4(0f, 0f, 0f, 0.7f));
        shapes.DrawRect(new Vector2(285, 395), 150f, 40f, Colors.Orange, false);
        for (int i = 0; i < CandleOrder.Length; i++)
        {
            var dot = new Vector2(310 + i * 50, 415);
            shapes.DrawCircle(dot, 9f, _candles[CandleOrder[i]].Color);
            TextRenderer.Draw(shapes, $"{i + 1}", dot + new Vector2(-4, -35), 1.6f, Colors.White);
        }
    }
}
