shader_type canvas_item;

void fragment() {
    vec2 p = UV * vec2(800.0, 450.0);
    vec3 rgb = COLOR.rgb;
    float value = max(max(rgb.r, rgb.g), rgb.b);

    // Match the neutral fur and warm face to the idle frames separately.
    vec3 balanced = rgb * vec3(0.985, 1.015, 1.06);
    float face_region = smoothstep(450.0, 470.0, p.x)
        * (1.0 - smoothstep(515.0, 535.0, p.x))
        * smoothstep(45.0, 60.0, p.y)
        * (1.0 - smoothstep(115.0, 135.0, p.y));
    float skin = smoothstep(0.025, 0.07, rgb.r - rgb.g)
        * smoothstep(0.015, 0.055, rgb.g - rgb.b)
        * smoothstep(0.25, 0.4, value)
        * (1.0 - smoothstep(0.8, 0.95, value));
    balanced = mix(balanced, rgb * vec3(0.96, 1.052, 0.99), face_region * skin);
    COLOR.rgb = balanced;

    // The sprite is flipped: the source's left edge is the visible right edge.
    float front_feather = smoothstep(0.0, 120.0, p.x);
    float rear_feather = 1.0 - smoothstep(690.0, 800.0, p.x);
    float bottom_feather = 1.0 - smoothstep(375.0, 450.0, p.y);
    // The opaque brown video background reaches the rear edge in some frames.
    // Fade that background sooner while keeping the bright dragon mane visible.
    float warm_background = smoothstep(0.025, 0.08, rgb.r - rgb.b)
        * (1.0 - smoothstep(0.65, 0.85, value));
    float rear_background_feather = 1.0 - smoothstep(570.0, 760.0, p.x)
        * warm_background;
    float front_background_feather = 1.0
        - (1.0 - smoothstep(160.0, 360.0, p.x)) * warm_background;

    float edge_softening = 1.0;
    if (p.x < 440.0 || p.x > 570.0) {
        vec2 step_uv = TEXTURE_PIXEL_SIZE * (p.x < 440.0 ? 8.0 : 5.0);
        float source_alpha = texture(TEXTURE, UV).a;
        float nearby_alpha = source_alpha * 4.0;
        nearby_alpha += texture(TEXTURE, UV + vec2(step_uv.x, 0.0)).a * 2.0;
        nearby_alpha += texture(TEXTURE, UV - vec2(step_uv.x, 0.0)).a * 2.0;
        nearby_alpha += texture(TEXTURE, UV + vec2(0.0, step_uv.y)).a * 2.0;
        nearby_alpha += texture(TEXTURE, UV - vec2(0.0, step_uv.y)).a * 2.0;
        float edge_strength = max(1.0 - smoothstep(340.0, 440.0, p.x),
            smoothstep(570.0, 650.0, p.x));
        edge_softening = mix(1.0, min(1.0, nearby_alpha / (12.0 * max(source_alpha, 0.01))),
            edge_strength);
    }
    COLOR.a *= front_feather * front_background_feather * rear_feather
        * rear_background_feather * bottom_feather * edge_softening;
}
