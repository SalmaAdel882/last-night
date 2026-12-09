using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace THE_LAST_NIGHT.Graphics;

/// <summary>
/// Low-level drawing: owns the shader, the VAO/VBO, the projection matrix,
/// and sends vertices to the GPU. ShapeRenderer builds shapes on top of it.
/// </summary>
public sealed class Renderer : IDisposable
{
    // The game world has a fixed size. It is scaled to fit the window.
    public const int VirtualWidth = 1280;
    public const int VirtualHeight = 720;

    private Shader _shader = null!;
    private int _vao;
    private int _vbo;
    private Matrix4 _projection;
    private Matrix4 _view = Matrix4.Identity;   // moves the whole world (screen shake)

    /// <summary>Must be called after the OpenGL context exists (inside OnLoad).</summary>
    public void Initialize()
    {
        string shaderDir = Path.Combine(AppContext.BaseDirectory, "Shaders");
        _shader = new Shader(
            Path.Combine(shaderDir, "vertex.glsl"),
            Path.Combine(shaderDir, "fragment.glsl"));

        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();

        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

        int stride = Vertex.SizeInBytes;

        // location 0 = position (2 floats, starts at byte 0)
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, stride, 0);

        // location 1 = color (4 floats, starts at byte 8)
        GL.EnableVertexAttribArray(1);
        GL.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, stride, 8);

        // Lets the vertex shader control the size of GL_POINTS.
        GL.Enable(EnableCap.ProgramPointSize);

        // Origin (0,0) is the top-left corner, Y grows downward (like a 2D screen).
        _projection = Matrix4.CreateOrthographicOffCenter(
            0, VirtualWidth, VirtualHeight, 0, -1f, 1f);
    }

    /// <summary>Call once at the start of each frame's drawing.</summary>
    public void Begin()
    {
        _shader.Use();
        _shader.SetMatrix4("uProjection", _projection);
        _view = Matrix4.Identity;
        SetModel(Matrix4.Identity);
        GL.BindVertexArray(_vao);
    }

    /// <summary>Sets an extra translation applied to everything (screen shake).</summary>
    public void SetViewOffset(Vector2 offset)
    {
        _view = Matrix4.CreateTranslation(offset.X, offset.Y, 0f);
        SetModel(Matrix4.Identity);
    }

    /// <summary>Sets the transformation matrix used by the vertex shader.</summary>
    public void SetModel(Matrix4 model) => _shader.SetMatrix4("uModel", model * _view);

    public void SetPointSize(float size) => _shader.SetFloat("uPointSize", size);

    /// <summary>Uploads 'count' vertices to the GPU and draws them as the given primitive.</summary>
    public void Draw(PrimitiveType type, Vertex[] vertices, int count)
    {
        if (count <= 0) return;

        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, count * Vertex.SizeInBytes,
                      vertices, BufferUsageHint.StreamDraw);
        GL.DrawArrays(type, 0, count);
    }

    /// <summary>
    /// Keeps the 16:9 ratio when the window is resized (black bars instead of stretching),
    /// so circles stay circles.
    /// </summary>
    public void ResizeViewport(int width, int height)
    {
        if (width <= 0 || height <= 0) return;

        float targetAspect = (float)VirtualWidth / VirtualHeight;
        float windowAspect = (float)width / height;

        int vw = width, vh = height;
        if (windowAspect > targetAspect) vw = (int)(height * targetAspect);
        else vh = (int)(width / targetAspect);

        GL.Viewport((width - vw) / 2, (height - vh) / 2, vw, vh);
    }

    public void Dispose()
    {
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
        _shader.Dispose();
    }
}
