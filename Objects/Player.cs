
using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;
using THE_LAST_NIGHT.Systems;

namespace THE_LAST_NIGHT.Objects;

/// <summary>The character controlled by the keyboard.</summary>
public sealed class Player : GameObject
{
    private const float Speed = 240f;       // pixels per second
    private const float Smoothness = 14f;   // how fast we reach full speed

    private Vector2 _velocity;
    private float _walkPhase;   // drives the legs animation
    private float _idleTime;    // drives the breathing animation

    public Player(Vector2 startPosition)
    {
        Transform.Position = startPosition;
        Size = new Vector2(30f, 60f);
    }

    public void Move(float deltaTime, Vector2 direction, IReadOnlyList<Box> walls)
    {
        // Smooth acceleration that behaves the same at any frame rate.
        float blend = 1f - MathF.Exp(-Smoothness * deltaTime);
        _velocity = Vector2.Lerp(_velocity, direction * Speed, blend);

        Vector2 before = Transform.Position;
        Transform.Position = CollisionManager.MoveAndCollide(
            before, _velocity * deltaTime, Size, walls);

        // Legs move according to the real distance walked (not against a wall).
        float distance = (Transform.Position - before).Length;
        _walkPhase += distance * 0.07f;
        if (distance < 0.1f) _walkPhase = 0f;

        // Reflection: face the direction of movement.
        if (direction.X < 0) Transform.FlipX = true;
        else if (direction.X > 0) Transform.FlipX = false;
    }

    public override void Update(float deltaTime) => _idleTime += deltaTime;

    public override void Draw(Renderer renderer, ShapeRenderer shapes)
    {
        Matrix4 world = Transform.GetMatrix();
        float swing = MathF.Sin(_walkPhase) * 0.6f;

        // Shadow
        renderer.SetModel(world);
        shapes.DrawEllipse(new Vector2(0, 30), 20f, 6f, new Vector4(0f, 0f, 0f, 0.6f));

        // Legs: rotate around the hip. Order: leg first, then the player.
        DrawLeg(renderer, shapes, world, -5f, swing);
        DrawLeg(renderer, shapes, world, 5f, -swing);

        // Upper body: gentle breathing (translation).
        float breath = MathF.Sin(_idleTime * 3f) * 1.5f;
        renderer.SetModel(Matrix4.CreateTranslation(0f, breath, 0f) * world);

        shapes.DrawRect(new Vector2(-11, -8), 22f, 24f, new Vector4(0.2f, 0.45f, 0.8f, 1f));
        shapes.DrawCircle(new Vector2(0, -18), 12f, new Vector4(0.95f, 0.78f, 0.62f, 1f));
        shapes.DrawCircle(new Vector2(5, -20), 2.5f, new Vector4(0f, 0f, 0f, 1f));   // eye

        // Flashlight beam pointing forward
        shapes.DrawTriangle(new Vector2(11, 2), new Vector4(1f, 0.95f, 0.6f, 0.45f),
                            new Vector2(130, -35), new Vector4(1f, 0.95f, 0.6f, 0f),
                            new Vector2(130, 40), new Vector4(1f, 0.95f, 0.6f, 0f));
        shapes.DrawRect(new Vector2(6, -1), 12f, 6f, Colors.Yellow);
    }

    private static void DrawLeg(Renderer renderer, ShapeRenderer shapes,
                                Matrix4 world, float hipX, float angle)
    {
        var leg = new Transform { Position = new Vector2(hipX, 15f), Rotation = angle };
        renderer.SetModel(leg.GetMatrix() * world);
        shapes.DrawRect(new Vector2(-4, 0), 8f, 15f, new Vector4(0.35f, 0.35f, 0.4f, 1f));
    }
}