/*{
  "CREDIT": "Test",
  "CATEGORIES": ["Generator"],
  "DESCRIPTION": "A simple animated shader.",
  "INPUTS": []
}*/

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float t = TIME * 0.5;
  vec3 color = 0.5 + 0.5 * cos(t + uv.xyx + vec3(0,2,4));
  gl_FragColor = vec4(color, 1.0);
}
