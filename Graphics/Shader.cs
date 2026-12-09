
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace THE_LAST_NIGHT.Graphics;

/// <summary>
/// Loads, compiles and links a vertex + fragment shader into one shader program.
/// Also lets us send values (uniforms) to the shader.
/// </summary>
public sealed class Shader : IDisposable
{
    public int Handle { get; }

    // Cache of uniform locations so we don't ask OpenGL for them every frame.
    private readonly Dictionary<string, int> _uniforms = new();

    public Shader(string vertexPath, string fragmentPath)
    {
        string vertexSource = ReadFile(vertexPath);
        string fragmentSource = ReadFile(fragmentPath);

        int vertexShader = Compile(ShaderType.VertexShader, vertexSource);
        int fragmentShader = Compile(ShaderType.FragmentShader, fragmentSource);

        Handle = GL.CreateProgram();
        GL.AttachShader(Handle, vertexShader);
        GL.AttachShader(Handle, fragmentShader);
        GL.LinkProgram(Handle);

        GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int linked);
        if (linked == 0)
            throw new Exception("Shader program link error:\n" + GL.GetProgramInfoLog(Handle));

        // The small shaders are already inside the program, so we can delete them.
        GL.DetachShader(Handle, vertexShader);
        GL.DetachShader(Handle, fragmentShader);
        GL.DeleteShader(vertexShader);
        GL.DeleteShader(fragmentShader);
    }

    private static string ReadFile(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException(
                "Shader file not found: " + path +
                "\nCheck that the file exists in the Shaders folder, ends with .glsl " +
                "(not .glsl.txt) and is set to be copied to the output directory.");
        return File.ReadAllText(path);
    }

    private static int Compile(ShaderType type, string source)
    {
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);

        GL.GetShader(shader, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0)
            throw new Exception($"{type} compile error:\n" + GL.GetShaderInfoLog(shader));

        return shader;
    }

    /// <summary>Activates this shader program. Must be called before drawing.</summary>
    public void Use() => GL.UseProgram(Handle);

    private int GetLocation(string name)
    {
        if (!_uniforms.TryGetValue(name, out int location))
        {
            location = GL.GetUniformLocation(Handle, name);
            _uniforms[name] = location;
        }
        return location;
    }

    public void SetMatrix4(string name, Matrix4 value) =>
        GL.UniformMatrix4(GetLocation(name), false, ref value);

    public void SetFloat(string name, float value) =>
        GL.Uniform1(GetLocation(name), value);

    public void Dispose() => GL.DeleteProgram(Handle);
}