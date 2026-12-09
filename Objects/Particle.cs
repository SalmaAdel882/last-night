using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;

namespace THE_LAST_NIGHT.Objects;

/// <summary>Small glowing points used for effects.</summary>
public sealed class ParticleSystem
{
    private struct Particle
    {
        public Vector2 Position, Velocity;
        public Vector4 Color;
        public float Life;
    }

    private readonly List<Particle> _particles = new();
    private readonly Random _random = new();

    public void Burst(Vector2 position, Vector4 color, int count = 40)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (float)_random.NextDouble() * MathF.Tau;
            float speed = 40f + (float)_random.NextDouble() * 160f;
            _particles.Add(new Particle
            {
                Position = position,
                Velocity = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * speed,
                Color = color,
                Life = 1f
            });
        }
    }

    public void Update(float deltaTime)
    {
        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            Particle p = _particles[i];
            p.Position += p.Velocity * deltaTime;
            p.Life -= deltaTime;

            if (p.Life <= 0f) _particles.RemoveAt(i);
            else _particles[i] = p;
        }
    }

    public void Draw(ShapeRenderer shapes)
    {
        foreach (Particle p in _particles)
            shapes.DrawPoint(p.Position, 2f + 5f * p.Life, Colors.WithAlpha(p.Color, p.Life));
    }

    public void Clear() => _particles.Clear();
}

