using OpenTK.Mathematics;
using THE_LAST_NIGHT.Graphics;
using THE_LAST_NIGHT.Objects;
using THE_LAST_NIGHT.Systems;

namespace THE_LAST_NIGHT.Levels;

/// <summary>Level 1: The Haunted Hospital.</summary>
public sealed class HospitalLevel : Level
{
	private Wheelchair _wheelchair = null!;
	private float _beepTimer;

	// Solid walls (the border and the room dividers).
	private static readonly Box[] Rooms =
	{
		new(0, 0, 1280, 20), new(0, 700, 1280, 20),
		new(0, 0, 20, 720),  new(1260, 0, 20, 720),
		new(400, 20, 16, 240), new(400, 400, 16, 300),
		new(860, 20, 16, 400), new(860, 560, 16, 140),
		new(500, 350, 260, 16),
	};

	private static readonly Box[] Beds =
	{
		new(60, 80, 150, 70), new(60, 220, 150, 70),
		new(920, 80, 70, 150), new(680, 600, 150, 70),
		new(250, 450, 80, 140),
	};

	private static readonly Box Monitor = new(520, 70, 110, 70);
	private static readonly Box Cabinet = new(1190, 300, 70, 150);

	private static readonly Vector2[] Lamps = { new(210, 360), new(640, 270), new(1060, 470) };

	public HospitalLevel(AudioManager audio) : base(audio) { }

	protected override string Title => "LEVEL 1: THE HAUNTED HOSPITAL";
	protected override string Goal => "FIND 3 KEY PIECES AND AVOID THE GHOST";
	protected override string ItemName => "KEY PIECE";
	protected override Vector2 Start => new(90, 620);
	protected override float TimeLimit => 180f;
	protected override Music Track => Music.Hospital;
	protected override Sound EnemyCry => Sound.Scream;
	protected override Vector4 FogColor => new(0.6f, 0.7f, 0.75f, 0.08f);

	protected override void Build()
	{
		Solids = Rooms.Concat(Beds).Append(Monitor).Append(Cabinet).ToArray();
		Enemy = new Ghost(new Vector2(1070, 300), new Vector2(640, 220),
						  new Vector2(640, 540), new Vector2(1100, 600));
		Exit = new Door(new Vector2(1150, 22));
		Items = new[]
		{
			new Collectible(new Vector2(300, 80)),
			new Collectible(new Vector2(780, 220)),
			new Collectible(new Vector2(1160, 630)),
		};
		_wheelchair = new Wheelchair(new Vector2(630, 460), 170f);
	}

	protected override void UpdateWorld(float deltaTime)
	{
		_wheelchair.Update(deltaTime);

		// Medical machine: louder when the player is near it
		_beepTimer -= deltaTime;
		if (_beepTimer <= 0f)
		{
			float distance = (Player.Transform.Position - new Vector2(575, 105)).Length;
			Audio.Play(Sound.Beep, Math.Clamp(1f - distance / 700f, 0.1f, 1f));
			_beepTimer = 1.5f;
		}
	}

	protected override bool HazardHit(Box player) => _wheelchair.Bounds.Intersects(player);

	protected override void DrawWorld(Renderer renderer, ShapeRenderer shapes)
	{
		DrawFloor(shapes);
		DrawFurniture(renderer, shapes);
		_wheelchair.Draw(renderer, shapes);
	}

	protected override void DrawGlow(Renderer renderer, ShapeRenderer shapes)
	{
		DrawLamps(shapes);
		DrawMonitorScreen(shapes);
	}

	private void DrawFloor(ShapeRenderer shapes)
	{
		shapes.DrawRect(Vector2.Zero, 1280f, 720f, new Vector4(0.16f, 0.2f, 0.19f, 1f));

		var line = new Vector4(0f, 0f, 0f, 0.3f);
		for (int x = 20; x < 1280; x += 60)
			shapes.DrawLine(new Vector2(x, 0), new Vector2(x, 720), line);
		for (int y = 20; y < 720; y += 60)
			shapes.DrawLine(new Vector2(0, y), new Vector2(1280, y), line);

		// Blood stains
		var blood = new Vector4(0.45f, 0f, 0f, 0.6f);
		shapes.DrawEllipse(new Vector2(330, 330), 34f, 18f, blood);
		shapes.DrawEllipse(new Vector2(730, 520), 24f, 30f, blood);
		shapes.DrawEllipse(new Vector2(1090, 180), 40f, 16f, blood);
	}

	private void DrawFurniture(Renderer renderer, ShapeRenderer shapes)
	{
		foreach (Box wall in Rooms)
			DrawBox(shapes, wall, new Vector4(0.3f, 0.36f, 0.34f, 1f),
								  new Vector4(0.55f, 0.65f, 0.6f, 1f));

		foreach (Box bed in Beds)
		{
			DrawBox(shapes, bed, new Vector4(0.7f, 0.72f, 0.7f, 1f), Colors.White);
			bool horizontal = bed.Width > bed.Height;
			var pillow = new Vector2(bed.X + 8, bed.Y + 8);
			shapes.DrawRect(pillow, horizontal ? 34f : bed.Width - 16,
									horizontal ? bed.Height - 16 : 30f, Colors.White);
			var blanket = new Vector2(bed.X + (horizontal ? 70 : 4), bed.Y + (horizontal ? 4 : 70));
			shapes.DrawRect(blanket, horizontal ? bed.Width - 74 : bed.Width - 8,
									 horizontal ? bed.Height - 8 : bed.Height - 74,
							new Vector4(0.2f, 0.4f, 0.45f, 1f));
		}

		// Medicine cabinet with a red cross
		DrawBox(shapes, Cabinet, new Vector4(0.5f, 0.5f, 0.55f, 1f), Colors.White);
		shapes.DrawRect(new Vector2(1219, 355), 12f, 40f, Colors.Red);
		shapes.DrawRect(new Vector2(1205, 369), 40f, 12f, Colors.Red);

		// IV stand: the bag swings (rotation)
		var stand = new Vector2(235, 170);
		shapes.DrawLine(stand, stand + new Vector2(0, 70), Colors.White, 3f);
		var bag = new Transform { Position = stand, Rotation = MathF.Sin(Time * 1.7f) * 0.4f };
		renderer.SetModel(bag.GetMatrix());
		shapes.DrawLine(Vector2.Zero, new Vector2(0, 16), Colors.White);
		shapes.DrawRect(new Vector2(-9, 16), 18f, 24f, new Vector4(0.7f, 0.1f, 0.1f, 0.8f));
		renderer.SetModel(Matrix4.Identity);

		DrawBox(shapes, Monitor, new Vector4(0.2f, 0.2f, 0.24f, 1f), Colors.White);
	}

	/// <summary>Heart monitor: a moving GL_LINE_STRIP.</summary>
	private void DrawMonitorScreen(ShapeRenderer shapes)
	{
		shapes.DrawRect(new Vector2(527, 77), 96f, 56f, new Vector4(0f, 0.1f, 0.03f, 0.9f));

		var points = new Vector2[48];
		for (int i = 0; i < points.Length; i++)
		{
			float phase = (i / 24f + Time * 0.8f) % 1f;
			float spike = phase is > 0.4f and < 0.6f ? MathF.Sin((phase - 0.4f) * 5f * MathF.Tau) : 0f;
			points[i] = new Vector2(528 + i * 2f, 105 - spike * 22f);
		}
		shapes.DrawLineStrip(points, Colors.Green);
	}

	private void DrawLamps(ShapeRenderer shapes)
	{
		for (int i = 0; i < Lamps.Length; i++)
		{
			// Each lamp flickers at its own speed and sometimes turns off.
			float wave = MathF.Sin(Time * (9f + i * 4f)) * MathF.Sin(Time * (2.3f + i));
			float power = wave > 0.55f ? 0.1f : 0.8f + 0.2f * wave;

			shapes.DrawCircleGradient(Lamps[i], 110f,
									  new Vector4(0.8f, 0.9f, 0.7f, 0.22f * power),
									  new Vector4(0.8f, 0.9f, 0.7f, 0f));
			shapes.DrawCircle(Lamps[i], 7f, new Vector4(0.95f, 1f, 0.85f, power));
		}
	}


}
