using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;
using THE_LAST_NIGHT.Systems;

namespace THE_LAST_NIGHT.Objects;

/// <summary>
/// Shared enemy behaviour: patrol between points and chase the player when close.
/// Each monster decides its own look.
/// </summary>
public abstract class Enemy : GameObject
{
    private readonly Vector2[] _path;
    private int _target;
    private float _stunTime;
    private float _blockedTime;

    protected float Time { get; private set; }
    protected float PatrolSpeed { get; init; } = 80f;
    protected float ChaseSpeed { get; init; } = 125f;     // slower than the player (240)
    protected float SightRange { get; init; } = 270f;

    /// <summary>Walls that stop this enemy. Null means it passes through walls.</summary>
    public IReadOnlyList<Box>? Walls { get; init; }

    public bool IsChasing { get; private set; }

    protected Enemy(Vector2[] path)
    {
        _path = path;
        Transform.Position = path[0];
    }

    public void Think(float deltaTime, Vector2 playerPosition)
    {
        Time += deltaTime;

        if (_stunTime > 0f)
        {
            _stunTime -= deltaTime;
            IsChasing = false;
            return;
        }

        IsChasing = (playerPosition - Transform.Position).Length < SightRange;

        Vector2 goal = IsChasing ? playerPosition : _path[_target];
        Vector2 toGoal = goal - Transform.Position;
        float distance = toGoal.Length;

        if (!IsChasing && distance < 8f)
        {
            NextTarget();
            return;
        }

        if (distance < 0.5f) return;

        float step = MathF.Min(distance, (IsChasing ? ChaseSpeed : PatrolSpeed) * deltaTime);
        Vector2 movement = toGoal / distance * step;
        Vector2 before = Transform.Position;

        Transform.Position = Walls == null
            ? before + movement
            : CollisionManager.MoveAndCollide(before, movement, Size, Walls);
        Transform.FlipX = toGoal.X < 0;

        // If a wall blocks the patrol for a while, try the next point.
        bool blocked = (Transform.Position - before).Length < step * 0.3f;
        _blockedTime = blocked ? _blockedTime + deltaTime : 0f;
        if (!IsChasing && _blockedTime > 0.7f)
        {
            NextTarget();
            _blockedTime = 0f;
        }
    }

    private void NextTarget() => _target = (_target + 1) % _path.Length;

    /// <summary>After an attack the enemy jumps far away and waits.</summary>
    public void Retreat(Vector2 playerPosition)
    {
        int farthest = 0;
        for (int i = 1; i < _path.Length; i++)
            if ((_path[i] - playerPosition).Length > (_path[farthest] - playerPosition).Length)
                farthest = i;

        _target = farthest;
        Transform.Position = _path[farthest];
        _stunTime = 2f;
        IsChasing = false;
    }

    /// <summary>Drawn after the darkness, so the face glows in the dark.</summary>
    public abstract void DrawFace(Renderer renderer, ShapeRenderer shapes);
}

