using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;
using THE_LAST_NIGHT.Systems;

namespace THE_LAST_NIGHT.Levels;

/// <summary>Holds the list of levels and moves from one to the next.</summary>
public sealed class LevelManager
{
    private readonly Level[] _levels;
    private int _index;

    public Level Current => _levels[_index];

    public LevelManager(AudioManager audio)
    {
        _levels = new Level[] { new HospitalLevel(audio), new CircusLevel(audio), new MansionLevel(audio),
                               new ZombieLevel(audio), new MirrorLevel(audio) };
        _levels[^1].IsLast = true;
        NewGame();
    }

    private void Load(int index, int score)
    {
        _index = index;
        Current.Reset(score);
    }

    public void NewGame() => Load(0, 0);

    public void Restart() => Current.Restart();

    /// <summary>The score continues to the next level.</summary>
    public void Next() => Load((_index + 1) % _levels.Length, Current.Score);

    public void ToggleHitboxes()
    {
        foreach (Level level in _levels) level.ShowHitboxes = !level.ShowHitboxes;
    }

    public void Update(float deltaTime, Vector2 direction, bool interact, bool confirm)
        => Current.Update(deltaTime, direction, interact, confirm);

    public void Draw(Renderer renderer, ShapeRenderer shapes) => Current.Draw(renderer, shapes);
}
