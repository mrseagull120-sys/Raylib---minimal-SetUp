#version 330
in vec2 fragTexCoord;
in vec4 fragColor;


out vec4 finalColor;
uniform sampler2D floorText;

void main()
{

    vec4 texelColor = texture(floorText, fragTexCoord);
    finalColor = texelColor * fragColor;
}