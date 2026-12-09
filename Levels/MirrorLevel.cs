using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;
using THE_LAST_NIGHT.Objects;
using THE_LAST_NIGHT.Systems;

namespace THE_LAST_NIGHT.Levels;

/// <summary>
/// Level 5: The Mirror Dimension. The keys move you AND your reflection,
/// but the reflection moves the opposite way and has its own obstacles.
/// Only the reflection can take the mirror shards.
/// </summary>
public sealed class MirrorLevel : Level
{
    private static readonly Box[] Frame =
    {
        new(0, 0, 1280, 20), new(0, 700, 1280, 20),
        new(0, 0, 20, 720),  new(1260, 0, 20, 720),
        new(632, 0, 16, 720),                       // the great mirror
    };

    private static readonly Box[] RealBlocks =
    {
        new(160, 180, 120, 40), new(400, 300, 40, 140), new(180, 500, 140, 40),
    };

    private static readonly Box[] MirrorBlocks =
    {
        new(760, 140, 40, 180), new(940, 330, 160, 40),
        new(820, 520, 40, 140), new(1080, 150, 100, 40),
    };

    private Player _reflection = null!;
    private MirrorEntity _entity = null!;
    private Shadow[] _shadows = Array.Empty<Shadow>();
    private Box[] _mirrorSolids = Array.Empty<Box>();
    private bool _twisted;      // true: the reflection also swaps up and down

    public MirrorLevel(AudioManager audio) : base(audio) { }

    protected override string Title => "LEVEL 5: THE MIRROR DIMENSION";
    protected override string Goal => "YOUR REFLECTION MOVES DIFFERENTLY. IT TAKES THE SHARDS";
    protected override string ItemName => "SHARD";
    protected override Vector2 Start => new(150, 360);
    protected override float TimeLimit => 200f;
    protected override Music Track => Music.Mirror;
    protected override Vector4 FogColor => new(0.4f, 0.5f, 0.9f, 0.08f);
    protected override float Darkness => 0.82f;

    // The entity cries with the voice of the monster it looks like.
    protected override Sound EnemyCry => _entity.Form switch
    {
        EntityForm.Clown => Sound.Laugh,
        EntityForm.Zombie => Sound.Growl,
        _ => Sound.Scream,
    };

    protected override string[] Epilogue => new[]
    {
        "THE GHOST, THE CLOWN, THE DEAD... ALL WERE ONE.",
        "A SINGLE ENTITY, REFLECTED AGAIN AND AGAIN.",
        "THE SUN RISES. BUT IS IT REALLY YOU WHO ESCAPED?",
    };

    protected override void Build()
    {
        Solids = Frame.Concat(RealBlocks).ToArray();
        _mirrorSolids = Frame.Concat(MirrorBlocks).ToArray();
        _reflection = new Player(new Vector2(1130, 360));
        _reflection.Transform.FlipX = true;
        _twisted = false;

        _entity = new MirrorEntity(new Vector2(520, 90), new Vector2(520, 620),
                                   new Vector2(100, 620), new Vector2(100, 90));
        Enemy = _entity;
        Exit = new MirrorPortal(new Vector2(380, 650));
        Items = new[]
        {
            new Collectible(new Vector2(700, 90), ItemKind.Shard),
            new Collectible(new Vector2(1200, 650), ItemKind.Shard),
            new Collectible(new Vector2(1200, 90), ItemKind.Shard),
        };
        _shadows = new[]
        {
            new Shadow(new Vector2(330, 360), new Vector2(0, 220), 0.9f),
            new Shadow(new Vector2(960, 450), new Vector2(150, 0), 1.3f),
            new Shadow(new Vector2(700, 380), new Vector2(0, 200), 1.7f),
        };
    }

    protected override void UpdateWorld(float deltaTime)
    {
        // The special mechanic: the same keys, a different movement.
        var mirrored = new Vector2(-MoveInput.X, _twisted ? -MoveInput.Y : MoveInput.Y);
        _reflection.Update(deltaTime);
        _reflection.Move(deltaTime, mirrored, _mirrorSolids);

        _entity.Update(deltaTime);
        foreach (Shadow shadow in _shadows) shadow.Update(deltaTime);
    }

    protected override bool Touches(Collectible item) => _reflection.Bounds.Intersects(item.Bounds);

    protected override void OnItemCollected(int count)
    {
        Audio.Play(Sound.Glass, 0.7f);
        Shake(0.25f);

        if (count == 1) ShowMessage("A MEMORY: THE GHOST HAD YOUR EYES");
        else if (count == 2)
        {
            _twisted = true;
            ShowMessage("THE MIRROR TWISTS! UP IS NOW DOWN FOR IT");
        }
        else ShowMessage("ALL MONSTERS ARE ONE! ESCAPE THROUGH THE PORTAL");
    }

    /// <summary>Shadows can hurt the player or the reflection.</summary>
    protected override bool HazardHit(Box player)
        => _shadows.Any(s => s.Bounds.Intersects(player) ||
                             s.Bounds.Intersects(_reflection.Bounds));

    protected override void DrawDarkness(Renderer renderer, float flicker)
        => Lighting.DrawDarkness(renderer,
               new[] { Player.Transform.Position, _reflection.Transform.Position },
               70f + flicker, 250f + flicker * 2f, Darkness);

    // ---------------------------- drawing ----------------------------
    protected override void DrawWorld(Renderer renderer, ShapeRenderer shapes)
    {
        DrawDistortedFloor(shapes);

        foreach (Box wall in Frame)
            DrawBox(shapes, wall, new Vector4(0.35f, 0.45f, 0.65f, 1f), Colors.White);

        foreach (Box block in RealBlocks)
            DrawBox(shapes, block, new Vector4(0.25f, 0.2f, 0.4f, 1f), Colors.Cyan);
        foreach (Box block in MirrorBlocks)
            DrawBox(shapes, block, new Vector4(0.4f, 0.15f, 0.35f, 1f), Colors.Purple);

        DrawFloatingMirrors(renderer, shapes);

        renderer.SetModel(Matrix4.Identity);
        foreach (Shadow shadow in _shadows) shadow.Draw(renderer, shapes);
        _reflection.Draw(renderer, shapes);
        renderer.SetModel(Matrix4.Identity);
    }

    /// <summary>A grid that waves like water (GL_LINE_STRIP).</summary>
    private void DrawDistortedFloor(ShapeRenderer shapes)
    {
        shapes.DrawRect(Vector2.Zero, 640f, 720f, new Vector4(0.1f, 0.1f, 0.22f, 1f));
        shapes.DrawRect(new Vector2(640, 0), 640f, 720f, new Vector4(0.22f, 0.08f, 0.2f, 1f));

        var color = new Vector4(0.6f, 0.7f, 1f, 0.25f);
        var line = new Vector2[41];

        for (int row = 1; row < 12; row++)
        {
            for (int i = 0; i < line.Length; i++)
            {
                float x = i * 32f;
                line[i] = new Vector2(x, row * 60f + MathF.Sin(x * 0.015f + Time * 1.5f + row) * 12f);
            }
            shapes.DrawLineStrip(line, color);
        }

        for (int column = 1; column < 16; column++)
        {
            for (int i = 0; i < line.Length; i++)
            {
                float y = i * 18f;
                line[i] = new Vector2(column * 80f + MathF.Sin(y * 0.02f + Time + column) * 12f, y);
            }
            shapes.DrawLineStrip(line, color);
        }
    }

    /// <summary>Small mirrors that float, turn and bend.</summary>
    private void DrawFloatingMirrors(Renderer renderer, ShapeRenderer shapes)
    {
        Vector2[] places =
        {
            new(80, 100), new(560, 230), new(250, 620), new(890, 80), new(1180, 440), new(720, 620),
        };

        for (int i = 0; i < places.Length; i++)
        {
            float speed = 0.6f + i * 0.25f;
            var mirror = new Transform
            {
                Position = places[i] + new Vector2(0f, MathF.Sin(Time * speed) * 18f),
                Rotation = MathF.Sin(Time * speed * 0.7f) * 0.5f,
                Shear = new Vector2(MathF.Sin(Time * speed) * 0.3f, 0f),
                FlipX = i % 2 == 1
            };
            renderer.SetModel(mirror.GetMatrix());
            shapes.DrawEllipse(Vector2.Zero, 28f, 42f, new Vector4(0.5f, 0.7f, 0.9f, 0.35f));
            shapes.DrawEllipse(Vector2.Zero, 28f, 42f, Colors.White, false);
            // A dark figure watching from inside
            shapes.DrawCircle(new Vector2(6, -10), 8f, new Vector4(0f, 0f, 0f, 0.7f));
            shapes.DrawEllipse(new Vector2(6, 14), 11f, 18f, new Vector4(0f, 0f, 0f, 0.7f));
        }
        renderer.SetModel(Matrix4.Identity);
    }

    protected override void DrawGlow(Renderer renderer, ShapeRenderer shapes)
    {
        renderer.SetModel(Matrix4.Identity);

        // Shining line on the great mirror
        for (int i = 0; i < 24; i++)
        {
            float y = (i * 30f + Time * 60f) % 720f;
            shapes.DrawPoint(new Vector2(640, y), 5f, Colors.WithAlpha(Colors.Cyan, 0.8f));
        }

        // The portal glows so it can be found in the dark.
        shapes.DrawCircleGradient(Exit.Transform.Position, 60f,
                                  new Vector4(0.2f, 0.9f, 1f, 0.25f + 0.1f * MathF.Sin(Time * 3f)),
                                  new Vector4(0.2f, 0.9f, 1f, 0f));

        shapes.DrawCircleGradient(_reflection.Transform.Position, 55f,
                                  new Vector4(0.8f, 0.2f, 0.8f, 0.3f),
                                  new Vector4(0.8f, 0.2f, 0.8f, 0f));
    }
}
