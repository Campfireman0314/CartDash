shader_type spatial;
render_mode cull_back, depth_draw_opaque, diffuse_lambert, specular_disabled;

uniform vec4 albedo_color : source_color = vec4(0.7, 0.7, 0.7, 1.0);
uniform vec4 emission_color : source_color = vec4(0.0, 0.0, 0.0, 1.0);
uniform float emission_strength : hint_range(0.0, 8.0) = 0.0;
uniform float vertex_snap_resolution : hint_range(80.0, 1080.0) = 360.0;
uniform float vertex_jitter : hint_range(0.0, 1.0) = 0.32;
uniform float color_steps : hint_range(4.0, 64.0) = 18.0;
uniform float dither_strength : hint_range(0.0, 0.15) = 0.025;

float bayer4(vec2 pixel) {
	ivec2 p = ivec2(mod(pixel, 4.0));
	int index = p.x + p.y * 4;
	float values[16] = float[](
		0.0, 8.0, 2.0, 10.0,
		12.0, 4.0, 14.0, 6.0,
		3.0, 11.0, 1.0, 9.0,
		15.0, 7.0, 13.0, 5.0
	);
	return values[index] / 16.0 - 0.5;
}

void vertex() {
	vec4 clip = PROJECTION_MATRIX * MODELVIEW_MATRIX * vec4(VERTEX, 1.0);
	vec2 ndc = clip.xy / max(abs(clip.w), 0.0001);
	vec2 snapped = floor(ndc * vertex_snap_resolution + 0.5) / vertex_snap_resolution;
	clip.xy = mix(clip.xy, snapped * clip.w, vertex_jitter);
	POSITION = clip;
}

void fragment() {
	float dither = bayer4(FRAGCOORD.xy) * dither_strength;
	vec3 reduced = floor((albedo_color.rgb + dither) * color_steps + 0.5) / color_steps;
	ALBEDO = clamp(reduced, vec3(0.0), vec3(1.0));
	ROUGHNESS = 0.94;
	EMISSION = emission_color.rgb * emission_strength;
}
