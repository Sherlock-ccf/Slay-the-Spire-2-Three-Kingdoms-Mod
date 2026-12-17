shader_type canvas_item;

void fragment() {
    // The moving blue banner is confined to the top of the source frames.
    // Use both its blue hue and its location so the darker blue robe remains.
    vec2 p = UV * vec2(800.0, 450.0);
    vec3 rgb = COLOR.rgb;
    float value = max(max(rgb.r, rgb.g), rgb.b);
    float blue = smoothstep(0.025, 0.070, rgb.b - rgb.g)
        * smoothstep(0.040, 0.120, rgb.b - rgb.r);

    float left = smoothstep(140.0, 155.0, p.x)
        * (1.0 - smoothstep(290.0, 310.0, p.x))
        * (1.0 - smoothstep(135.0, 160.0, p.y));
    float middle = smoothstep(290.0, 310.0, p.x)
        * (1.0 - smoothstep(445.0, 465.0, p.x))
        * (1.0 - smoothstep(100.0, 145.0, p.y))
        * smoothstep(0.38, 0.55, value);
    float right = smoothstep(445.0, 465.0, p.x)
        * (1.0 - smoothstep(125.0, 160.0, p.y))
        * smoothstep(0.30, 0.45, value);

    // Clear the neutral-colored edge of the banner above the actor as well.
    float actor_top;
    if (p.x < 420.0) {
        actor_top = mix(65.0, 70.0, clamp((p.x - 260.0) / 160.0, 0.0, 1.0));
    } else if (p.x < 500.0) {
        actor_top = mix(70.0, 20.0, (p.x - 420.0) / 80.0);
    } else if (p.x < 540.0) {
        actor_top = mix(20.0, 10.0, (p.x - 500.0) / 40.0);
    } else if (p.x < 600.0) {
        actor_top = mix(10.0, 55.0, (p.x - 540.0) / 60.0);
    } else {
        actor_top = mix(55.0, 100.0, clamp((p.x - 600.0) / 200.0, 0.0, 1.0));
    }
    float upper_clear = smoothstep(255.0, 265.0, p.x)
        * (1.0 - smoothstep(actor_top - 3.0, actor_top + 3.0, p.y));
    float left_top_clear = smoothstep(135.0, 150.0, p.x)
        * (1.0 - smoothstep(250.0, 265.0, p.x))
        * (1.0 - smoothstep(20.0, 32.0, p.y));

    float cool_fringe = smoothstep(-0.020, 0.020, rgb.b - rgb.r)
        * smoothstep(-0.015, 0.025, rgb.b - rgb.g)
        * smoothstep(0.26, 0.42, value);
    float fringe_region = smoothstep(290.0, 310.0, p.x)
        * (1.0 - smoothstep(90.0, 125.0, p.y));

    // Reduce the light spill on the hat's upper rim and hanging ornament.
    // Follow those narrow features so the nearby face and white fur stay intact.
    float brim_y = 15.0 + 0.18 * (540.0 - p.x);
    float brim = smoothstep(455.0, 465.0, p.x)
        * (1.0 - smoothstep(535.0, 550.0, p.x))
        * (1.0 - smoothstep(3.0, 8.0, abs(p.y - brim_y)));
    float tassel = (1.0 - smoothstep(7.0, 12.0, abs(p.x - 458.0)))
        * smoothstep(20.0, 30.0, p.y)
        * (1.0 - smoothstep(80.0, 95.0, p.y));
    float hat_edge = max(brim, tassel) * smoothstep(0.35, 0.57, value);
    COLOR.rgb = mix(rgb, rgb * vec3(0.52, 0.54, 0.57), hat_edge * 0.80);

    float rear_feather = 1.0 - smoothstep(690.0, 800.0, p.x);
    float bottom_feather = 1.0 - smoothstep(375.0, 450.0, p.y);

    COLOR.a *= (1.0 - hat_edge * 0.12) * rear_feather * bottom_feather
        * (1.0 - max(max(blue * max(max(left, middle), right),
        max(upper_clear, left_top_clear)),
        cool_fringe * fringe_region));
}
