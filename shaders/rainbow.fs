/*{
	"CREDIT": "Simple Rainbow Generator",
	"DESCRIPTION": "Generates animated rainbow colors",
	"CATEGORIES": ["Generator"],
	"INPUTS": [
		{
			"NAME": "speed",
			"TYPE": "float",
			"DEFAULT": 1.0,
			"MIN": 0.0,
			"MAX": 5.0
		},
		{
			"NAME": "scale",
			"TYPE": "float",
			"DEFAULT": 1.0,
			"MIN": 0.1,
			"MAX": 10.0
		}
	]
}*/

void main() {
	vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
	float time = TIME * speed;
	vec3 color = 0.5 + 0.5 * cos(time + uv.xyx * scale + vec3(0, 2, 4));
	gl_FragColor = vec4(color, 1.0);
}