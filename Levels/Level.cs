using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;
using THE_LAST_NIGHT.Objects;
using THE_LAST_NIGHT.Systems;
using THE_LAST_NIGHT.UI;

namespace THE_LAST_NIGHT.Levels;

public enum LevelPhase { Intro, Playing, Won, Lost }

/// <summary>
/// Everything that all levels share: player, health, timer, items, exit,
/// enemy attacks, sounds, lighting and the user interface.
/// A real level only describes its world.
/// </summary>
public abstract class Level
{
    private readonly Random _random = new();
    private readonly ParticleSystem _particles = new();

    private int _health;
    private int _startScore;
    private float _timeLeft;
    private float _invulnerable;
    private float _shake;
    private float _fade;
    private float _heartTimer;
    private float _stepTimer;
    private float _cryCooldown;
    private float _messageTimer;
    private string _message = "";

    protected AudioManager Audio { get; }
    protected float Time { get; private set; }
    protected Player Player { get; private set; } = null!;
    protected Enemy[] Enemies { get; set; } = Array.Empty<Enemy>();

    /// <summary>Shortcut for levels that have only one enemy.</summary>
    protected Enemy Enemy { set => Enemies = new[] { value }; }
    protected Door Exit { get; set; } = null!;
    protected Collectible[] Items { get; set; } = Array.Empty<Collectible>();
    protected Box[] Solids { get; set; } = Array.Empty<Box>();

    /// <summary>The movement keys of this frame.</summary>
    protected Vector2 MoveInput { get; private set; }

    public LevelPhase Phase { get; private set; }
    public int Score { get; private set; }
    public bool ShowHitboxes { get; set; }
    public bool IsLast { get; set; }

    protected Level(AudioManager audio) => Audio = audio;

    // ---------- what every level must describe ----------
    protected abstract string Title { get; }
    protected abstract string Goal { get; }
    protected abstract string ItemName { get; }
    protected abstract Vector2 Start { get; }
    protected abstract float TimeLimit { get; }
    protected abstract Music Track { get; }
    protected abstract Sound EnemyCry { get; }
    protected abstract Vector4 FogColor { get; }

    /// <summary>0 = no darkness, 1 = completely black outside the light.</summary>
    protected virtual float Darkness => 0.9f;

    protected virtual int MaxHealth => 3;
    /// <summary>Seconds between footstep sounds (smaller = running).</summary>
    protected virtual float StepInterval => 0.32f;

    /// <summary>Creates the enemy, items, exit, walls and moving objects.</summary>
    protected abstract void Build();
    protected abstract void UpdateWorld(float deltaTime);
    protected abstract bool HazardHit(Box player);
    /// <summary>Drawn before the darkness.</summary>
    protected abstract void DrawWorld(Renderer renderer, ShapeRenderer shapes);
    /// <summary>Drawn after the darkness (lights and glowing things).</summary>
    protected abstract void DrawGlow(Renderer renderer, ShapeRenderer shapes);

    /// <summary>E was pressed away from the exit (used by puzzles).</summary>
    protected virtual void OnInteract() { }

    /// <summary>Text shown when the player is next to something usable.</summary>
    protected virtual string? Hint => null;

    protected void Burst(Vector2 position, Vector4 color) => _particles.Burst(position, color);

    protected void Shake(float seconds) => _shake = MathF.Max(_shake, seconds);

    /// <summary>Gives back one heart. Returns false if health is already full.</summary>
    protected bool Heal()
    {
        if (_health >= MaxHealth) return false;
        _health++;
        return true;
    }

    /// <summary>Can this item be taken now? Normally the player must touch it.</summary>
    protected virtual bool Touches(Collectible item) => Player.Bounds.Intersects(item.Bounds);

    protected virtual void OnItemCollected(int count) { }

    /// <summary>Extra story lines on the victory screen.</summary>
    protected virtual string[] Epilogue => Array.Empty<string>();

    protected virtual void DrawDarkness(Renderer renderer, float flicker)
        => Lighting.DrawDarkness(renderer, Player.Transform.Position,
                                 80f + flicker, 270f + flicker * 2f, Darkness);

    /// <summary>Starts this level again with the score it began with.</summary>
    public void Restart() => Reset(_startScore);

    /// <summary>Puts everything back to the start.</summary>
    public void Reset(int startScore)
    {
        Player = new Player(Start);
        Build();
        _particles.Clear();

        _health = MaxHealth;
        _startScore = Score = startScore;
        _timeLeft = TimeLimit;
        _invulnerable = _shake = _cryCooldown = _messageTimer = 0f;
        _fade = 1f;
        Phase = LevelPhase.Intro;
        Audio.StopMusic();
    }

    private int ItemCount => Items.Count(i => i.Collected);

    private float DistanceTo(Enemy enemy)
        => (enemy.Transform.Position - Player.Transform.Position).Length;

    /// <summary>Distance to the closest enemy.</summary>
    private float EnemyDistance => Enemies.Length == 0 ? float.MaxValue : Enemies.Min(DistanceTo);

    /// <summary>0 = safe, 1 = the enemy is on top of the player.</summary>
    private float Danger => Math.Clamp(1f - (EnemyDistance - 50f) / 300f, 0f, 1f);

    private bool NearExit => (Player.Transform.Position - Exit.Transform.Position).Length < 90f;

    // =====================================================================
    //                                UPDATE
    // =====================================================================
    public void Update(float deltaTime, Vector2 direction, bool interact, bool confirm)
    {
        Time += deltaTime;
        _shake = MathF.Max(0f, _shake - deltaTime);
        _fade = MathF.Max(0f, _fade - deltaTime);
        _particles.Update(deltaTime);

        if (Phase == LevelPhase.Intro)
        {
            if (confirm)
            {
                Phase = LevelPhase.Playing;
                Audio.PlayMusic(Track);
                Audio.Play(Sound.Door);
            }
            return;
        }

        if (Phase != LevelPhase.Playing) return;

        _timeLeft -= deltaTime;
        _invulnerable -= deltaTime;
        _cryCooldown -= deltaTime;
        _messageTimer -= deltaTime;

        MoveInput = direction;
        Vector2 before = Player.Transform.Position;
        Player.Update(deltaTime);
        Player.Move(deltaTime, direction, Solids);
        bool walking = (Player.Transform.Position - before).Length > 0.5f;

        UpdateWorld(deltaTime);
        Exit.Update(deltaTime);
        foreach (Collectible item in Items) item.Update(deltaTime);

        foreach (Enemy enemy in Enemies)
        {
            bool wasChasing = enemy.IsChasing;
            enemy.Think(deltaTime, Player.Transform.Position);
            if (enemy.IsChasing && !wasChasing && _cryCooldown <= 0f)
            {
                Audio.Play(EnemyCry, 0.6f);
                _cryCooldown = 6f;
            }
        }

        CollectItems();
        if (interact)
        {
            if (NearExit) TryOpenExit();
            else OnInteract();
        }
        CheckDamage();
        UpdateSounds(deltaTime, walking);

        if (Exit.IsOpen)
        {
            Phase = LevelPhase.Won;
            Score += (int)_timeLeft * 5;
            Audio.StopMusic();
            Audio.Play(Sound.Victory);
        }
        else if (_health <= 0 || _timeLeft <= 0f)
        {
            Phase = LevelPhase.Lost;
            Audio.StopMusic();
            Audio.Play(Sound.GameOver);
        }
    }

    private void CollectItems()
    {
        foreach (Collectible item in Items)
        {
            if (item.Collected || item.Hidden || !Touches(item)) continue;

            item.Collected = true;
            Score += 100;
            _particles.Burst(item.Transform.Position, Colors.Yellow);
            Audio.Play(Sound.Collect);
            ShowMessage(ItemCount == Items.Length ? "NOW FIND THE EXIT!" : $"{ItemName} FOUND");
            OnItemCollected(ItemCount);
        }
    }

    private void TryOpenExit()
    {
        if (Exit.IsOpening) return;

        if (ItemCount == Items.Length)
        {
            Exit.Open();
            Audio.Play(Sound.Door);
        }
        else
        {
            Audio.Play(Sound.Locked);
            ShowMessage($"LOCKED! FIND ALL {ItemName}S");
        }
    }

    private void CheckDamage()
    {
        if (_invulnerable > 0f || Exit.IsOpening) return;

        Enemy? attacker = Enemies.FirstOrDefault(e => DistanceTo(e) < 40f);
        if (attacker == null && !HazardHit(Player.Bounds)) return;

        _health--;
        _invulnerable = 2f;
        _shake = 0.5f;
        _particles.Burst(Player.Transform.Position, Colors.Red);
        Audio.Play(Sound.Damage);

        if (attacker != null)
        {
            Audio.Play(EnemyCry);
            attacker.Retreat(Player.Transform.Position);
        }
    }

    private void UpdateSounds(float deltaTime, bool walking)
    {
        // Footsteps
        _stepTimer -= deltaTime;
        if (walking && _stepTimer <= 0f)
        {
            Audio.Play(Sound.Footstep);
            _stepTimer = StepInterval;
        }

        // Heartbeat: faster and louder when the enemy is close
        _heartTimer -= deltaTime;
        if (_heartTimer <= 0f)
        {
            Audio.Play(Sound.Heartbeat, 0.25f + 0.75f * Danger);
            _heartTimer = 1.3f - 0.85f * Danger;
        }
    }

    protected void ShowMessage(string text)
    {
        _message = text;
        _messageTimer = 2.5f;
    }

    // =====================================================================
    //                                 DRAW
    // =====================================================================
    public void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        // Screen shake moves the whole world for a short time.
        Vector2 offset = Vector2.Zero;
        if (_shake > 0f)
            offset = new Vector2(_random.NextSingle() - 0.5f, _random.NextSingle() - 0.5f) * (_shake * 30f);
        renderer.SetViewOffset(offset);

        DrawWorld(renderer, shapes);

        renderer.SetModel(Matrix4.Identity);
        Exit.Draw(renderer, shapes);

        // Blink while invulnerable
        if (_invulnerable <= 0f || (int)(Time * 12f) % 2 == 0)
            Player.Draw(renderer, shapes);

        foreach (Enemy enemy in Enemies) enemy.Draw(renderer, shapes);

        // ---- Darkness around the player ----
        renderer.SetModel(Matrix4.Identity);
        float flicker = MathF.Sin(Time * 23f) * MathF.Sin(Time * 7f) * 8f;
        DrawDarkness(renderer, flicker);

        // ---- Things that glow in the dark ----
        DrawGlow(renderer, shapes);
        foreach (Collectible item in Items) item.Draw(renderer, shapes);
        foreach (Enemy enemy in Enemies) enemy.DrawFace(renderer, shapes);

        renderer.SetModel(Matrix4.Identity);
        Vector2 exit = Exit.Transform.Position;
        float labelY = exit.Y < 360f ? exit.Y + 22f : exit.Y - 62f;
        TextRenderer.Draw(shapes, "EXIT", new Vector2(exit.X - 23f, labelY), 2f, Colors.Green);

        _particles.Draw(shapes);
        DrawFog(shapes);

        if (ShowHitboxes)
            foreach (Box box in Solids.Append(Player.Bounds).Concat(Enemies.Select(e => e.Bounds)))
                shapes.DrawRect(new Vector2(box.X, box.Y), box.Width, box.Height, Colors.Green, false);

        // ---- User interface (never shakes) ----
        renderer.SetViewOffset(Vector2.Zero);
        DrawWarning(shapes);
        DrawHud(renderer, shapes);
        DrawScreens(shapes);

        // Smooth transition: fade in from black
        if (_fade > 0f)
            shapes.DrawRect(Vector2.Zero, 1280f, 720f, new Vector4(0f, 0f, 0f, _fade));
    }

    protected static void DrawBox(ShapeRenderer shapes, Box box, Vector4 fill, Vector4 outline)
    {
        var corner = new Vector2(box.X, box.Y);
        shapes.DrawRect(corner, box.Width, box.Height, fill);
        shapes.DrawRect(corner, box.Width, box.Height, outline, false);
    }

    private void DrawFog(ShapeRenderer shapes)
    {
        for (int i = 0; i < 7; i++)
        {
            float x = (i * 230f + Time * (15f + i * 4f)) % 1700f - 200f;
            float y = 90f + i * 95f + MathF.Sin(Time * 0.5f + i) * 25f;
            shapes.DrawEllipseGradient(new Vector2(x, y), 200f, 60f,
                                       FogColor, Colors.WithAlpha(FogColor, 0f));
        }
    }

    /// <summary>Red edges when the enemy is close or the player was hit.</summary>
    private void DrawWarning(ShapeRenderer shapes)
    {
        if (Phase != LevelPhase.Playing) return;

        float alpha = Danger * (0.3f + 0.2f * MathF.Sin(Time * 10f)) + _shake;
        if (alpha <= 0f) return;

        var red = new Vector4(0.9f, 0f, 0f, MathF.Min(alpha, 0.7f));
        shapes.DrawEllipseGradient(new Vector2(640, 360), 800f, 520f,
                                   Colors.WithAlpha(red, 0f), red);
    }

    private void DrawHud(Renderer renderer, ShapeRenderer shapes)
    {
        shapes.DrawRect(Vector2.Zero, 780f, 52f, new Vector4(0f, 0f, 0f, 0.75f));

        // Health (hearts)
        for (int i = 0; i < MaxHealth; i++)
        {
            var c = new Vector2(30 + i * 34, 24);
            Vector4 color = i < _health ? Colors.Red : new Vector4(0.25f, 0.25f, 0.25f, 1f);
            shapes.DrawCircle(c + new Vector2(-6, -3), 7f, color);
            shapes.DrawCircle(c + new Vector2(6, -3), 7f, color);
            shapes.DrawTriangle(c + new Vector2(-13, -1), color, c + new Vector2(13, -1), color,
                                c + new Vector2(0, 15), color);
        }

        // Inventory (collected items)
        for (int i = 0; i < Items.Length; i++)
        {
            var slot = new Vector2(135 + i * 52, 6);
            shapes.DrawRect(slot, 44f, 40f, new Vector4(1f, 1f, 1f, 0.5f), false);
            if (i >= ItemCount) continue;
            renderer.SetModel(Matrix4.CreateTranslation(slot.X + 22, slot.Y + 20, 0f));
            Collectible.DrawIcon(shapes, Items[i].Kind);
            renderer.SetModel(Matrix4.Identity);
        }

        int seconds = (int)MathF.Ceiling(MathF.Max(0f, _timeLeft));
        TextRenderer.Draw(shapes, $"SCORE {Score}", new Vector2(370, 19), 2.5f, Colors.White);
        TextRenderer.Draw(shapes, $"SUNRISE {seconds / 60}:{seconds % 60:00}",
                          new Vector2(580, 19), 2.5f, seconds < 30 ? Colors.Red : Colors.Yellow);

        if (Phase != LevelPhase.Playing) return;

        if (_messageTimer > 0f)
            TextRenderer.DrawCentered(shapes, _message, 640, 3f, Colors.Yellow);
        else if (NearExit)
            TextRenderer.DrawCentered(shapes, "PRESS E TO OPEN", 640, 3f, Colors.White);
        else if (Hint != null)
            TextRenderer.DrawCentered(shapes, Hint, 640, 3f, Colors.White);
    }

    private void DrawScreens(ShapeRenderer shapes)
    {
        if (Phase == LevelPhase.Playing) return;

        shapes.DrawRect(Vector2.Zero, 1280f, 720f, new Vector4(0f, 0f, 0f, 0.85f));
        Vector4 pulse = Colors.WithAlpha(Colors.White, 0.6f + 0.4f * MathF.Sin(Time * 3f));

        if (Phase == LevelPhase.Intro)
        {
            TextRenderer.DrawCentered(shapes, "THE LAST NIGHT", 110, 9f, Colors.Red);
            TextRenderer.DrawCentered(shapes, Title, 220, 3.5f, Colors.White);
            TextRenderer.DrawCentered(shapes, "YOU HAVE UNTIL SUNRISE TO ESCAPE... IF YOU CAN.", 300, 3f, Colors.Yellow);
            TextRenderer.DrawCentered(shapes, Goal, 360, 3f, Colors.White);
            TextRenderer.DrawCentered(shapes, "WASD / ARROWS: MOVE     E: OPEN EXIT", 440, 2.5f, Colors.Cyan);
            TextRenderer.DrawCentered(shapes, "ESC: PAUSE     M: MUTE", 475, 2.5f, Colors.Cyan);
            TextRenderer.DrawCentered(shapes, "PRESS ENTER OR CLICK TO START", 570, 4f, pulse);
            return;
        }

        bool won = Phase == LevelPhase.Won;
        string title = !won ? "GAME OVER" : IsLast ? "YOU ESCAPED!" : "LEVEL COMPLETE!";
        TextRenderer.DrawCentered(shapes, title, 220, 8f, won ? Colors.Green : Colors.Red);
        if (won)
            for (int i = 0; i < Epilogue.Length; i++)
                TextRenderer.DrawCentered(shapes, Epilogue[i], 90 + i * 40, 2.8f, Colors.Cyan);
        TextRenderer.DrawCentered(shapes, $"SCORE: {Score}", 350, 4f, Colors.White);
    }
}
