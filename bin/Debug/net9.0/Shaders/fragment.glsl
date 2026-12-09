#version 330 core

in vec4 vColor;       // interpolated color coming from the vertex shader
out vec4 FragColor;   // final pixel color

void main()
{
    FragColor = vColor;
}