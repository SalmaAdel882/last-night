#version 330 core

layout(location = 0) in vec2 aPosition;   // vertex position (x, y)
layout(location = 1) in vec4 aColor;      // vertex color (r, g, b, a)

uniform mat4 uModel;        // transformation matrix (Phase 3 will fill it)
uniform mat4 uProjection;   // converts game coordinates to screen coordinates
uniform float uPointSize;   // size of GL_POINTS in pixels

out vec4 vColor;            // sent to the fragment shader (interpolated)

void main()
{
// Applied right to left: model first, then projection
  gl_Position = uProjection * uModel * vec4(aPosition, 0.0, 1.0);
    gl_PointSize = uPointSize;
    vColor = aColor;
}