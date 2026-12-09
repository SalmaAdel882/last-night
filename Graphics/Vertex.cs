using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OpenTK.Mathematics;

namespace THE_LAST_NIGHT.Graphics;

/// <summary>
/// One point of a shape: a position and a color.
/// The memory layout must match the shader inputs (location 0 and location 1).
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct Vertex
{
    public Vector2 Position;   // 2 floats = 8 bytes  (offset 0)
    public Vector4 Color;      // 4 floats = 16 bytes (offset 8)

    public Vertex(Vector2 position, Vector4 color)
    {
        Position = position;
        Color = color;
    }

    /// <summary>Total size of one vertex in bytes (24).</summary>
    public static readonly int SizeInBytes = Unsafe.SizeOf<Vertex>();
}